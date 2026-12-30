using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using ZeroAlloc.Mediator;
using ZeroAlloc.Saga.Tests.Fixtures;
using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Saga.Tests;

/// <summary>
/// The log calls the generator emits into each saga handler, #248. A disabled level must cost
/// nothing: the late-event and orphan paths run on every duplicate or out-of-order delivery, so
/// a params-array log call there allocated an object[] and boxed the key on each one even when
/// nobody was listening. An enabled level must still produce the same entry as before: same
/// level, event id, message template and structured values.
/// </summary>
[Collection(AllocationGateCollection.Name)]
public class GeneratedHandlerLoggingTests
{
    private const int Iterations = 1_000;

    private static ServiceProvider BuildHost(Action<ILoggingBuilder> logging, Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection();
        services.AddLogging(logging);
        services.AddMediator();
        services.TryAddTransient<ReserveStockHandler>();
        services.TryAddTransient<ChargeCustomerHandler>();
        services.TryAddTransient<ShipOrderHandler>();
        services.TryAddTransient<CancelReservationHandler>();
        services.TryAddTransient<RefundPaymentHandler>();
        services.TryAddTransient<AuditOrderHandler>();
        configure?.Invoke(services);
        services.AddSaga().WithOrderFulfillmentSaga();
        CommandLedger.Current = new CommandLedger();
        return services.BuildServiceProvider();
    }

    // Every log level disabled, as in a production host whose minimum level is above Debug and
    // whose providers filter the saga categories out. The command ledger drops what it is given,
    // so its list growth does not count against the handler.
    private static ServiceProvider BuildQuietHost(Action<IServiceCollection>? configure = null)
    {
        var sp = BuildHost(b => b.AddProvider(NullLoggerProvider.Instance), configure);
        CommandLedger.Current = new CommandLedger { Recording = false };
        return sp;
    }

    // The exact budgets of the in-memory path. The key lock allocates nothing uncontended
    // (SagaLockManagerTests), and the generated LoggerMessage delegates allocate nothing while
    // their level is disabled, so these figures are the handler attempt and the user's own work.
    //
    // BudgetAttempt, 360 B, is what every attempt costs and the only allocation on the
    // duplicate, orphan and wrong-state paths:
    //   128 B  the DI scope opened per attempt (CreateScope)
    //     0 B  the in-memory store, a singleton, resolved from the scope
    //   232 B  the scoped ISagaCommandDispatcher: the MediatorSagaCommandDispatcher, the
    //          transient IMediator it wraps, and the scope's bookkeeping for both
    // Measured one by one on net10.0 with CreateScope alone, plus the store, plus the dispatcher.
    private const int BudgetAttempt = 360;

    // BudgetLifecycle, 1,368 B, is three attempts at 360 B (1,080 B) plus 288 B of the saga's own
    // work. The 288 B is the measured total minus the attempts, not itemised by measurement; it
    // covers the new saga and its Fsm, the three step command records, and the in-memory store's
    // dictionary node for the key, added by the first event and removed by the last.
    private const int BudgetLifecycle = 1368;

    // BudgetPending, 664 B, is BudgetAttempt plus 304 B that only a suspended call pays, not
    // itemised: the boxed async state machine of Handle, and a lock entry per call, because every
    // call has its own key and none has released its entry for reuse.
    private const int BudgetPending = 664;
    private const int PendingCalls = 100;

    // BudgetSuspended, 616 B, is one whole call that suspends and then completes: BudgetAttempt plus
    // 256 B that only a suspended call pays, not itemised, the boxed async state machine of Handle
    // among it. Its key is the same every call, so the lock entry is reused.
    private const int BudgetSuspended = 616;

    [Fact]
    public async Task Duplicate_Forward_Event_With_Debug_Disabled_Allocates_Exactly_The_Attempt()
    {
        await using var sp = BuildQuietHost();
        var key = new OrderId(1);
        var evt = new OrderPlaced(key, 10m);
        await sp.GetRequiredService<IMediator>().Publish(evt, default);

        // The saga is in Step1, so a second OrderPlaced is a duplicate: TryFire fails and the
        // handler logs at Debug and returns.
        var handler = sp.GetRequiredService<INotificationHandler<OrderPlaced>>();

        await AllocationGate.AssertBudgetAsync(
            BudgetAttempt, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
            () => handler.Handle(evt, default),
            "duplicate forward event, in-memory store, Debug disabled");
    }

