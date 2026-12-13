# Startup and execution

1. `MainActivity`, `BootReceiver`, or an explicit service action requests the foreground service.
2. The service loads `image-runtime-settings.json` and `orchestrator-settings.json`, and refuses incomplete settings.
3. `AndroidCollectorRuntime` creates logging, HTTP, registry, extractor, runtime, and background services from `HoneyGain.ImageRuntime`, and the orchestrator client from `HoneyGain.Orchestrator.Client`.
4. The orchestrator returns account credentials for the configured device.
5. `CredentialApplyingImageRunner` applies the returned credentials before calling `ImageRunner` repeatedly.
6. The image is resolved, extracted if necessary, launched through proot, and supervised.
7. Progress and child output reach the file log and the main-screen reader.
8. Cancellation disposes the runtime and clears progress state.
