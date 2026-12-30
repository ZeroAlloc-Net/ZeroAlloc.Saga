# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [5.0.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v5.0.4...ZeroAlloc.Saga-v5.0.5) (2026-12-30)


### Performance Improvements

* log saga stores through LoggerMessage and pin exact handler budgets ([#403](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/403)) ([0888176](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/08881769b37875f9502ef6af811e6f9db0a85b58))

## [5.0.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v5.0.3...ZeroAlloc.Saga-v5.0.4) (2026-12-16)


### Bug Fixes

* **deps:** keep EF Core on 10 for net11.0 ([bbdf704](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/bbdf704c5bf8e88c7a5645c3085c7623bf98702a))
* **deps:** split .NET runtime packages per target framework ([cc5b4cc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/cc5b4cc03d7fb412cfdd10833a89e237f206886b))

## [5.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v5.0.2...ZeroAlloc.Saga-v5.0.3) (2026-11-28)


### Bug Fixes

* depend on ZeroAlloc.ORM 2.17.3 and AdoNet.Async.Adapters 1.6.2 in the ORM stores ([#387](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/387)) ([4ea9911](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/4ea9911f26e2ae5ba28460b2305c26ae47c7ad86))

## [5.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v5.0.1...ZeroAlloc.Saga-v5.0.2) (2026-11-23)


### Bug Fixes

* raise the bridge packages' dependencies to releases that load on SDK 10.0.1xx ([#383](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/383)) ([f722c0c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/f722c0c0625f5d896d71b7b1a5a5c2863665a0b4))

## [5.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v5.0.0...ZeroAlloc.Saga-v5.0.1) (2026-11-23)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#380](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/380)) ([50a1d6e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/50a1d6e67064feb802157a38bd3ec2dfee018379))

## [5.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.2.1...ZeroAlloc.Saga-v5.0.0) (2026-11-21)


### ⚠ BREAKING CHANGES

* net8.0 assets are no longer shipped; WithOrmStore with the ORM outbox store but without WithOrmOutbox now fails the host start; SagaLockManager.AcquireAsync returns ValueTask of the SagaLock struct instead of IDisposable, so assemblies with generated saga handlers must be rebuilt; a stale or double SagaLock Dispose now always throws InvalidOperationException. See the migration notes in the release and docs/migrating-to-v5.md.

### Features

* fail the host start for WithOrmStore with the ORM outbox store but no WithOrmOutbox ([84eaaee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/84eaaee2546686260f57ce98ac42c7cb29a03070))
* return a SagaLock struct from AcquireAsync so an uncontended acquire allocates nothing ([84eaaee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/84eaaee2546686260f57ce98ac42c7cb29a03070))
* target net10.0 and net11.0, drop net8.0 ([84eaaee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/84eaaee2546686260f57ce98ac42c7cb29a03070))


### Bug Fixes

* drop the unused Microsoft.Extensions.Logging.Abstractions reference from ZeroAlloc.Saga.Outbox ([84eaaee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/84eaaee2546686260f57ce98ac42c7cb29a03070))
* throw on a stale or double SagaLock dispose instead of releasing the next holder of the key ([84eaaee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/84eaaee2546686260f57ce98ac42c7cb29a03070))

## [4.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.2.0...ZeroAlloc.Saga-v4.2.1) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#367](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/367)) ([5c7d3d9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/5c7d3d972505152ba67024e5ed0abccae7834a9c))

## [4.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.7...ZeroAlloc.Saga-v4.2.0) (2026-11-11)


### Features

* add net11.0 target ([#349](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/349)) ([1ec7a0e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/1ec7a0e0b887b2dd8498c38717c48beab2109681))


### Documentation

* add context7.json to claim the library on Context7 ([#345](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/345)) ([e6f52b4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e6f52b4c0703cc2836257a7c84ef4590ce846af8))

## [4.1.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.6...ZeroAlloc.Saga-v4.1.7) (2026-10-21)


### Documentation

* publish the generated-handler benchmark results ([#306](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/306)) ([aaf4025](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/aaf40255bf53b6e15d946af0b6cce2a798ec356d))

## [4.1.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.5...ZeroAlloc.Saga-v4.1.6) (2026-10-16)


### Documentation

* link the live saga.zeroalloc.net docs site ([#294](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/294)) ([f5267a1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/f5267a10b42552d6e128d3a03a52ec2d5589dc8c))

## [4.1.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.4...ZeroAlloc.Saga-v4.1.5) (2026-10-16)


### Bug Fixes

* bring the mediator generator with zeroalloc.saga ([#288](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/288)) ([77bb38e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/77bb38e22380e0bf00e634f8100b2f62f3e53f9d)), closes [#285](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/285)
* give the docs site a home page so saga.zeroalloc.net stops returning 404 ([#289](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/289)) ([09c19d1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/09c19d1e0d64327e14b49a3a81feb9cd20cf0afa))

## [4.1.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.3...ZeroAlloc.Saga-v4.1.4) (2026-10-16)


### Documentation

* rewrite the readme as a product page ([#284](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/284)) ([7ad4fb9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/7ad4fb93c3a10614e3af45d634976b30ba8a915c))

## [4.1.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.2...ZeroAlloc.Saga-v4.1.3) (2026-10-15)


### Performance Improvements

* reuse a per-thread scratch writer in the generated Snapshot ([#278](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/278)) ([637db6b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/637db6b68fec3343396ca90bcfe98cc85d375c30)), closes [#273](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/273)


### Documentation

* bring saga readme up to date with 4.x ([#274](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/274)) ([a1a6df9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/a1a6df9adf5283c20883868dee96f8032fa86cd0))


### Tests

* pin patched system.security.cryptography.pkcs for cve-2026-84008 ([#276](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/276)) ([ae4a49a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/ae4a49a4f4a16ecc6a427c1d704d4fcf698a4701))

## [4.1.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.1...ZeroAlloc.Saga-v4.1.2) (2026-10-11)


### Performance Improvements

* stop generated saga log calls from allocating when the level is disabled ([#253](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/253)) ([0ebf7be](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/0ebf7be407c79cd6965e9520e3e8c147cef09a72)), closes [#248](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/248)

## [4.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.1.0...ZeroAlloc.Saga-v4.1.1) (2026-10-11)


### Bug Fixes

* remove a saga lock key once nobody holds or waits for it ([#251](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/251)) ([99a7181](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/99a718198da8f782139e16fe1e7a6ab7e9adbedb))

## [4.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.0.2...ZeroAlloc.Saga-v4.1.0) (2026-09-30)


### Features

* commit ORM saga outbox rows in the saga store's transaction with WithOrmOutbox, in the new ZeroAlloc.Saga.Outbox.Orm package ([e9ae358](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e9ae358e74550d9ac6f8735756bc90f2575e4d21))
* fail the outbox startup check when a registered saga's command has no ISerializer&lt;T&gt; ([#214](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/214)) ([d0afa8c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/d0afa8c642e32d5e270ac3bd066f3ba0a7f19e81))


### Bug Fixes

* give same-named events of one saga their own handler and FSM trigger ([#220](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/220)) ([1c6a810](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/1c6a81078413f0a650459bd1bd29678bc44902d4)), closes [#216](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/216)
* keep events named Complete or CompensateDone off the FSM's built-in triggers ([#221](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/221)) ([8cf5eb9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/8cf5eb954ee1f5a67c981faee481c93dbaa6c9df)), closes [#219](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/219)
* name the saga ORM migration source and run it next to the outbox schema ([#227](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/227)) ([1e2c115](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/1e2c115ddaa0b7e0f65d0d23516383e3911f3ba6)), closes [#226](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/226)
* qualify generated file names so same-named sagas do not crash the generator ([#217](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/217)) ([834fec8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/834fec86cf25947ff63264b36db639356fadcf6a)), closes [#215](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/215)
* report a failed saga insert as a conflict only when another writer's row exists ([#225](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/225)) ([0714895](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/071489505d5354bb0a82acf9a4f8d1fa6049dab6)), closes [#222](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/222)
* require ZeroAlloc.Outbox 4.2.0 for its fixed ORM migration source name ([#230](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/230)) ([04df494](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/04df494301858f5f358314ab2ffff51b5d9b5e41)), closes [#229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/229)
* stop adding [ZeroAllocSerializable] to step commands and retire ZASAGA016 ([#210](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/210)) ([a231e71](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/a231e71376f2d17a5d2777845cf11590e1c28219)), closes [#207](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/207)


### Dependencies

* require ZeroAlloc.Outbox 4.1.0 or later ([e9ae358](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e9ae358e74550d9ac6f8735756bc90f2575e4d21))

## [4.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.0.1...ZeroAlloc.Saga-v4.0.2) (2026-09-30)


### Bug Fixes

* null-check only reference-type saga commands in the command registry ([#208](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/208)) ([ed15748](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/ed15748751ad211a45cedeb9d76c5200f42dd849)), closes [#202](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/202)

## [4.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v4.0.0...ZeroAlloc.Saga-v4.0.1) (2026-09-28)


### Bug Fixes

* check the loaded row version when the ORM saga store removes a saga ([9a683fc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/9a683fca3c1442dd695c56426b6d775ee4a0bfe7))
* commit enlisted outbox writes when a saga store removes a saga ([#195](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/195)) ([d32295c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/d32295c611616640d95bd5b81c324eaeeda4a706)), closes [#194](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/194)
* dispatch saga commands from every assembly that declares sagas ([#193](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/193)) ([827217a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/827217ab1c6c1f04c6c3a4ecf8eb6f7ff2de27a0)), closes [#176](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/176)
* fail at startup when the saga store cannot commit the outbox store's rows ([31640ca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/31640cab335fd64a5f23dd149f5283437cd17b22))
* report ZASAGA diagnostics at source locations #pragma can suppress ([#204](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/204)) ([dff7894](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/dff789435710b1fd973c6763c3fc855478c5d246))
* treat a load that found no saga as a conflict check in the EF Core store ([31640ca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/31640cab335fd64a5f23dd149f5283437cd17b22))


### Documentation

* state that the outbox bridge is at-least-once on the ORM store ([9a683fc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/9a683fca3c1442dd695c56426b6d775ee4a0bfe7))


### Tests

* cover value types in the AOT smoke ([#201](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/201)) ([74ca852](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/74ca852482e39ebacac58405bdcd3cf45351e0e3))
* run the test projects against ZeroAlloc.Mediator 6 ([#190](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/190)) ([505198b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/505198bcdd39323d47ba90eed6712ae5aaae87a9))

## [4.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v3.1.1...ZeroAlloc.Saga-v4.0.0) (2026-09-27)


### ⚠ BREAKING CHANGES

* the generated Add{Saga}Saga() alias is removed; call With{Saga}Saga() instead.
* OutboxSagaCommandPoller and OutboxSagaPollerOptions are removed. Call services.AddOutbox yourself and configure dispatch through OutboxOptions. RedisOutboxStore follows the Outbox 3.0 lease contract. The outbox packages need ZeroAlloc.Outbox 3.0.1 or later, and EF Core users add the lease columns with a migration. See docs/migrating-to-v4.md.

### Features

* dispatch saga commands through ZeroAlloc.Outbox 3.0's lease-based worker ([e1bccf0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e1bccf0aa4427efdd679d04dbfc6f7cc38fa1645))
* remove the ZASAGA018 Add{Saga}Saga compatibility shim ([#183](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/183)) ([0f4ed2c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/0f4ed2c0968618751392f3644546b54e8c4aae07)), closes [#171](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/171)


### Bug Fixes

* saga commands declared as nested types were never dispatched from the outbox ([e1bccf0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e1bccf0aa4427efdd679d04dbfc6f7cc38fa1645))
* the documented EF outbox setup dead-lettered saga commands ([e1bccf0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e1bccf0aa4427efdd679d04dbfc6f7cc38fa1645))
* the Redis outbox dispatched each saga command on every replica ([e1bccf0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e1bccf0aa4427efdd679d04dbfc6f7cc38fa1645))

## [3.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v3.1.0...ZeroAlloc.Saga-v3.1.1) (2026-09-25)


### Bug Fixes

* mark released analyzer rules and public api as shipped and automate the move ([#169](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/169)) ([5b9dfa4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/5b9dfa49007bc06bf2bda36131b840d0054f7cc3))

## [3.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v3.0.0...ZeroAlloc.Saga-v3.1.0) (2026-09-22)


### Features

* support SQL Server in ZeroAlloc.Saga.Orm ([#157](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/157)) ([f02be57](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/f02be57db03a04e6a23876981c64ee49859e9d47))

## [3.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v2.0.4...ZeroAlloc.Saga-v3.0.0) (2026-09-20)


### ⚠ BREAKING CHANGES

* a custom ISagaStore that throws a raw DbUpdateConcurrencyException or DbUpdateException is no longer recognised as a conflict and will not be retried. The failure is silent, so it will not surface as an error. Implement ISagaConcurrencyConflict on the store's conflict exception, or throw EfCoreSagaConcurrencyException when wrapping an EF Core failure. The stores shipped here are unaffected.

### Features

* add ZeroAlloc.Saga.Orm durable store ([#148](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/148)) ([46286de](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/46286ded037d778eac212fe3254d6d1ecb895bda))
* replace the core's closed backend sets with open contracts ([#145](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/145)) ([9a046a3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/9a046a37bed189f57ab370cb07132bf568a983f1))

## [2.0.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v2.0.3...ZeroAlloc.Saga-v2.0.4) (2026-09-20)


### Bug Fixes

* stamp the assembly with the release version ([#140](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/140)) ([0eeccfa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/0eeccfa75c4984199eafc17bbfb22cb6160e152a))

## [2.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v2.0.2...ZeroAlloc.Saga-v2.0.3) (2026-09-20)


### Bug Fixes

* declare current sibling package versions ([#138](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/138)) ([e35765f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e35765f225581636aa881cff4153ea20b46ca323))

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/ZeroAlloc.Saga-v2.0.1...ZeroAlloc.Saga-v2.0.2) (2026-09-19)


### Bug Fixes

* collapse to a single release-please component so every commit can release ([#134](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/134)) ([68df877](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/68df8774ed29bb2ea79548f96ac39d2acfcddff3)), closes [#98](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/issues/98)

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/compare/v1.0.0...v1.1.0) (2026-04-29)


### Features

* **saga.generator:** AddXxxSaga() implicitly calls AddMediator() and routes through SagaStoreRegistrar ([eecf72c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/eecf72cc371ee892efe377a24cc0b08afec4ec20))
* **saga.generator:** emit Snapshot/Restore + ISagaPersistableState per saga ([d1dc37a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/d1dc37a8cf3a21123864374daa2472b9d9429963))
* **saga.generator:** extract StateFieldInfo + ZASAGA014/015 descriptors ([796f8e2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/796f8e202eb340996f345d1e5c61707c15d16c3f))
* **saga.generator:** wire ZASAGA015 syntactic backend detection + diagnostic tests ([fc98b7b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/fc98b7b4eb7bedfcaa000e08c0eea2e7b094c9ca))
* **saga:** add [NotSagaState] escape-hatch attribute ([bb5d2e1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/bb5d2e10edc85a814bc0062caac2593c03406b10))
* **saga:** add ISagaPersistableState interface for backend state round-trip ([8ae2400](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/8ae240076429954b49fea70672878c771b7144a7))
* **saga:** add SagaStateReader ref struct mirroring writer ([a077b9a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/a077b9aaf250e34fc7c46a043a57c424a3497303))
* **saga:** add SagaStateVersionMismatchException + SagaConcurrencyException ([e1bc7f8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/e1bc7f8e6c198c509d27f0e8b7b9813c9e39df80))
* **saga:** add SagaStateWriter ref struct for state serialization ([683b7d5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/683b7d5949a9c700c97dcdbc3458e15db878c7bf))
* **saga:** expose IsEfCoreBackend flag + SagaStoreRegistrar indirection ([f3383d0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/f3383d036ec0a69c7eb8fa9d153e7861407e571d))
* **saga:** v1.1 — ISagaPersistableState, byte serializer, ZASAGA014/015 ([5ac16a4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/5ac16a4013f9034e887a113a983f7e9f268ac3c1))


### Bug Fixes

* **saga.generator:** drop pointless default! init on nullable Restore temp ([ac9e7bb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/ac9e7bb3f2fe7cbfd74c36e85f693e09c303d0fa))
* **saga.generator:** emit predefined C# keywords without global:: prefix ([42a1a00](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/42a1a003f309330542da70e237d2ec46e2a50a2c))
* **saga:** drop framework-convention auxiliary ctors on sealed exceptions ([ca45925](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/ca45925f47fd9920ac9c8d29bc0094737e87b0d6))
* **saga:** preserve null-vs-empty round-trip for byte[]? state fields ([489e5bc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/489e5bc9f931eafc64121fa95149d2c58104217d))


### Documentation

* prep for v1.1 release ([7e5a1ed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/7e5a1edac476a8605380b64d892268e69490776d))


### Miscellaneous Chores

* **release:** tag v1.1.0 ([7ac8399](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/7ac83990fc6eac0bab2fc022c9a26100154d1edf))

## 1.1.0

Additive release that prepares the runtime + generator for v1.1 durable
backends. The first durable backend, `ZeroAlloc.Saga.EfCore` 1.0.0, ships
in subsequent PRs from the same repo.

### Features

- **`ISagaPersistableState`** — every `[Saga]` class implements it via a
  generator-emitted partial. Backends use the interface to round-trip
  saga state across process boundaries.
- **`SagaStateWriter` / `SagaStateReader`** — zero-allocation, AOT-safe
  ref structs for typed binary serialization. Cover all primitives,
  `string` (UTF-8), `Guid`, `DateTime`, `DateTimeOffset`, `TimeSpan`,
  `byte[]`, plus Nullable wrappers.
- **`SagaStateVersionMismatchException`** + **`SagaConcurrencyException`** —
  surfaced by backends on version-byte mismatch and exhausted OCC retries.
- **`[NotSagaState]`** — escape hatch attribute to exclude a property/field
  from generator-emitted Snapshot/Restore.
- **Generator emits Snapshot/Restore** per `[Saga]` class via field
  inspection — supports primitives, enums, `string`, well-known structs
  (DateTime/DateTimeOffset/TimeSpan/Guid), `[TypedId]`-attributed types
  and the common `record struct Foo(TPrim Bar)` shape, `byte[]`, and
  Nullable wrappers thereof.
- **Conditional store registration** — generator-emitted `AddXxxSaga()`
  inspects `ISagaBuilder.IsEfCoreBackend` at composition time. Default
  remains `InMemorySagaStore<,>`; durable backends flip the flag and
  install their concrete store via the new `SagaStoreRegistrar`
  indirection point.
- **Implicit `AddMediator()`** — generator-emitted `AddXxxSaga()` now
  calls `services.AddMediator()` first. Users no longer need a separate
  `services.AddMediator()` call before `AddSaga()`.
- **2 new diagnostics**:
  - `ZASAGA014` (Error) — Saga state field has an unsupported type.
    Tells the user what's supported and how to escape with `[NotSagaState]`.
  - `ZASAGA015` (Info, suppressible) — saga commands should be idempotent
    under durable backends. Fires when `WithEfCoreStore`/`WithRedisStore`
    is detected in the same compilation.

### Public API additions

```csharp
namespace ZeroAlloc.Saga;
public interface ISagaPersistableState
{
    byte[] Snapshot();
    void Restore(ReadOnlySpan<byte> data);
    string CurrentFsmStateName { get; }
    void SetFsmStateFromName(string stateName);
}
public readonly ref struct SagaStateWriter;
public ref struct SagaStateReader;
public sealed class SagaStateVersionMismatchException : Exception;
public sealed class SagaConcurrencyException : Exception;
[AttributeUsage(...)] public sealed class NotSagaStateAttribute : Attribute;
public interface ISagaBuilderMutable { bool IsEfCoreBackend { get; set; } }
public static class SagaBuilderMutationExtensions { void SetEfCoreBackend(this ISagaBuilder); }
public static class SagaStoreRegistrar
{
    static void SetRegistrar(Action<ISagaBuilder> registrar);
    static void Apply<TSaga, TKey>(ISagaBuilder builder);
    static void OverrideStore<TSaga, TKey, TStore>(ISagaBuilder builder);
}
```

### Backwards compatibility

- Existing `[Saga]` classes from v1.0 continue to compile and run unchanged.
  The new `Snapshot()`/`Restore()` methods are emitted by the generator
  automatically as part of the partial-class completion.
- `InMemorySagaStore<,>` remains the default backend — no behavioural
  change for users who don't opt into a durable backend.
- `AddSaga()`'s shape is unchanged; the implicit `AddMediator()` is
  idempotent (`TryAdd*`) so users who still call it explicitly suffer
  nothing.

## 1.0.0 (2026-04-29)


### Features

* add ISagaBuilder + AddSaga() DI extension ([cce4e12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/cce4e129981ea481d64a04c54f8429866dd47f63))
* add ISagaManager + SagaManager + ISagaCompensationDispatcher ([3ea663f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/3ea663fac7f8b9e1119e7bd9fffd588430e84a03))
* add ISagaStore&lt;TSaga,TKey&gt; + InMemorySagaStore default ([42f2dba](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/42f2dba935370d76bfa4cd54b64bd2001eaefb5f))
* add public Saga, Step, CorrelationKey attributes ([8386152](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/83861522d35e23d877c29486a845d0a6189ca2b7))
* add SagaLockManager&lt;TKey&gt; for per-saga serialization ([0b8ca8a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/0b8ca8a4c9588570de9e7a4d3e7b7d4acfcf8c4c))
* AOT smoke + sample + docs + 1.0.0 release ([8423492](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/842349245aa2b88c1b54ffa89b93d40751784220))
* diagnostics ZASAGA001-013 + 3 code-fix providers ([fb8a2ca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/fb8a2cacb03180c7eb19677ce2e8a550b8dabb5e))
* **diagnostics:** code-fix providers for ZASAGA001/007/009 ([cd3dc3d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/cd3dc3d61162a4ea18eb9705e798ef8a9498a997))
* **diagnostics:** wire ZASAGA001-013 reporting into generator ([8b87196](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/8b871966bf7daa54100359724c47b486c395e06e))
* **generator:** emit AOT-safe AddXxxSaga DI extension and compensation dispatcher ([60d9db4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/60d9db4a32e90ab29bbeebac84af0e70fca3ddcc))
* **generator:** emit Fsm property on user's saga partial class ([19e4fd0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/19e4fd09318f2f31106d1bda324e9d43afbec7c2))
* **generator:** emit inline FSM partial class per [Saga] ([0f4cebd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/0f4cebdeb7f3c4930228a6a8e91e4d58ed31f68a))
* **generator:** emit per-event INotificationHandler with forward and compensation cascade ([23ea815](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/23ea815f0007fb380af16e04f1c921fe6f4b894a))
* **generator:** emit static correlation-dispatch class per [Saga] ([5c638b1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/5c638b1da9d8677913a3ba67996bb0d40c482988))
* **generator:** SagaGenerator skeleton + SagaModel ([0072efa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/0072efa24ce138c3dceb345c69a15660bf482dc9))
* runtime + source generator + happy-path tests ([19647f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/19647f23cc0f0a7b03042c6f9d9b6e54e8e0e666))
* **samples:** add AotSmoke — minimal saga e2e for AOT publish ([3509c61](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/3509c61c0f5d5cfce2c56983aae7b746d9e7ccc9))
* **samples:** add OrderFulfillment demo ([00eb426](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/00eb4263f376be700827cfc5daec2b0b0dd6f4cc))


### Documentation

* **changelog:** add 1.0.0 entry ([1e91e37](https://github.com/ZeroAlloc-Net/ZeroAlloc.Saga/commit/1e91e374095e6dd78e859195de8cbad1fe2c1ce5))

## 1.0.0

Initial stable release of `ZeroAlloc.Saga` — source-generated, AOT-compatible
multi-step saga orchestration for the ZeroAlloc ecosystem.

### Summary

`ZeroAlloc.Saga` lets you express long-running business workflows as a
partial class. The source generator emits a state-machine, one
`INotificationHandler<T>` per subscribed event, a correlation dispatcher,
and AOT-safe DI registrations. Compensation runs in reverse declaration
order on failure events tagged with `CompensateOn` (or via the
`ISagaManager.CompensateAsync` ops API). InMemory persistence is the
default v1.0 backend; durable backends ship in v1.1.

### Features

- **Authoring attributes:** `[Saga]`, `[Step(Order, Compensate, CompensateOn)]`,
  `[CorrelationKey]` — a saga is a partial class, nothing more.
- **Source generator:** emits an FSM companion class, partial-class
  completion, one notification handler per event, a correlation-dispatch
  helper, and an `AddXxxSaga()` DI extension per `[Saga]` class.
- **Compensation:** reverse-cascade compensation triggered automatically
  by `CompensateOn` failure events, or operationally by
  `ISagaManager<TSaga, TKey>.CompensateAsync(key, ct)`.
- **Type-safe correlation:** `[CorrelationKey]` methods per event type;
  the generator validates that every step's input event (and every
  `CompensateOn` event) has a matching key extractor.
- **Per-saga concurrency:** `SagaLockManager<TKey>` keyed by correlation
  ID serializes events for the same saga while letting different saga
  instances run in parallel.
- **InMemory persistence:** `InMemorySagaStore<TSaga, TKey>` —
  `ConcurrentDictionary`-backed, by-reference semantics, suitable for
  tests, prototypes, and single-process deployments.
- **Native AOT-compatible:** no reflection, no open-generic resolution
  at runtime, concrete-closed-type DI registrations. CI publishes
  `samples/AotSmoke/` with `PublishAot=true` on every push and asserts
  the saga reaches `Completed` and is removed from the store.
- **13 source-generator diagnostics** (`ZASAGA001`-`ZASAGA013`) covering
  partial declarations, shape errors, correlation-key contracts, step-order
  contiguity, compensation method binding, and cross-saga subscription
  mismatches.
- **3 code-fix providers:** `ZASAGA001` (Make partial), `ZASAGA007`
  (Renumber steps), `ZASAGA009` (Add compensation method).
- **Documentation:** `docs/concepts.md`, `docs/correlation.md`,
  `docs/compensation.md`, `docs/diagnostics.md` — diagnostic help links
  resolve to the diagnostics page.
- **Samples:** `samples/OrderFulfillment/` (full demo with happy path,
  compensation, orphan handling, and manual compensation),
  `samples/AotSmoke/` (CI-published).

### Public API surface

```csharp
namespace ZeroAlloc.Saga;
public sealed class SagaAttribute : Attribute;
public sealed class StepAttribute : Attribute { int Order; string? Compensate; Type? CompensateOn; }
public sealed class CorrelationKeyAttribute : Attribute;

public interface ISagaStore<TSaga, TKey>      where TSaga : class, new() where TKey : notnull, IEquatable<TKey>;
public interface ISagaManager<TSaga, TKey>    where TSaga : class, new() where TKey : notnull, IEquatable<TKey>;
public interface ISagaBuilder;
public sealed class InMemorySagaStore<TSaga, TKey>;
public sealed class SagaManager<TSaga, TKey>;
public sealed class SagaLockManager<TKey>;
public static class SagaServiceCollectionExtensions { ISagaBuilder AddSaga(this IServiceCollection); }
```

Per `[Saga]` class the generator extends `ISagaBuilder` with an
`AddXxxSaga()` method that registers every concrete-closed-type pair.

### Hard dependencies

- `ZeroAlloc.Mediator` 2.0.x — `INotification`, `IRequest`, `IMediator.Send`
- `Microsoft.Extensions.DependencyInjection` 9.0.x — DI surface
- `Microsoft.Extensions.Logging.Abstractions` 9.0.x — saga-handler loggers

### Known limitations (deferred to later phases)

- **InMemory is not durable** — process crash loses all in-flight sagas.
  Durable backends (`ZeroAlloc.Saga.EfCore`, `ZeroAlloc.Saga.Redis`) ship
  in v1.1. Documented prominently in README.
- **`SagaLockManager<TKey>` grows monotonically** — ~80 bytes per unique
  correlation key, never evicted. Bounded eviction lands in v1.x for
  high-cardinality workloads (BACKLOG #17).
- **No timeouts / deadlines.** v1.0 sagas wait indefinitely for the
  next event. v1.3 adds `[Step(TimeoutMs = ...)]` via the Scheduling
  integration.
- **No telemetry.** No spans, counters, or histograms. v1.4 ships
  `ZeroAlloc.Saga.Telemetry` bridge.
- **No serialization / rehydration.** `TSaga` is held by reference;
  durable backends in v1.1 add the snapshot helpers (BACKLOG #13).
- **No saga-state versioning / migration** — v1.1+ (BACKLOG #14).
- **No explicit start API** — `OrderPlaced` (or any first-step event)
  is the implicit start. Explicit start surface in v1.x (BACKLOG #15).
- **No choreography mode** — v1.0 is orchestration-only. Choreography
  is a v1.5 stretch (BACKLOG #12).
- **No EventSourcing-backed store** — v1.5 stretch via
  `ZeroAlloc.Saga.EventSourcing` (separate ES feature).
- **Diagnostics scope** — v1.0 ships 13 diagnostics; full unreachable-step
  analysis, step-input/output type-chain validation, and cycle detection
  in the step graph are deferred to v1.x (BACKLOG #11).

### Migration notes

None — this is the first release, and there is nothing prior to migrate
from. Subsequent minor versions will follow Semantic Versioning.

### Acknowledgements

`ZeroAlloc.Saga` v1.0 is the capstone of a campaign across the ZeroAlloc
ecosystem that built up to it:

- `ZeroAlloc.Mediator 2.0` — the notification + request dispatch surface
  that sagas subscribe to and emit through.
- `ZeroAlloc.StateMachine 1.0` — the FSM-on-a-partial-class pattern that
  the saga generator emits as a companion type.
- `ZeroAlloc.Pipeline` — the behaviours pipeline composed transitively
  via Mediator.
- `ZeroAlloc.Resilience.Generator` — the bundled-generator-as-analyzer
  packaging precedent that `ZeroAlloc.Saga` follows (single nupkg, no
  separate `.Generator` install).
- The `[TypedId]` convention from earlier ecosystem work — what makes
  strongly-typed correlation keys (`OrderId(int)` etc.) idiomatic at
  the call site.

Without that platform underneath, Saga would have to reinvent dispatch,
state-machine encoding, and packaging conventions from scratch. Instead,
it composes them.
