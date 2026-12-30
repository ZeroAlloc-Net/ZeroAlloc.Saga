using System;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using ZeroAlloc.Mediator;
using ZeroAlloc.Saga;

namespace ZeroAlloc.Saga.Benchmarks;

/// <summary>
/// The generated <c>Handle</c> of a saga's notification handlers on the InMemory store, with every
/// log level disabled. Each operation includes what a handler attempt always costs: the key
/// lock, the per-attempt DI scope and the store and dispatcher it resolves. The duplicate and
/// orphan paths log and return, so a log call that allocates while disabled shows up there
/// directly, #248. Each generated path has a hand-written counterpart in its category, marked
/// as the baseline: the same lock, in-memory store, trigger and command dispatch with no DI
/// scope and no logging, so a ratio reads as the generated handler against plain code.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class GeneratedHandlerBenchmarks
{
    private ServiceProvider _sp = null!;
    private INotificationHandler<OrderPlaced> _placed = null!;
    private INotificationHandler<StockReserved> _reserved = null!;
    private INotificationHandler<PaymentCharged> _charged = null!;
    private INotificationHandler<PaymentDeclined> _declined = null!;
    private OrderPlaced _duplicate = null!;
    private PaymentDeclined _orphan = null!;
    private OrderPlaced _lifecyclePlaced = null!;
    private StockReserved _lifecycleReserved = null!;
    private PaymentCharged _lifecycleCharged = null!;

    // The hand-written handlers' parts, resolved once.
    private SagaLockManager<OrderId> _locks = null!;
    private InMemorySagaStore<OrderSaga, OrderId> _store = null!;
    private IMediator _mediator = null!;
    private OrderPlaced _handWrittenPlaced = null!;
    private StockReserved _handWrittenReserved = null!;
    private PaymentCharged _handWrittenCharged = null!;
    private OrderPlaced _handWrittenDuplicate = null!;
    private PaymentDeclined _handWrittenOrphan = null!;

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddLogging(b => b.AddProvider(NullLoggerProvider.Instance));
        services.AddMediator();
        services.TryAddTransient<ReserveStockHandler>();
        services.TryAddTransient<ChargeCustomerHandler>();
        services.TryAddTransient<ShipOrderHandler>();
        services.TryAddTransient<CancelReservationHandler>();
        services.TryAddTransient<RefundPaymentHandler>();
        services.AddSaga().WithOrderSaga();
        _sp = services.BuildServiceProvider();

        _placed = _sp.GetRequiredService<INotificationHandler<OrderPlaced>>();
        _reserved = _sp.GetRequiredService<INotificationHandler<StockReserved>>();
        _charged = _sp.GetRequiredService<INotificationHandler<PaymentCharged>>();
        _declined = _sp.GetRequiredService<INotificationHandler<PaymentDeclined>>();

        // A saga parked in Step1, so another OrderPlaced for it is a duplicate.
        _duplicate = new OrderPlaced(new OrderId(-1), 10m);
        _placed.Handle(_duplicate, CancellationToken.None).AsTask().GetAwaiter().GetResult();

        // No saga ever exists under this key, so PaymentDeclined for it is an orphan.
        _orphan = new PaymentDeclined(new OrderId(-2));

        // One key for every lifecycle: the last step removes the saga, so the next run creates it
        // again, and the events are built here so the measured body allocates only the library.
        var lifecycleKey = new OrderId(-6);
        _lifecyclePlaced = new OrderPlaced(lifecycleKey, 10m);
        _lifecycleReserved = new StockReserved(lifecycleKey);
        _lifecycleCharged = new PaymentCharged(lifecycleKey);

        _locks = new SagaLockManager<OrderId>();
        _store = new InMemorySagaStore<OrderSaga, OrderId>();
        _mediator = _sp.GetRequiredService<IMediator>();
        var handWrittenKey = new OrderId(-3);
        _handWrittenPlaced = new OrderPlaced(handWrittenKey, 10m);
        _handWrittenReserved = new StockReserved(handWrittenKey);
        _handWrittenCharged = new PaymentCharged(handWrittenKey);
        _handWrittenDuplicate = new OrderPlaced(new OrderId(-4), 10m);
        _handWrittenOrphan = new PaymentDeclined(new OrderId(-5));
        HandWrittenForward(_handWrittenDuplicate).AsTask().GetAwaiter().GetResult();
    }

    // Hand-written equivalents of the generated handlers: lock the key, load or create the saga
    // from the in-memory store, fire the trigger, run the step, dispatch its command, save or
    // remove. No DI scope and no log calls, since neither is needed for this store.
    private async ValueTask HandWrittenForward(OrderPlaced e)
    {
        using var held = await _locks.AcquireAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        var saga = await _store.LoadOrCreateAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        if (!saga.Fsm.TryFire(OrderSagaFsm.Trigger.OrderPlaced))
            return;
        await _mediator.Send(saga.ReserveStock(e), CancellationToken.None).ConfigureAwait(false);
        await _store.SaveAsync(e.OrderId, saga, CancellationToken.None).ConfigureAwait(false);
    }

    private async ValueTask HandWrittenReserved(StockReserved e)
    {
        using var held = await _locks.AcquireAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        var saga = await _store.LoadOrCreateAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        if (!saga.Fsm.TryFire(OrderSagaFsm.Trigger.StockReserved))
            return;
        await _mediator.Send(saga.ChargeCustomer(e), CancellationToken.None).ConfigureAwait(false);
        await _store.SaveAsync(e.OrderId, saga, CancellationToken.None).ConfigureAwait(false);
    }

    private async ValueTask HandWrittenCharged(PaymentCharged e)
    {
        using var held = await _locks.AcquireAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        var saga = await _store.LoadOrCreateAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        if (!saga.Fsm.TryFire(OrderSagaFsm.Trigger.PaymentCharged))
            return;
        await _mediator.Send(saga.ShipOrder(e), CancellationToken.None).ConfigureAwait(false);
        saga.Fsm.TryFire(OrderSagaFsm.Trigger.Complete);
        await _store.RemoveAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
    }

    private async ValueTask HandWrittenOrphan(PaymentDeclined e)
    {
        using var held = await _locks.AcquireAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        var saga = await _store.TryLoadAsync(e.OrderId, CancellationToken.None).ConfigureAwait(false);
        if (saga is null)
            return;
    }

    [GlobalCleanup]
    public void Cleanup() => _sp.Dispose();

    /// <summary>Hand-written duplicate-event path: lock, load, trigger fails, return.</summary>
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Duplicate")]
    public ValueTask HandWrittenDuplicateEvent() => HandWrittenForward(_handWrittenDuplicate);

    /// <summary>Forward step whose trigger the saga has already consumed; logs at Debug.</summary>
    [Benchmark]
    [BenchmarkCategory("Duplicate")]
    public ValueTask DuplicateEvent() => _placed.Handle(_duplicate, CancellationToken.None);

    /// <summary>Hand-written orphan path: lock, load finds nothing, return.</summary>
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Orphan")]
    public ValueTask HandWrittenOrphanCompensation() => HandWrittenOrphan(_handWrittenOrphan);

    /// <summary>Compensation event with no saga to compensate; logs at Warning.</summary>
    [Benchmark]
    [BenchmarkCategory("Orphan")]
    public ValueTask OrphanCompensation() => _declined.Handle(_orphan, CancellationToken.None);

    /// <summary>Hand-written whole saga, same events and commands as <see cref="FullLifecycle"/>.</summary>
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Lifecycle")]
    public async ValueTask HandWrittenLifecycle()
    {
        await HandWrittenForward(_handWrittenPlaced).ConfigureAwait(false);
        await HandWrittenReserved(_handWrittenReserved).ConfigureAwait(false);
        await HandWrittenCharged(_handWrittenCharged).ConfigureAwait(false);
    }

    /// <summary>A whole saga: create, two saves, completion and removal, three dispatches.</summary>
    [Benchmark]
    [BenchmarkCategory("Lifecycle")]
    public async ValueTask FullLifecycle()
    {
        await _placed.Handle(_lifecyclePlaced, CancellationToken.None).ConfigureAwait(false);
        await _reserved.Handle(_lifecycleReserved, CancellationToken.None).ConfigureAwait(false);
        await _charged.Handle(_lifecycleCharged, CancellationToken.None).ConfigureAwait(false);
    }
}

