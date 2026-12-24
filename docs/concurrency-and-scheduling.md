# Concurrency and scheduling

The foreground service creates one runtime and starts `RunContinuouslyAsync`. `CollectorRunCoordinator` uses a single-entry semaphore so repeated start requests cannot create concurrent collectors.

`CredentialApplyingImageRunner` retrieves a fresh account and device settings from the orchestrator before every image run. `DeviceSettingsSyncRunner` also retrieves the server-assigned device settings immediately when the collector starts and once per hour while it remains active; retrieved settings overwrite the local retry interval and are persisted. A failed periodic retrieval leaves the last known settings unchanged and is retried at the next hourly interval. `BackgroundImageRunner` performs one image run, waits for the child process termination event, and delays for the configured retry interval before starting again. It catches a failed retrieval or run, logs it, and schedules the next attempt instead of ending the loop, so the retry continues until gathering succeeds or the owner turns gathering off. Both loops observe cancellation.

`CollectorForegroundService` loads the settings before each runtime, stops when the owner's gathering intent is disabled, and re-runs the runtime after any unexpected end. The foreground service finishes a run against the token source it started with and clears the shared source only when it still owns it, so a rapid stop and start is not cancelled by the loop that is ending.

Registry downloads are asynchronous and stream each layer. Tar extraction runs through a task because `TarReader` is synchronous. Process output is raised from process callbacks and forwarded to the logger. Shared progress state is protected by a lock; logging implementations must remain safe for concurrent output lines.
