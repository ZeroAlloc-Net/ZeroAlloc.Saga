using System;
using System.Data.Async;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using ZeroAlloc.Mediator;
using ZeroAlloc.Saga.Orm.Tests.Fixtures;
using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Saga.Orm.Tests;

/// <summary>
/// Allocation gates over the ORM saga store with every log level disabled. The store logs at Debug
/// on each load, create, insert, update and remove. Those calls must cost nothing when nobody
/// listens: the template arguments are not boxed and no params array is built.
/// </summary>
[Collection(AllocationGateCollection.Name)]
public sealed class StoreAllocationTests
{
    private const int Iterations = 200;

    private static ServiceProvider BuildQuietProvider(IAsyncDbConnection connection)
    {
        var services = new ServiceCollection();
        services.AddLogging(b => b.AddProvider(NullLoggerProvider.Instance));
        services.AddMediator();
        services.AddSingleton(connection);
        services.AddSaga().WithOrmStore().WithOrderFulfillmentSaga();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task LoadOrCreate_Of_An_Existing_Row_With_Debug_Disabled_Allocates_Exactly_The_Budget()
    {
        await using var fx = new SqliteFixture();
        await fx.MigrateAsync();
        await using var connection = await fx.ConnectAsync();
        await using var sp = BuildQuietProvider(connection);
        var store = sp.GetRequiredService<ISagaStore<OrderFulfillmentSaga, OrderId>>();
        var key = new OrderId(1);
        await store.SaveAsync(key, new OrderFulfillmentSaga(), default);

        await AllocationGate.AssertBudgetAsync(
            BudgetLoad, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
            () => AsValueTask(store.LoadOrCreateAsync(key, default)),
            "OrmSagaStore.LoadOrCreateAsync, existing row, Debug disabled");
    }

    [Fact]
    public async Task Save_Update_With_Debug_Disabled_Allocates_Exactly_The_Budget()
    {
        await using var fx = new SqliteFixture();
        await fx.MigrateAsync();
        await using var connection = await fx.ConnectAsync();
        await using var sp = BuildQuietProvider(connection);
        var store = sp.GetRequiredService<ISagaStore<OrderFulfillmentSaga, OrderId>>();
        var key = new OrderId(2);
        var saga = new OrderFulfillmentSaga();
        await store.SaveAsync(key, saga, default);

        await AllocationGate.AssertBudgetAsync(
            BudgetSave, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
            () => store.SaveAsync(key, saga, default),
            "OrmSagaStore.SaveAsync, update, Debug disabled");
    }

    private static ValueTask AsValueTask<T>(ValueTask<T> task)
    {
        return task.IsCompletedSuccessfully ? default : new ValueTask(task.AsTask());
    }

    // What remains is the SQLite provider and the generated ORM statement code, which this repo
    // does not own: parameter binding, the reader and row materialisation, the transaction and
    // the async state machines, plus the saga's own Rehydrate (new TSaga, Restore) on a load and
    // Snapshot (the 48 B state array) and the new row version on a save. Logging adds nothing.
    // Before the LoggerMessage change these were 2104 and 3912 B: 64 B more each, the params
    // array and the boxed key of the one LogDebug call on the path.
    private const int BudgetLoad = 2040;
    private const int BudgetSave = 3848;
}
