# Core services

`The gatherable services come from the `HoneyGain.ImageRuntime` package. `OrchestratorClient` from `HoneyGain.Orchestrator.Client` obtains account credentials for the configured device using the configured API endpoint and bearer key. `CredentialApplyingImageRunner` applies those credentials before every image run. `ImageRunner` then obtains a registry token, resolves the platform manifest, downloads and extracts missing layers, starts the image, records the active image, and prunes older images. `BackgroundImageRunner` repeats this operation with the retry interval and supervises the running execution.`

The services communicate through `IOrchestratorClient`, `IRegistryClient`, `IImageExtractor`, `IRuntimeExecutor`, `IImageRuntimeLog`, and `IImageRuntimePaths`. This makes network, archive, process, and filesystem behaviour replaceable in the packages' own tests.