public readonly record struct OrderId(int V) : IEquatable<OrderId>;

public sealed record OrderPlaced(OrderId OrderId, decimal Total) : INotification;
public sealed record StockReserved(OrderId OrderId) : INotification;
public sealed record PaymentCharged(OrderId OrderId) : INotification;
public sealed record PaymentDeclined(OrderId OrderId) : INotification;

public sealed record ReserveStockCommand(OrderId OrderId, decimal Total) : IRequest;
public sealed record ChargeCustomerCommand(OrderId OrderId, decimal Total) : IRequest;
public sealed record ShipOrderCommand(OrderId OrderId) : IRequest;
public sealed record CancelReservationCommand(OrderId OrderId) : IRequest;
public sealed record RefundPaymentCommand(OrderId OrderId) : IRequest;

[Saga]
public partial class OrderSaga
{
    public OrderId OrderId { get; private set; }
    public decimal Total { get; private set; }

    [CorrelationKey] public OrderId Correlation(OrderPlaced e) => e.OrderId;
    [CorrelationKey] public OrderId Correlation(StockReserved e) => e.OrderId;
    [CorrelationKey] public OrderId Correlation(PaymentCharged e) => e.OrderId;
    [CorrelationKey] public OrderId Correlation(PaymentDeclined e) => e.OrderId;

