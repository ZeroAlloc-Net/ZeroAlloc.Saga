# Performance

## Allocation budgets

Saga state crosses process boundaries through `ISagaPersistableState`: every `[Saga]` class gets
a generator-emitted `Snapshot()` and `Restore()` built on the `SagaStateWriter` and
`SagaStateReader` ref structs. Every durable store calls `Snapshot()` once per saga step. Each
figure below is an exact budget asserted by `SagaStateAllocationTests`:

| Call | Allocation |
|---|---:|
| `SagaStateWriter`, every supported shape, into your `IBufferWriter<byte>` | 0 B |
| `SagaStateReader`, primitives | 0 B |
| `SagaStateReader.ReadString` and `ReadBytes` | only the returned value, for example 40 B for `"order-42"` |
| Generated `Restore()` | 0 B |
| Generated `Snapshot()`, a 21-byte state | 48 B, the exact-size `byte[]` it returns |

`Snapshot()` writes into a scratch writer each thread keeps and reuses, so the returned array is
its only allocation. Before 4.1.3 the same call allocated 168 B
([#273](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/273)).

Supported state shapes: primitives, enums, `string`, `DateTime` / `DateTimeOffset` / `TimeSpan` /
`Guid`, `[TypedId]`-attributed types, the common `record struct Foo(TPrim Bar)` shape, `byte[]`,
and `Nullable<T>` wrappers thereof. A member of any other type is reported as `ZASAGA014`; exclude
transient or computed members with `[NotSagaState]`.

## Benchmarks

`benchmarks/ZeroAlloc.Saga.Benchmarks` measures the generated notification handlers on the
InMemory store with every log level disabled, including the key lock, the per-attempt DI scope and
the store and dispatcher each attempt resolves:

```bash
dotnet run --project benchmarks/ZeroAlloc.Saga.Benchmarks -c Release -- --filter "*" --launchCount 3
```

Measured 2026-11-21 on a Linux virtual machine under light load, out of process in three
launches:

```
BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
Intel Core Ultra 7 255H 3.69GHz, 1 CPU, 12 logical and 12 physical cores
.NET SDK 11.0.100
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326), X64 RyuJIT x86-64-v3
```

> Allocations are exact. Speed is shown as same-run ratios; absolute timings are not published.

`Ratio` is each row's mean time relative to the duplicate-event path in the same run, with the
lowest and highest of the three launches in brackets.

| Benchmark | What one operation does | Ratio | Allocated |
|---|---|---:|---:|
| `DuplicateEvent` | A forward step whose trigger the saga already consumed; logs at Debug and returns | 1.00 | 360 B |
| `OrphanCompensation` | A compensation event with no saga to compensate; logs at Warning and returns | 0.99 (0.98–1.01) | 360 B |
| `FullLifecycle` | A whole saga: create, two saves, completion and removal, three dispatches | 4.78 (4.58–4.89) | 1,368 B |

The 360 B on the two early-return paths is what every handler attempt costs: the per-attempt DI
scope (128 B) and the scoped dispatcher it resolves with the mediator it wraps (232 B); the
in-memory store is a singleton and costs nothing. The key lock allocates nothing when no other
handler holds the same key and a pooled lock entry is available for reuse; before 5.0 it cost 40 B per
attempt (#250). The first acquire allocates a lock entry, and so does any acquire that finds the pool
empty, for example when concurrent distinct keys use up the pooled entries. The pool keeps at most 64
released entries. Both paths also log, so a log call
that allocated while its level is disabled would show up in these two rows; see #248.

`FullLifecycle` is three attempts at 360 B plus 288 B of the saga's own work: the saga and its
`Fsm`, the three command records and the in-memory store's dictionary node. The figure was 1,456 B
until the benchmark built its events and key inside the measured method; they are now built once in
setup, so 1,368 B is the library alone.

Every figure above is an exact budget asserted by `GeneratedHandlerLoggingTests`, with logging
disabled, on net10.0 and net11.0: 360 B for a duplicate forward event, an orphan compensation event
and a compensation event in the wrong state, 1,368 B for the three-step lifecycle. A duplicate
event whose store returns a pending task also boxes its async state machine: 616 B for one call
from start to completion, and 664 B up to the suspension when every pending call holds its own lock
entry. The ORM and EF Core stores log through `LoggerMessage`
delegates, so a disabled Debug level costs them nothing: 64 B less per load and save than before.

The ratios in the table above are against the duplicate-event path of the 2026-11-21 run. The
benchmark class also holds a hand-written handler for each path (lock, in-memory store, trigger,
command dispatch, no scope and no logging) as the baseline of its category. The next table is that
comparison.

Measured 2026-12-15 on an Intel Core i9-12900HK laptop (AC power, Windows 11, .NET 10.0.16,
BenchmarkDotNet 0.15.8, 3 launches, out of process). Allocations are exact; speed is a same-run ratio
of the generated handler to its hand-written baseline, with the lowest and highest of the three
launches. Chat clients and a browser were open and the process was not pinned to cores.

| Path | Generated handler / hand-written | Launch range | Generated alloc | Hand-written alloc |
|---|---:|---:|---:|---:|
| Duplicate event | 2.79 | 2.63–3.14 | 360 B | 0 B |
| Orphan compensation | 2.82 | 2.76–2.85 | 360 B | 0 B |
| Full lifecycle | 2.20 | 1.94–2.33 | 1,368 B | 288 B |

The hand-written lifecycle baseline is bimodal across launches (BenchmarkDotNet reports mValue 3.25),
which is why that row's range is wide. The extra cost over the baseline is the per-attempt DI scope and
the scoped dispatcher, the 360 B per attempt described above.

There is no published head-to-head against another saga library yet.
