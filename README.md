[![Donate](https://img.shields.io/badge/-%E2%99%A5%20Donate-%23ff69b4)](https://hmlendea.go.ro/funding)
[![Build Status](https://github.com/hmlendea/honeygain-collector-android/actions/workflows/dotnet.yml/badge.svg)](https://github.com/hmlendea/honeygain-collector-android/actions/workflows/dotnet.yml)
[![Security Scan](https://github.com/hmlendea/honeygain-collector-android/actions/workflows/security.yml/badge.svg)](https://github.com/hmlendea/honeygain-collector-android/actions/workflows/security.yml)
[![License](https://img.shields.io/github/license/hmlendea/honeygain-collector-android)](https://github.com/hmlendea/honeygain-collector-android/blob/master/LICENSE)

# HoneyGain Collector for Android

An Android application that downloads the latest `honeygain/honeygain` image from Docker Hub, stores it privately on the device, extracts it, and runs the resulting program directly, without Docker, without a container runtime, and without the official application.

## 📑 Table of Contents

- [How It Works](#how-it-works)
- [Capabilities](#capabilities)
- [Usage](#usage)
- [Execution Mode](#execution-mode)
- [System Requirements](#system-requirements)
- [Installation](#installation)
- [Configuration](#configuration)
- [Permissions](#permissions)
- [Privacy and Data](#privacy-and-data)
- [Development](#development)
  - [Requirements](#requirements)
  - [Build](#build)
  - [Test](#test)
  - [Run](#run)
- [GitHub Actions](#github-actions)
- [Project Structure](#project-structure)
- [Architecture](#architecture)
- [Roadmap](#roadmap)
- [Documentation](#documentation)
- [Contributing](#contributing)
- [Code of Conduct](#code-of-conduct)
- [Security](#security)
- [Support](#support)
- [Project Engagement](#project-engagement)
- [License](#license)

## How It Works

1. The device asks the Docker registry for an anonymous access token that is scoped to pulling `honeygain/honeygain`.
2. It resolves the `latest` manifest and selects the entry that matches the processor architecture of the device.
3. It downloads every layer of the platform manifest, verifies the extraction bounds, and unpacks the layers into a private runtime root, resolving the paths of the OCI image layout inside that root.
4. It starts the program from the extracted file system, which is the same `/app/honeygain` binary that the official image declares as its entry point.
5. It passes the account details to the binary as `tou-accept -email <address> -pass <password> -device <name>`, matching the documented container invocation, and also through the `EMAIL`, `PASSWORD`, and `DEVICE_NAME` environment variables.

Images are stored per digest, so a run whose digest matches the extracted image reuses the existing files and skips the download.

## ✨ Capabilities

- **Latest image tracking** — the registry tag is resolved on every run, and the platform manifest digest is recorded in the interface.
- **Architecture matching** — `arm64-v8a`, `armeabi-v7a`, and `x86_64` devices select the matching `linux/arm64`, `linux/arm`, or `linux/amd64` manifest.
- **Bounded extraction** — the total extracted size, the entry count, and the compression ratio are capped, and every entry is verified to remain inside the runtime root.
- **Symbolic link handling** — absolute targets are retained so they resolve inside the guest file system, while relative targets are validated against the runtime root.
- **Settings page** — the device name, the orchestrator URL, the orchestrator API key, and every server-assigned collecting setting (retry interval, collecting network, minimum battery level, roaming, and blocked Wi-Fi networks) are edited in the application; saving applies them locally and on the orchestrator.
- **Mandatory device name** — the user enters the name under which the account registers the device; nothing is detected or invented.
- **Donate button** — opens the funding page of the author, with the same appearance as the reference projects.
- **Dark theme** — follows the device system theme with dedicated dark colours and system-bar contrast.
- **Foreground service** — keeps the collector running with an ongoing notification.
- **Continuous recovery** — while the owner leaves gathering enabled, stopped or failed image runs retry continuously and retrieve a fresh account from the orchestrator before every attempt.
- **Automatic start** — the collector starts after the device boots and after the application is updated, when the option is enabled.
- **Battery exemption** — requests the exemption that a permanently running collector requires.
- **Activity log** — the recent progress, the download steps, and the output of the image are shown on the main screen and retained in a log file.
- **Single stored image** — only the latest image version is kept; when a new digest is extracted the previous version is removed automatically, and the main screen reports the size and completeness of the one image.
- **Romanian language** — the interface is available in English and Romanian, and follows the language of the device; on Android 13 and newer the per-application language can also be selected in the system settings.

## 🚀 Usage

1. Open the application.
2. Tap Settings, enter the device name, the orchestrator URL, and the orchestrator API key, and save.
3. Tap Gather now. The application retrieves a fresh account from the orchestrator, resolves the latest image, extracts it, and starts it; each retry retrieves a fresh account.
4. Leave the gathering toggle enabled to allow continuous recovery, or turn it off manually to stop retries.
5. Read the recent activity at the bottom of the main screen to follow the download and the output of the program.

## Execution Mode

The image is a dynamically linked Linux program that depends on the C library and on `libhg.so.2.0.0`, both of which come from the Debian file system of the image. Android does not provide a glibc-compatible loader and, on modern releases, forbids executing files from the application data directory, so the application runs the image through **proot**, a user-space implementation of `chroot`.

The bundled proot runs the image inside a user-space chroot, so the program sees the Debian file system at `/` without any superuser access. Its executable and its dependencies ship as native libraries of the application, so Android permits their execution, and the guest file system receives a `resolv.conf` with the name servers of the active network so that the image can resolve DNS. The unmodified image contents run; no Docker, container runtime, or emulation layer is involved.

## 🖥️ System Requirements

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| Android | 10 (API 29) | 14 (API 34) or newer |
| Processor | 64-bit ARM, 32-bit ARM, or x86-64 | 64-bit ARM |
| Superuser access | Not required | Not required |
| .NET SDK for building | 10.0 | 10.0 or newer |

## 📦 Installation

The application is distributed as a GitHub release APK.

1. Install the APK.
2. Open the application and allow notifications.
3. Open the Settings page and enter the orchestrator URL and the orchestrator API key.
4. Enter the device name that the orchestrator should assign an account to; it must be unique to this device.
5. Allow the battery optimisation exemption so that the collector keeps running.
6. Enable the collector from the main screen, or enable the automatic start so that the collector starts with the device.

## ⚙️ Configuration

The image runtime settings are stored in `image-runtime-settings.json` and the orchestrator settings are stored in `orchestrator-settings.json`, both in the private `files` directory of the application. The Settings page writes those files; the defaults below apply to every key that the files do not contain.

`image-runtime-settings.json`:

```json
{
  "registryHost": "registry-1.docker.io",
  "registryAuthenticationHost": "auth.docker.io",
  "registryServiceName": "registry.docker.io",
  "imageRepository": "honeygain/honeygain",
  "imageTag": "latest",
  "deviceName": "my-android",
  "isAutoStartEnabled": false,
  "isGatheringEnabled": false,
  "maximumExtractedBytes": 4294967296,
  "maximumArchiveEntries": 200000,
  "maximumLogLines": 400,
  "retryIntervalMinutes": 10
}
```

`orchestrator-settings.json`:

```json
{
  "deviceName": "my-android",
  "url": "https://orchestrator.example.org/api",
  "apiKey": "[[API_KEY]]"
}
```

| Key | Meaning |
|-----|---------|
| `registryHost` | The host that serves the manifests and the blobs. |
| `registryAuthenticationHost` | The host that issues the anonymous pull token. |
| `registryServiceName` | The service name that the token request declares. |
| `imageRepository` | The repository of the image. |
| `imageTag` | The tag that is resolved on every run. |
| `deviceName` | The device name that the image registers with HoneyGain and that the orchestrator assigns an account to. Required, and entered by the user. |
| `orchestrator.url` | The absolute HTTPS address of the HoneyGain Orchestrator. |
| `orchestrator.apiKey` | The bearer key that authorises the account request. |
| `isAutoStartEnabled` | Starts the collector after the device boots and after the application is updated. |
| `isGatheringEnabled` | Records whether the owner enabled gathering. It is written only by the main-screen toggle, is never changed by the application, a failure, or a retry, and keeps the retry running until the owner turns gathering off. |
| `maximumExtractedBytes` | The largest total size to which the layers may extract. |
| `maximumArchiveEntries` | The largest number of entries that one layer may contain. |
| `maximumLogLines` | The number of lines that the main screen retains. |
| `retryIntervalMinutes` | The interval between a failure or an exit and the next run. |

The e-mail address and the password retrieved from the orchestrator, and the device name, are passed to the image as `tou-accept -email <address> -pass <password> -device <name>`, matching the documented container invocation, and also through the `EMAIL`, `PASSWORD`, and `DEVICE_NAME` environment variables. They are never written to the log.

## 🔑 Permissions

| Permission | Required | Purpose |
|------------|----------|---------|
| `INTERNET` | Yes | Downloads the image and runs the account traffic. |
| `FOREGROUND_SERVICE`, `FOREGROUND_SERVICE_DATA_SYNC` | Yes | Keeps the collector running outside the foreground. |
| `POST_NOTIFICATIONS` | Yes | Shows the ongoing collector notification. |
| `RECEIVE_BOOT_COMPLETED` | No | Starts the collector after the device boots. |
| `REQUEST_IGNORE_BATTERY_OPTIMIZATIONS` | No | Requests the exemption that keeps the collector running. |
| `WAKE_LOCK` | No | Keeps the device awake while the collector runs. |

## 🛡️ Privacy and Data

The application stores the orchestrator settings in order to retrieve the account credentials for the image it runs, and it forwards the account traffic that the image produces. It does not collect analytics, telemetry, or diagnostics.

Downloaded images, extracted runtime files, and logs are kept inside the private `files` directory of the application and are removed when the application data is cleared. See [PRIVACY.md](PRIVACY.md) for the full statement.

## 🛠️ Development

### Requirements

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- The `android` .NET workload (`dotnet workload install android`)
- JDK 17
- An Android SDK with platform 36 installed

### Build

```bash
dotnet workload install android
dotnet build HoneyGain.Collector.Android/HoneyGain.Collector.Android.csproj -f net10.0-android
```

### Test

```bash
dotnet test HoneyGain.Collector.Android.slnx
dotnet test HoneyGain.Collector.Android.IntegrationTests/HoneyGain.Collector.Android.IntegrationTests.csproj
dotnet test HoneyGain.Collector.Android.UnitTests/HoneyGain.Collector.Android.UnitTests.csproj
```

The unit-test scope is documented in [docs/unit-testing.md](docs/unit-testing.md), and the integration-test scope is documented in [docs/integration-testing.md](docs/integration-testing.md).

### Run

```bash
dotnet build HoneyGain.Collector.Android/HoneyGain.Collector.Android.csproj -f net10.0-android -t:Install
```

## ⚙️ GitHub Actions

| Workflow | Purpose | What it does |
|----------|---------|--------------|
| [.NET](https://github.com/hmlendea/honeygain-collector-android/blob/master/.github/workflows/dotnet.yml) | Continuous integration | Restores, builds, and tests the Android solution on every push and pull request to `master`. |
| [GitHub Release](https://github.com/hmlendea/honeygain-collector-android/blob/master/.github/workflows/github-release.yml) | Release delivery | Builds the release artefacts through the shared release script and publishes the APK as a release asset when a release is published. |
| [Security](https://github.com/hmlendea/honeygain-collector-android/blob/master/.github/workflows/security.yml) | Security scanning | Checks for vulnerable packages and runs CodeQL analysis on pushes, pull requests, and a weekly schedule. |
| [Dependabot configuration](https://github.com/hmlendea/honeygain-collector-android/blob/master/.github/dependabot.yml) | NuGet dependency updates | Checks the repository's .NET project manifests weekly and groups test dependencies into pull requests. |

## 🗂️ Project Structure

| Project | Type | Purpose |
|---------|------|---------|
| `HoneyGain.Collector.Android` | Android application (`net10.0-android`) | Android UI, foreground service, ImageRuntime and Orchestrator.Client integration, battery exemption, and native proot libraries. |
| `HoneyGain.ImageRuntime` | NuGet package (`2.0.0`) | Shared registry, extraction, persistence, runtime, logging, and retry orchestration. |
| `HoneyGain.Orchestrator.Client` | NuGet package (`1.1.0`) | Typed account assignment and collecting-settings client for the HoneyGain orchestrator. |
| `HoneyGain.Collector.Android.UnitTests` | NUnit unit tests (`net10.0`) | Fast, deterministic tests for platform-independent collector contracts and state. |

## 🏗️ Architecture

HoneyGain.Collector.Android separates the platform-independent collector from the Android host so that the registry, extraction, and launch planning can be tested without an Android runtime.

See the [ARCHITECTURE.md](ARCHITECTURE.md) for the system context, principal components, runtime processes, ownership boundaries, dependencies, constraints, and extension points.

## 🗺️ Roadmap

See [ROADMAP.md](./ROADMAP.md) for planned work and forthcoming changes.

## 📚 Documentation

The documentation describes the repository structure, implementation boundaries, runtime flows, configuration, persistence, testing, and maintenance guidance.

| Resource | Description |
|----------|-------------|
| [Documentation index](./docs/INDEX.md) | Master navigation for the repository documentation. |
| [Quick start](./docs/quick-start.md) | User setup and contributor prerequisites. |
| [Architecture](./docs/architecture.md) | Core, Android host, composition, and ownership boundaries. |
| [Flows](./docs/flows/startup-and-execution.md) | Startup, image processing, persistence, and retry flows. |
| [Testing](./docs/testing.md) | Test projects, commands, and device-validation boundaries. |
| [Unit testing](./docs/unit-testing.md) | Deterministic unit-test scope and commands. |

## 🤝 Contributing

You are welcome to submit any suggestion, feedback, or modification to this project.

When doing so, please:
- Maintain cross-platform compatibility
- Submit focused pull requests that conform to the existing code style
- Maintain your branch synchronised with `master`
- Revise the documentation when functionality changes
- Properly test all modifications, including edge cases and error conditions
- Include tests for additional or modified functionality
- Raise a new [issue](https://github.com/hmlendea/honeygain-collector-android/issues) for problems or suggestions

See the [Contributing Guidelines](./CONTRIBUTING.md) for details on how to report issues, suggest enhancements, and submit changes.

## 📜 Code of Conduct

See the [Code of Conduct](./CODE_OF_CONDUCT.md) for the standards of conduct expected in all project spaces.

## 🔒 Security

HoneyGain Collector for Android runs a downloaded image with the account details that the owner enters, so it bounds every download, verifies every archive entry against its runtime root, and never writes the credentials to the activity log.

For information on reporting security vulnerabilities, see the [Security Policy](./SECURITY.md).

## 💬 Support

For support, please [open an issue](https://github.com/hmlendea/honeygain-collector-android/issues).

## 💝 Project Engagement

Discovered a problem with HoneyGain Collector for Android or have a suggestion for it? [Open an issue](https://github.com/hmlendea/honeygain-collector-android/issues)!

If you find this project useful, consider [funding it](https://hmlendea.go.ro/funding) or starring ⭐️ it on GitHub!

[![Donate](https://raw.githubusercontent.com/hmlendea/readme-assets/master/donate_generic.png)](https://hmlendea.go.ro/funding)

## 📄 License

This project is being distributed under the `GNU General Public License v3.0 or later`.
See [LICENSE](./LICENSE) for additional information.