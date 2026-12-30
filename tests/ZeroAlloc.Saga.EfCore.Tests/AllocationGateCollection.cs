using Xunit;

namespace ZeroAlloc.Saga.EfCore.Tests;

/// <summary>
/// The asynchronous allocation gates count allocations on every thread, so their classes run while
/// no other test does.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class AllocationGateCollection
{
    public const string Name = "AllocationGates";
}
