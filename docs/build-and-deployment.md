# Build and deployment

## Local build

Requirements are the .NET 10 SDK, Android workload, JDK 17, and Android SDK platform 36. The Android project targets `net10.0-android` with minimum API 29.

```bash
dotnet workload install android
dotnet build HoneyGain.Collector.Android.slnx
dotnet publish HoneyGain.Collector.Android/HoneyGain.Collector.Android.csproj -c Release -f net10.0-android
```

The project embeds assemblies, disables the Android assembly store, and packages native proot libraries for `arm64-v8a` and `armeabi-v7a`. The release workflow publishes a separate APK for each ARM ABI so devices without 64-bit support can install the 32-bit variant.

## Continuous integration

`.github/workflows/dotnet.yml` determines the .NET major version from the Android project, installs the Android workload, restores, builds, and tests the solution on pushes and pull requests to `master`.

`.github/workflows/security.yml` checks for vulnerable packages, runs CodeQL analysis over the C# source, and publishes results to code scanning on pushes, pull requests, and a weekly schedule.

`.github/workflows/github-release.yml` publishes a signed release APK when a GitHub release is published. It derives the version from the release tag and attaches the renamed APK to that release.

`.github/dependabot.yml` checks the NuGet manifests in the repository weekly and groups test dependencies into pull requests, using the `deps:` commit prefix.

## Runtime deployment

Install the release APK on an Android 10 or newer device, configure the orchestrator settings, grant notifications where required, request battery optimisation exemption, and enable the collector. Application data is private to the package and is cleared by Android application-data deletion or uninstall.