    [Fact]
    public async Task Orphan_Compensation_Event_With_Warning_Disabled_Allocates_Exactly_The_Attempt()
    {
        await using var sp = BuildQuietHost();
        var evt = new PaymentDeclined(new OrderId(2));
        var handler = sp.GetRequiredService<INotificationHandler<PaymentDeclined>>();

        await AllocationGate.AssertBudgetAsync(
            BudgetAttempt, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
            () => handler.Handle(evt, default),
            "orphan compensation event, in-memory store, Warning disabled");
    }

    [Fact]
    public async Task Compensation_Event_In_Wrong_State_With_Debug_Disabled_Allocates_Exactly_The_Attempt()
    {
        await using var sp = BuildQuietHost();
        var key = new OrderId(3);
        await sp.GetRequiredService<IMediator>().Publish(new OrderPlaced(key, 10m), default);

        // PaymentDeclined compensates Step2; in Step1 TryFire fails and the handler logs at Debug.
        var evt = new PaymentDeclined(key);
        var handler = sp.GetRequiredService<INotificationHandler<PaymentDeclined>>();

        await AllocationGate.AssertBudgetAsync(
            BudgetAttempt, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
            () => handler.Handle(evt, default),
            "compensation event in wrong state, in-memory store, Debug disabled");
    }

    [Fact]
    public async Task Three_Step_Lifecycle_With_Logging_Disabled_Allocates_Exactly_The_Budget()
    {
        await using var sp = BuildQuietHost();
        var placed = sp.GetRequiredService<INotificationHandler<OrderPlaced>>();
        var reserved = sp.GetRequiredService<INotificationHandler<StockReserved>>();
        var charged = sp.GetRequiredService<INotificationHandler<PaymentCharged>>();

        // The same key every iteration: the last step removes the saga, so the next iteration
        // creates it again. The events are built once, so only the handlers allocate.
        var key = new OrderId(4);
        var placedEvent = new OrderPlaced(key, 10m);
        var reservedEvent = new StockReserved(key);
        var chargedEvent = new PaymentCharged(key);

        await AllocationGate.AssertBudgetAsync(
            BudgetLifecycle, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
            async () =>
            {
                await placed.Handle(placedEvent, default).ConfigureAwait(false);
                await reserved.Handle(reservedEvent, default).ConfigureAwait(false);
                await charged.Handle(chargedEvent, default).ConfigureAwait(false);
            },
            "three-step lifecycle, in-memory store, logging disabled");
    }

    [Fact]
    public async Task Duplicate_Forward_Event_Whose_Store_Is_Pending_Allocates_Exactly_The_Budget()
    {
        // The store returns a task that stays pending, so every call suspends at its first store
        // call and its async state machine is boxed. Each call has its own key, so no call waits
        // on another's lock. The tasks are collected in an array sized by counting the gate's own
        // calls, and completed after measuring; the saga they complete with is already in Step1,
        // so the handlers resume into the duplicate path.
        var store = new PendingStore();
        await using var sp = BuildQuietHost(s => s.AddSingleton<ISagaStore<OrderFulfillmentSaga, OrderId>>(store));
        var handler = sp.GetRequiredService<INotificationHandler<OrderPlaced>>();

        var calls = CountGateCalls() * 4;
        var events = new OrderPlaced[calls];
        for (var i = 0; i < events.Length; i++)
            events[i] = new OrderPlaced(new OrderId(i), 10m);
        var tasks = new ValueTask[calls];
        var next = 0;

        AllocationGate.AssertBudget(
            BudgetPending, PendingCalls, () =>
            {
                tasks[next] = handler.Handle(events[next], default);
                next++;
            },
            "duplicate forward event, pending store, Debug disabled");

        Assert.All(tasks.AsSpan(0, next).ToArray(), t => Assert.False(t.IsCompleted));
        store.Complete();
        for (var i = 0; i < next; i++)
            await tasks[i];
    }

