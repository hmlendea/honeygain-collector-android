# Logging

## Framework and destination

`AndroidCollectorRuntime` configures `NuciLogger` with info-level minimum logging, file output, tolerated write failures, and `logs/collector.log` as the destination. Up to seven retained log files are configured by the runtime. `HoneyGain.Orchestrator.Client` records account retrieval without writing credentials.

## Operations and fields

Operations include account retrieval, image resolution, image download, image execution, image retention, and general image-runtime activity (`ImageRuntimeOperation`). Structured fields (`ImageRuntimeLogInfoKey`) include device name, e-mail address, repository, tag, platform, digest, reference, layer number/count, byte count, exit code, retry interval, and removed image count.

## User-facing view

The main activity reads recent non-empty lines, displays a summary, and opens the complete raw record when a row is tapped. Clearing the log removes the current and rotated files. Progress is also published in memory through `CollectorProgressState` for the current process.

## Sensitive data

The orchestrator API key and account password must not be logged. The e-mail address is marked sensitive in `ImageRuntimeLogInfoKey`, and the device name is recorded as a structured field; changes to logging must preserve the privacy policy and avoid adding passwords or tokens.

## Failure semantics

A log write is configured to be tolerated. Logging failure must not terminate downloading, extraction, or process supervision.
