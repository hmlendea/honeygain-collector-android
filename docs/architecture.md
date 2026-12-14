# Architecture

This document complements the root [architecture document](../ARCHITECTURE.md) with implementation-oriented navigation.

## Boundary

All image-runtime behaviour lives in the `HoneyGain.ImageRuntime` package. The `HoneyGain.Collector.Android` project supplies the Android adapters and composes the package at the composition root in `HoneyGain.Collector.Android.Platform.AndroidCollectorRuntime`. The repository contains no bespoke registry, extraction, runtime, or settings implementation.

```text
Android activities and service
        |
        v
AndroidCollectorRuntime
        |
        v
BackgroundImageRunner -> ImageRunner -> RegistryClient
                         |              |
                         v              v
                   ImageExtractor   Docker Registry
                         |
                         v
                   ProotRuntimeExecutor -> SystemProcessLauncher
```

## Composition

`AndroidCollectorRuntime` creates the HTTP client, `OrchestratorClient`, `RegistryClient`, `ImageExtractor`, `ProotRuntimeExecutor`, `ImageRunner`, and `BackgroundImageRunner`. The orchestrator client comes from `HoneyGain.Orchestrator.Client`; the image runtime services come from `HoneyGain.ImageRuntime`. The service owns the runtime until cancellation or an unrecoverable exception, and re-creates it while the owner's gathering intent remains enabled.

## Ownership

- Activities own user interaction and never perform the continuous loop themselves.
- The foreground service owns cancellation and the runtime lifetime.
- `HoneyGain.ImageRuntime` owns image and process semantics; the repository does not fork them.
- `CollectorRunCoordinator` serialises starts within one application process.

## Extension points

Implement the package ports (`IRegistryClient`, `IImageExtractor`, `IRuntimeExecutor`, `IProcessLauncher`) and supply them at the composition root. Preserve the contracts in [invariants](./invariants.md). Package-internal behaviour is tested by the package's own suites, so verify Android integration on a device.
