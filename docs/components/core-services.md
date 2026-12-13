# Core services

The gatherable services come from the `HoneyGain.ImageRuntime` package. `OrchestratorClient` obtains account credentials for the configured device using the configured API endpoint and bearer key. `ImageRunner` then obtains a registry token, resolves the platform manifest, downloads and extracts missing layers, starts the image, records the active image, and prunes older images. `BackgroundImageRunner` repeats this operation, retrieves a fresh account from the orchestrator on every attempt, and supervises the running execution.

The services communicate through `IAccountSource`, `IRegistryClient`, `IImageExtractor`, `IRuntimeExecutor`, `IImageRuntimeLog`, and `IImageRuntimePaths`. This makes network, archive, process, and filesystem behaviour replaceable in the package's own tests.
