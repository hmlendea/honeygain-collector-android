# Change guide

## Runtime behaviour

Runtime behaviour belongs to the `HoneyGain.ImageRuntime` package. Report or contribute registry, extraction, runtime, settings, and orchestration changes upstream instead of reimplementing them here. This repository changes only how the package is composed and how the Android host behaves.

## Android behaviour

Use `AndroidCollectorRuntime` as the composition root. Changes to the service, boot receiver, permissions, layouts, or native libraries require device validation.

## Registry or image format

Do not reimplement registry models, address construction, extraction, or runtime planning. Update the `HoneyGain.ImageRuntime` package reference when the protocol or the image format changes.

## Settings

When adding or renaming persisted keys, update `ImageRuntimeSettings`, the settings UI, resource strings, README configuration, and this documentation. Treat the JSON shape as user data and raise the change upstream when it belongs to the package.

## Logging

Add new operations or fields through the `HoneyGain.ImageRuntime` logging types, avoid sensitive values, and verify both file output and main-screen summaries.

## Documentation

Update the affected flow, component, invariant, and root-document links. Build the solution and inspect the generated APK when Android behaviour changes.
