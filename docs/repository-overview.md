# Repository overview

## Purpose

The repository builds an Android APK that runs the HoneyGain image without Docker. Runtime behaviour is delegated to the `HoneyGain.ImageRuntime` package, and the repository contains the Android host alone.

## Entry points

- `HoneyGain.Collector.Android/MainActivity.cs` displays status, controls start and stop, requests permissions, and shows recent logs.
- `HoneyGain.Collector.Android/SettingsActivity.cs` edits the device name, orchestrator URL and API key, retry interval, and automatic-start preference.
- `HoneyGain.Collector.Android/Platform/CollectorForegroundService.cs` owns the background lifetime.
- `HoneyGain.Collector.Android/BootReceiver.cs` starts the service after boot or application update when configured.
- `HoneyGain.Collector.Android/Platform/AndroidCollectorRuntime.cs` composes the `HoneyGain.ImageRuntime` and `HoneyGain.Orchestrator.Client` services and runs one image resolve, extract, and start operation.

## Scope

The application owns registry access, archive extraction, local image retention, process supervision, settings persistence, and Android integration. The extracted HoneyGain program and HoneyGain service remain external dependencies.

## Project map

| Project | Target | Responsibility |
|---|---|---|
| `HoneyGain.Collector.Android` | `net10.0-android` | Android UI, service, ImageRuntime and Orchestrator.Client composition, process launcher, and native proot libraries. |