    [Fact]
    public async Task Suspended_Duplicate_Forward_Event_Allocates_Exactly_The_Budget_Through_Completion()
    {
        // The whole call: it suspends at the store, the store completes it, and the handler runs its
        // duplicate path, releases the lock and disposes the scope before the task completes. The
        // store's pending task is a reused IValueTaskSource, so it adds nothing, and it resumes the
        // handler on the completing thread.
        var store = new ReusablePendingStore();
        await using var sp = BuildQuietHost(s => s.AddSingleton<ISagaStore<OrderFulfillmentSaga, OrderId>>(store));
        var handler = sp.GetRequiredService<INotificationHandler<OrderPlaced>>();
        var evt = new OrderPlaced(new OrderId(1), 10m);
        var completedEarly = 0;

        await AllocationGate.AssertBudgetAsync(
            BudgetSuspended, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
            () =>
            {
                var task = handler.Handle(evt, default);
                if (task.IsCompleted)
                    completedEarly++;
                store.Complete();
                return task;
            },
            "duplicate forward event, suspended call through completion, Debug disabled");

        Assert.Equal(0, completedEarly);
    }

    private static int CountGateCalls()
    {
        var calls = 0;
        AllocationGate.AssertBudget(0, PendingCalls, () => calls++, "counting the gate's calls");
        return calls;
    }

    // A store whose loads never finish until Complete, with a saga already in Step1.
    private sealed class PendingStore : ISagaStore<OrderFulfillmentSaga, OrderId>
    {
        private readonly TaskCompletionSource<OrderFulfillmentSaga> _load = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly OrderFulfillmentSaga _saga = new();

        public PendingStore() => _saga.Fsm.TryFire(OrderFulfillmentSagaFsm.Trigger.OrderPlaced);

        public void Complete() => _load.SetResult(_saga);

        public ValueTask<OrderFulfillmentSaga> LoadOrCreateAsync(OrderId key, CancellationToken ct) => new(_load.Task);

        public ValueTask<OrderFulfillmentSaga?> TryLoadAsync(OrderId key, CancellationToken ct)
            => new(_load.Task.ContinueWith(static t => (OrderFulfillmentSaga?)t.Result, TaskScheduler.Default));

        public ValueTask SaveAsync(OrderId key, OrderFulfillmentSaga saga, CancellationToken ct) => default;

        public ValueTask RemoveAsync(OrderId key, CancellationToken ct) => default;
    }

    // One load at a time, pending until Complete, without allocating.
    private sealed class ReusablePendingStore : ISagaStore<OrderFulfillmentSaga, OrderId>, IValueTaskSource<OrderFulfillmentSaga>
    {
        private ManualResetValueTaskSourceCore<OrderFulfillmentSaga> _load;
        private readonly OrderFulfillmentSaga _saga = new();

        public ReusablePendingStore() => _saga.Fsm.TryFire(OrderFulfillmentSagaFsm.Trigger.OrderPlaced);

        public void Complete() => _load.SetResult(_saga);

        public ValueTask<OrderFulfillmentSaga> LoadOrCreateAsync(OrderId key, CancellationToken ct) => new(this, _load.Version);

        public ValueTask<OrderFulfillmentSaga?> TryLoadAsync(OrderId key, CancellationToken ct) => throw new NotSupportedException();

        public ValueTask SaveAsync(OrderId key, OrderFulfillmentSaga saga, CancellationToken ct) => default;

        public ValueTask RemoveAsync(OrderId key, CancellationToken ct) => default;

        public OrderFulfillmentSaga GetResult(short token)
        {
            var saga = _load.GetResult(token);
            _load.Reset();
            return saga;
        }

        public ValueTaskSourceStatus GetStatus(short token) => _load.GetStatus(token);

