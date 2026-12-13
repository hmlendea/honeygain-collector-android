# Configuration

`JsonSettingsStore` from `HoneyGain.ImageRuntime` reads `image-runtime-settings.json` and `JsonSettingsStore` from `HoneyGain.Orchestrator.Client` reads `orchestrator-settings.json` from the private application files directory. Reads begin with compiled defaults, then merge valid persisted values. Writes use a temporary file followed by replacement.

## Persisted image runtime settings

| Key | Default | Purpose |
|---|---|---|
| `registryHost` | `registry-1.docker.io` | Registry manifest and blob host. |
| `registryAuthenticationHost` | `auth.docker.io` | Anonymous token host. |
| `registryServiceName` | `registry.docker.io` | Token service query value. |
| `imageRepository` | `honeygain/honeygain` | Image repository. |
| `imageTag` | `latest` | Tag resolved on each run. |
| `deviceName` | empty | Device identity sent to the image. |
| `isAutoStartEnabled` | `false` | Enables boot and update starts. |
| `isGatheringEnabled` | `false` | Records the owner's gathering intent. Written only by the main-screen toggle and never cleared by the service, so the retry loop continues until the owner turns gathering off. |
| `maximumExtractedBytes` | `4294967296` | Extraction size limit. |
| `maximumArchiveEntries` | `200000` | Per-layer entry limit. |
| `maximumLogLines` | `400` | Main-screen log limit. |
| `retryIntervalMinutes` | `10` | Delay after failure or process exit. |

`emailAddress` and `password` are runtime-only properties. They are populated from the orchestrator response by `CredentialApplyingImageRunner` and excluded from JSON serialisation.

## Persisted orchestrator settings

| Key | Default | Purpose |
|---|---|---|
| `deviceName` | empty | Orchestrator device name. |
| `url` | empty | Account-assignment API base URL. |
| `apiKey` | empty | Bearer credential for account assignment. |

## Validation

`ImageRuntimeSettings.Validate` requires a device name, positive extraction limits, positive log-line and retry values, and valid registry/image values. `OrchestratorSettings.Validate` requires a device name, an HTTPS URL, and an API key. The foreground service refuses to start when the required orchestrator credentials are absent.
