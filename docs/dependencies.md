# Dependencies

## Project dependencies

The repository contains a single Android project. Image resolution, extraction, runtime execution, orchestration, logging, and settings persistence come from the `HoneyGain.ImageRuntime` NuGet package, which depends on `NuciAPI.Client` and `NuciLog.Core` transitively.

## Direct packages

| Package | Project | Purpose |
|---|---|---|
| `HoneyGain.ImageRuntime` 1.0.0 | Android | Registry access, extraction, runtime execution, settings persistence, orchestration, and logging ports. |
| `NuciLog` 1.2.5 | Android | File logger that backs `ImageRuntimeLog`. |
| `NuciWeb.HTTP` 1.7.2 | Android | Configured HTTP client creation. |
| `Xamarin.AndroidX.Core` 1.15.0.1 | Android | Window insets and Android compatibility helpers. |

Native proot libraries are included under `HoneyGain.Collector.Android/Platforms/proot/arm64-v8a` and packaged for the `arm64-v8a` ABI.
