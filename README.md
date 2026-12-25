# Windows Performance Explorer

A C#/.NET 8 command-line learning project for inspecting Windows Event Trace Log (ETL) files. It consumes ETW events through Microsoft's TraceEvent library and summarizes activity by provider, event type, and process.

The goal is to demonstrate practical foundations in Windows diagnostics: trace consumption, event-stream processing, aggregation, validation, automated tests, and structured reporting.

## Features

- Reads an existing `.etl` trace file.
- Consumes trace events through `ETWTraceEventSource`.
- Aggregates total events by provider, event name, and process.
- Prints the ten most active entries in each category.
- Exports a machine-readable JSON report.
- Validates input paths and command-line options.
- Includes unit tests for aggregation behavior.
- Includes a Windows GitHub Actions workflow for restore, build, and test.

> Scope: this version analyzes an ETL file that has already been collected. It does not start privileged trace sessions and does not calculate CPU utilization, memory usage, latency, stack costs, or power consumption. Event counts are diagnostic summaries, not proof of a performance bottleneck.

## Requirements

- Windows 10 / Windows Server 2016 or later.
- .NET 8 SDK.
- An ETL file collected using Windows Performance Recorder (WPR), PerfView, or another compatible ETW recorder.

## Build

From the repository root:

```powershell
dotnet restore tests/WindowsPerformanceExplorer.Tests/WindowsPerformanceExplorer.Tests.csproj
dotnet build tests/WindowsPerformanceExplorer.Tests/WindowsPerformanceExplorer.Tests.csproj --configuration Release
```

## Run

```powershell
dotnet run --project src/WindowsPerformanceExplorer --configuration Release -- "C:\Traces\sample.etl"
```

Export a JSON summary:

```powershell
dotnet run --project src/WindowsPerformanceExplorer --configuration Release -- "C:\Traces\sample.etl" --json ".\artifacts\summary.json"
```

Show command help:

```powershell
dotnet run --project src/WindowsPerformanceExplorer -- --help
```

## Tests

```powershell
dotnet test tests/WindowsPerformanceExplorer.Tests/WindowsPerformanceExplorer.Tests.csproj --configuration Release
```

The tests cover aggregation totals, grouping, blank-value handling, and deterministic ordering. GitHub Actions runs the build and tests on Windows for pushes and pull requests to `main`.

## Architecture

```text
ETL file
   |
   v
ETWTraceEventSource
   |
   v
EventAggregator
   |
   v
TraceReportBuilder
   |-- provider counts
   |-- event-name counts
   |-- process counts
   |
   +----> Console summary
   +----> JSON report
```

See [architecture](docs/architecture.md), [setup](docs/setup.md), [testing](docs/testing.md), and the [learning guide](docs/learning-guide.md).

## Upstream references and attribution

This is an independent, smaller learning project; it does not copy the PerfView application source code.

- [Microsoft PerfView](https://github.com/microsoft/perfview) — open-source Windows performance analysis tool and useful ETW learning reference.
- [Microsoft.Diagnostics.Tracing.TraceEvent](https://www.nuget.org/packages/Microsoft.Diagnostics.Tracing.TraceEvent) — .NET library used to consume ETW events.
- [Microsoft Learn: About Event Tracing](https://learn.microsoft.com/windows/win32/etw/about-event-tracing) — overview of ETW providers, controllers, and consumers.
- [Windows Performance Recorder](https://learn.microsoft.com/windows-hardware/test/wpt/windows-performance-recorder) and [Windows Performance Analyzer](https://learn.microsoft.com/windows-hardware/test/wpt/windows-performance-analyzer) — tools for collecting and deeply analyzing traces.

The TraceEvent package and upstream project have their own licensing and notices. This repository's original code is licensed under the MIT License; see [LICENSE](LICENSE).

## Current status and limitations

The repository contains the ETL consumer, event aggregation, console/JSON reporting, unit tests, and CI workflow. A successful GitHub Actions run and a manual smoke test against a representative ETL trace are still required before calling the project fully validated. The project intentionally avoids fabricated performance-improvement percentages: meaningful optimization claims require a reproducible baseline and measured before/after results.