    [Step(Order = 1, Compensate = nameof(CancelReservation))]
    public ReserveStockCommand ReserveStock(OrderPlaced e)
    {
        OrderId = e.OrderId;
        Total = e.Total;
        return new ReserveStockCommand(e.OrderId, e.Total);
    }

    [Step(Order = 2, Compensate = nameof(RefundPayment), CompensateOn = typeof(PaymentDeclined))]
    public ChargeCustomerCommand ChargeCustomer(StockReserved e) => new(OrderId, Total);

    [Step(Order = 3)]
    public ShipOrderCommand ShipOrder(PaymentCharged e) => new(OrderId);

    public CancelReservationCommand CancelReservation() => new(OrderId);
    public RefundPaymentCommand RefundPayment() => new(OrderId);
}

internal sealed class ReserveStockHandler : IRequestHandler<ReserveStockCommand, Unit>
{
    public ValueTask<Unit> Handle(ReserveStockCommand request, CancellationToken ct) => new(Unit.Value);
}

internal sealed class ChargeCustomerHandler : IRequestHandler<ChargeCustomerCommand, Unit>
{
    public ValueTask<Unit> Handle(ChargeCustomerCommand request, CancellationToken ct) => new(Unit.Value);
}

internal sealed class ShipOrderHandler : IRequestHandler<ShipOrderCommand, Unit>
{
    public ValueTask<Unit> Handle(ShipOrderCommand request, CancellationToken ct) => new(Unit.Value);
}

internal sealed class CancelReservationHandler : IRequestHandler<CancelReservationCommand, Unit>
{
    public ValueTask<Unit> Handle(CancelReservationCommand request, CancellationToken ct) => new(Unit.Value);
}

internal sealed class RefundPaymentHandler : IRequestHandler<RefundPaymentCommand, Unit>
{
    public ValueTask<Unit> Handle(RefundPaymentCommand request, CancellationToken ct) => new(Unit.Value);
}
