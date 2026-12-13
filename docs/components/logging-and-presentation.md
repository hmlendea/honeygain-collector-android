# Logging and presentation

`ImageRuntimeLog` from `HoneyGain.ImageRuntime` adapts NuciLog and publishes progress events. `AndroidCollectorRuntime` stores the latest progress in `CollectorProgressState`. `CollectorLogReader` reads newest-first records and clears current and rotated files. `CollectorLogEntry` converts NuciLog field records into a short summary while retaining the raw line. `LogEntryAdapter` renders summaries with the Android log-row layout.

The presentation layer must not transform or display passwords, API keys, or other credentials. Raw-log access should remain limited to the local device owner.
