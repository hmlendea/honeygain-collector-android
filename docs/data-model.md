# Data model

## Settings

`OrchestratorSettings` from `HoneyGain.Orchestrator.Client` holds the persisted orchestrator endpoint, device name, and API key. `DeviceSettings` from the same package holds the server-assigned collecting settings (`retryIntervalMinutes`, `collectingNetwork`, `batteryLevelLimit`, `allowCollectingOnMobileDataWhileRoaming`, `wifiSsidBlacklist`); they are not persisted locally apart from `retryIntervalMinutes`. `ImageRuntimeSettings` from `HoneyGain.ImageRuntime` holds the image configuration and runtime account credentials. `JsonSettingsStore` uses camelCase JSON and case-insensitive reads. `isGatheringEnabled` is the owner's gathering intent: the main-screen toggle is its only writer, and the service reads it to decide whether to keep retrying.`

## Image state

An image is identified by a filesystem label such as `linux-arm64-<digest-without-prefix>`. Its runtime root is the `rootfs` child directory. `current-image` records the active image directory. `LocalImageInventory` reports label, derived digest, completeness, active status, and byte size.

The effective image selection prefers the pointer target, then the newest complete image, then the newest image of any completeness.

## Logs

`NuciLog` writes line-oriented records to `logs/collector.log` and retains rotated files. `CollectorLogReader` returns the newest configured number of non-empty lines. `CollectorLogEntry` preserves the raw record for inspection and derives a short timestamp/message summary for the list view.

## Runtime contract

`RuntimeLaunchPlan` carries the extracted runtime root, ordered executable arguments, and environment variables. `RuntimePlanBuilder` applies the account values to both the command line and `EMAIL`, `PASSWORD`, and `DEVICE_NAME`.

The launch plan, the runtime contracts, and the settings types are supplied by the `HoneyGain.ImageRuntime` package.
