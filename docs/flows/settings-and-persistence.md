# Settings and persistence

1. `CollectorPlatform.CreateSettingsStore` creates a `JsonSettingsStore` from `HoneyGain.ImageRuntime` rooted in Android private files. `CollectorPlatform.CreateOrchestratorSettingsStore` creates the matching `JsonSettingsStore` from `HoneyGain.Orchestrator.Client` in the same directory.
2. `Load` copies defaults and merges a readable JSON document.
3. `SettingsActivity` maps input controls to `ImageRuntimeSettings` and to a `DeviceSettingsRequest`; on open it loads the server-assigned collecting settings when the orchestrator credentials are complete. 4. `DeviceSettings.Validate` rejects invalid collecting values.
5. `Validate` rejects incomplete identity, endpoint, API key, and unsafe numeric values.
6. `Save` serialises camelCase JSON to a temporary file and replaces the target, then assigns the collecting settings on the orchestrator. 7. A failed server assignment keeps the local save and reports that the orchestrator could not be updated.
8. The next service start, and every run of the running instance, loads the collecting settings from the orchestrator; account credentials remain runtime-only.
