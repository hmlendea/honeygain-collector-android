# Testing

The runtime behaviour is verified by the `HoneyGain.ImageRuntime` package and its own test suite. This repository contains no automated test project, so the remaining verification is the build and a manual pass on a device.

## Commands

```bash
dotnet build HoneyGain.Collector.Android.slnx
dotnet test HoneyGain.Collector.Android.slnx
```

The Android activities, foreground service, notification permission, battery exemption, APK installation, native proot loading, and device-specific process behaviour require manual validation on a physical or emulated Android device.
