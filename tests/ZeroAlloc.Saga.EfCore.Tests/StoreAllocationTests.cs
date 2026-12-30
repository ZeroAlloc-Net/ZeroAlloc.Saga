using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using ZeroAlloc.Saga.EfCore.Tests.Fixtures;
using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Saga.EfCore.Tests;

/// <summary>
/// Allocation gates over the EF Core saga store with every log level disabled. The store logs at
/// Debug on each load, create, insert, update and remove. Those calls must cost nothing when
/// nobody listens: the template arguments are not boxed and no params array is built.
/// </summary>
[Collection(AllocationGateCollection.Name)]
public sealed class StoreAllocationTests
{
    private const int Iterations = 200;

    private static EfCoreSagaStore<OrderFulfillmentSaga, OrderId> CreateStore(DbContext ctx)
        => new(ctx, NullLogger<EfCoreSagaStore<OrderFulfillmentSaga, OrderId>>.Instance);

    [Fact]
    public Task LoadOrCreate_Of_A_Tracked_Row_With_Debug_Disabled_Allocates_Exactly_The_Budget()
        => GateAsync(
            new OrderId(1),
            (store, key, _) => AllocationGate.AssertBudgetAsync(
                BudgetLoad, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
                async () => _ = await store.LoadOrCreateAsync(key, default).ConfigureAwait(false),
                "EfCoreSagaStore.LoadOrCreateAsync, tracked row, Debug disabled"));

    [Fact]
    public Task Save_Update_With_Debug_Disabled_Allocates_Exactly_The_Budget()
        => GateAsync(
            new OrderId(2),
            (store, key, saga) => AllocationGate.AssertBudgetAsync(
                BudgetSave, toleranceBytesPerCall: 0, Iterations, AllocationGate.DefaultAsyncWarmup,
                () => store.SaveAsync(key, saga, default),
                "EfCoreSagaStore.SaveAsync, update, Debug disabled"));

    // One saved row, tracked by the context, so both gates measure the steady state of a scope
    // that has already inserted the saga.
    private static async Task GateAsync(
        OrderId key,
        Func<EfCoreSagaStore<OrderFulfillmentSaga, OrderId>, OrderId, OrderFulfillmentSaga, Task> gate)
    {
        var fx = new SqliteFixture();
        await using (fx.ConfigureAwait(false))
        {
            await fx.EnsureCreatedAsync().ConfigureAwait(false);
            var ctx = fx.CreateContext();
            await using (ctx.ConfigureAwait(false))
            {
                var store = CreateStore(ctx);
                var saga = new OrderFulfillmentSaga();
                await store.SaveAsync(key, saga, default).ConfigureAwait(false);
                await gate(store, key, saga).ConfigureAwait(false);
            }
        }
    }

    // What remains belongs to EF Core and the store's own work, not to logging. A tracked load is
    // the FindAsync call (its object[] key array and the change-tracker lookup), the saga's
    // Rehydrate and the async state machines. A save is SaveChangesAsync: change detection, the
    // generated UPDATE command and its parameters, and the SQLite provider, plus Snapshot and the
    // new row version. Before the LoggerMessage change these were 440 and 12544 B: 64 B more each,
    // the params array and the boxed key of the one LogDebug call on the path.
    private const int BudgetLoad = 376;
    private const int BudgetSave = 12480;
}
