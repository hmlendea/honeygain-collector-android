# Dependencies

## Project dependencies

The repository contains a single Android project. Image resolution, extraction, runtime execution, logging, and settings persistence come from the `HoneyGain.ImageRuntime` NuGet package, which depends on `NuciLog.Core` transitively. The `HoneyGain.Orchestrator.Client` NuGet package owns typed account assignment and the collecting settings (retry interval, network, battery level, roaming, and Wi-Fi blacklist) for the HoneyGain orchestrator.

## Direct packages

| Package | Project | Purpose |
|---|---|---|
| `HoneyGain.ImageRuntime` 2.0.0 | Android | Registry access, extraction, runtime execution, settings persistence, and logging ports. |
| `HoneyGain.Orchestrator.Client` 1.1.0 | Android | Typed account-assignment and collecting-settings client for the HoneyGain orchestrator. |
| `NuciLog` 1.2.5 | Android | File logger that backs `ImageRuntimeLog`. |
| `NuciWeb.HTTP` 1.7.2 | Android | Configured HTTP client creation. |
| `Xamarin.AndroidX.Core` 1.15.0.1 | Android | Window insets and Android compatibility helpers. |

Native proot libraries are included under `HoneyGain.Collector.Android/Platforms/proot` and packaged for both the `arm64-v8a` and `armeabi-v7a` ABIs.
