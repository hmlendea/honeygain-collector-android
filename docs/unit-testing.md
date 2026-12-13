# Unit testing

`HoneyGain.Collector.Android.UnitTests` is a fast NUnit project for deterministic, platform-independent collector behaviour. Production platform sources are linked into the test project so the suite does not require Android assemblies, a device, filesystem state, network access, or a process host.

## Covered scenarios

- Stable application constants, valid URL and package-name contracts, and positive notification identifiers.
- Log-entry parsing for complete, incomplete, malformed, duplicated, unknown, case-sensitive, empty, whitespace, Unicode, and separator-containing properties.
- Progress-state replacement, clearing, null rejection, boundary fractions, and concurrent writers.
- Run coordination during normal completion, failure, cancellation before acquisition, cancellation during execution, waiting cancellation, and concurrent execution.
- Settings-store validation, concrete store creation, and deterministic path construction.
- Host-architecture mapping behaviour and unsupported-architecture reporting.
- Process-launch request validation and invalid executable reporting.

## Commands

```bash
dotnet test HoneyGain.Collector.Android.UnitTests/HoneyGain.Collector.Android.UnitTests.csproj
```

The suite is intentionally separate from integration tests. Filesystem-backed settings and log persistence remain in `HoneyGain.Collector.Android.IntegrationTests`; Android activities, foreground-service lifecycle, system services, native proot execution, APK installation, and physical-device behaviour remain manual/device verification concerns.
