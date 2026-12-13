# Runtime and process execution

`RuntimePlanBuilder` verifies `app/honeygain`, applies credentials, creates proot arguments, and writes `resolv.conf`. `ProotRuntimeExecutor` starts the packaged proot libraries, injects loader and temporary-directory configuration, forwards output to `IImageRuntimeLog`, and returns an `IRuntimeExecution`.

The package also provides `SystemProcessLauncher` and `SystemProcess`, which convert a `ProcessLaunchRequest` into a redirected .NET process and normalise output, termination, exit-code, and disposal behaviour. The Android host composes `ProotRuntimeExecutor` with `SystemProcessLauncher`; it no longer defines its own process launcher.
