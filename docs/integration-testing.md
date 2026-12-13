# Integration testing

`HoneyGain.Collector.Android.IntegrationTests` exercises the Android host's portable boundaries together with the `HoneyGain.ImageRuntime` package.

## Covered scenarios

- Settings persistence, defaults, malformed JSON, partial JSON, runtime-only credentials, and application contract values.
- Private storage paths, log reading, newest-entry ordering, blank-line filtering, log rotation cleanup, and progress state.
- Run serialisation, cancellation before acquisition, failure release, and concurrent operation exclusion.
- Process-launch request validation and invalid executable failure behaviour.
- Project metadata and solution registration.

The suite uses isolated temporary directories and no network, emulator, device, registry, orchestrator, container, or developer-local service.

## Commands

```bash
dotnet test HoneyGain.Collector.Android.IntegrationTests/HoneyGain.Collector.Android.IntegrationTests.csproj
```

The Android activities, foreground-service lifecycle, Android system services, native proot execution, APK installation, and physical-device behaviour remain manual/device verification concerns.
