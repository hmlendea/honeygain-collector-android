[![Donate](https://img.shields.io/badge/-%E2%99%A5%20Donate-%23ff69b4)](https://hmlendea.go.ro/funding)

# Contributing to HoneyGain Collector for Android

This document covers the guidelines and processes for contributing to this project, including how to report issues, suggest enhancements, submit code changes, and follow project standards.

## 📑 Table of Contents

- [Contributing](#contributing)
  - [Reporting Issues](#reporting-issues)
  - [Suggesting Enhancements](#suggesting-enhancements)
  - [Code Contributions](#code-contributions)
    - [Prerequisites](#prerequisites)
    - [Development Setup](#development-setup)
    - [Making Changes](#making-changes)
    - [Pull Request Guidelines](#pull-request-guidelines)
  - [Code Style](#code-style)
  - [Testing](#testing)
  - [Documentation](#documentation)
- [Code of Conduct](#code-of-conduct)
- [Security](#security)
- [Donations](#donations)
- [License](#license)
- [Getting Assistance](#getting-assistance)

## 🤝 Contributing

### Reporting Issues

- Search existing issues first.
- Use the issue templates if available.
- Provide clear reproduction steps.
- Include environment details.

### Suggesting Enhancements

- Check the [ROADMAP](./ROADMAP.md) and the existing discussions.
- Explain the use case and expected conduct.
- Consider the implementation complexity.

### Code Contributions

#### Prerequisites

- The .NET 10.0 SDK.
- The `android` .NET workload, which is installed with `dotnet workload install android`.
- JDK 17.
- An Android SDK that provides platform 36.

#### Development Setup

```bash
# Clone the repository
git clone https://github.com/hmlendea/honeygain-collector-android.git
cd honeygain-collector-android

# Install dependencies
dotnet workload install android
dotnet restore HoneyGain.Collector.Android.slnx
```

#### Making Changes

1. Fork the repository.
2. Create a feature branch: `git checkout -b feature/your-feature-name`
3. Make your changes.
4. Build the solution: `dotnet build HoneyGain.Collector.Android.slnx`
5. Commit with clear and descriptive messages.
6. Push to your fork.
7. Open a Pull Request.

#### Pull Request Guidelines

- Target the `master` branch.
- Keep PRs focused and atomic.
- Revise documentation if applicable.
- Include tests for any new functionality.
- Ensure the CI checks pass.

### Code Style

Follow the project's coding standards:
- Every type lives in a file named after it, every public member carries XML documentation, and the Android-specific code stays in `HoneyGain.Collector.Android` while image-runtime behaviour is delegated to the `HoneyGain.ImageRuntime` package.

### Testing

The repository contains deterministic unit and integration test projects. Build the solution, run the tests, and verify Android behaviour on a device or emulator; image-runtime behaviour is also covered by the `HoneyGain.ImageRuntime` package's own suites.

```bash
# Build the solution
dotnet build HoneyGain.Collector.Android.slnx

# Install and run on a connected device or emulator
dotnet build HoneyGain.Collector.Android/HoneyGain.Collector.Android.csproj -f net10.0-android -t:Install
```

### Documentation

- Revise relevant docs for changes.
- Follow the documentation style guide.
- Preview changes locally if possible.
- NuGet dependencies are checked weekly by [Dependabot](https://github.com/hmlendea/honeygain-collector-android/blob/master/.github/dependabot.yml); review its pull requests and update the dependency documentation when package changes affect project behaviour or structure.
- When updating dependencies (e.g., NuGet packages) or modifying code that affects project structure, update relevant documentation files (README.md, SECURITY.md, ARCHITECTURE.md, docs/, or any other project-specific documentation files) to reflect the changes.

## 📜 Code of Conduct

This project follows the [Code of Conduct](./CODE_OF_CONDUCT.md).

## 🔒 Security

Report security vulnerabilities per the [Security Policy](./SECURITY.md).

## 💝 Donations

This project is developed and maintained during spare time. If you find it useful, consider [donating](https://hmlendea.go.ro/funding) and giving it a star ⭐️ on GitHub!

## 📄 License

By contributing, you agree that your contributions will be licensed under the GNU General Public License v3.0 or later.

## ❓ Getting Assistance

- Open an issue in the repository issue tracker.
- Check existing discussions and documentation first.