        public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags)
            => _load.OnCompleted(continuation, state, token, flags);
    }

    [Fact]
    public async Task Late_Forward_Event_Logs_The_Same_Entry_As_Before()
    {
        var sink = new CapturingLoggerProvider();
        await using var sp = BuildHost(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(sink));
        var key = new OrderId(4);
        await sp.GetRequiredService<IMediator>().Publish(new OrderPlaced(key, 10m), default);
        sink.Entries.Clear();

        await sp.GetRequiredService<IMediator>().Publish(new OrderPlaced(key, 10m), default);

        var entry = Assert.Single(sink.Entries);
        Assert.Equal(LogLevel.Debug, entry.Level);
        Assert.Equal(new EventId(0), entry.EventId);
        Assert.Null(entry.EventId.Name);
        Assert.Null(entry.Exception);
        Assert.EndsWith("OrderFulfillmentSaga_OrderPlaced_Handler", entry.Category, StringComparison.Ordinal);
        Assert.Equal("Saga OrderFulfillmentSaga: late OrderPlaced for key OrderId { V = 4 }; ignored", entry.Message);
        Assert.Equal(
            [
                new("Saga", "OrderFulfillmentSaga"),
                new("Key", key),
                new("{OriginalFormat}", "Saga {Saga}: late OrderPlaced for key {Key}; ignored"),
            ],
            entry.State);
    }

    [Fact]
    public async Task Orphan_Compensation_Event_Logs_The_Same_Entry_As_Before()
    {
        var sink = new CapturingLoggerProvider();
        await using var sp = BuildHost(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(sink));
        var key = new OrderId(5);

        await sp.GetRequiredService<IMediator>().Publish(new PaymentDeclined(key), default);

        var entry = Assert.Single(sink.Entries);
        Assert.Equal(LogLevel.Warning, entry.Level);
        Assert.Equal(new EventId(0), entry.EventId);
        Assert.Null(entry.EventId.Name);
        Assert.Equal("Saga OrderFulfillmentSaga: orphan PaymentDeclined for key OrderId { V = 5 }; no instance to compensate", entry.Message);
        Assert.Equal(
            [
                new("Saga", "OrderFulfillmentSaga"),
                new("Key", key),
                new("{OriginalFormat}", "Saga {Saga}: orphan PaymentDeclined for key {Key}; no instance to compensate"),
            ],
            entry.State);
    }

    [Fact]
    public async Task Compensation_Event_In_Wrong_State_Logs_The_Same_Entry_As_Before()
    {
        var sink = new CapturingLoggerProvider();
        await using var sp = BuildHost(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(sink));
        var key = new OrderId(6);
        await sp.GetRequiredService<IMediator>().Publish(new OrderPlaced(key, 10m), default);
        sink.Entries.Clear();

        await sp.GetRequiredService<IMediator>().Publish(new PaymentDeclined(key), default);

        var entry = Assert.Single(sink.Entries);
        Assert.Equal(LogLevel.Debug, entry.Level);
        Assert.Equal(new EventId(0), entry.EventId);
        Assert.Null(entry.EventId.Name);
        Assert.Equal("Saga OrderFulfillmentSaga: PaymentDeclined not valid in state Step1 for key OrderId { V = 6 }; ignored", entry.Message);
        Assert.Equal(
            [
                new("Saga", "OrderFulfillmentSaga"),
                new("State", OrderFulfillmentSagaFsm.State.Step1),
                new("Key", key),
                new("{OriginalFormat}", "Saga {Saga}: PaymentDeclined not valid in state {State} for key {Key}; ignored"),
            ],
            entry.State);
    }

    private sealed record LogEntry(
        string Category,
        LogLevel Level,
        EventId EventId,
        string Message,
        Exception? Exception,
        List<KeyValuePair<string, object?>> State);

    private sealed class CapturingLoggerProvider : ILoggerProvider
    {
        public List<LogEntry> Entries { get; } = [];

        public ILogger CreateLogger(string categoryName) => new CapturingLogger(categoryName, Entries);

        public void Dispose()
        {
        }

        private sealed class CapturingLogger(string category, List<LogEntry> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state)
                where TState : notnull
                => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(
                LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                var values = state is IEnumerable<KeyValuePair<string, object?>> pairs ? pairs.ToList() : [];
                lock (entries)
                    entries.Add(new LogEntry(category, logLevel, eventId, formatter(state, exception), exception, values));
            }
        }
    }
}
