# Startup and execution

1. `MainActivity`, `BootReceiver`, or an explicit service action requests the foreground service.
2. The service loads `collector-settings.json` and refuses incomplete settings.
3. `AndroidCollectorRuntime` creates logging, HTTP, account source, registry, extractor, runtime, and background services from `HoneyGain.ImageRuntime`.
4. The orchestrator returns account credentials for the configured device.
5. `BackgroundImageRunner` calls `ImageRunner` repeatedly, retrieving a fresh account before each attempt.
6. The image is resolved, extracted if necessary, launched through proot, and supervised.
7. Progress and child output reach the file log and the main-screen reader.
8. Cancellation disposes the runtime and clears progress state.
