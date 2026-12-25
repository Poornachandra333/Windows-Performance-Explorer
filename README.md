# Windows Performance Explorer

A focused C# command-line tool for exploring Windows Event Trace Log (ETL) files and summarizing kernel, CLR, and provider-level activity.

The project is intended as a learning-oriented performance diagnostics tool: it demonstrates how an application can consume ETW trace data, aggregate events, and produce a compact JSON report for further investigation.

## Current capabilities

- Read an existing `.etl` trace file.
- Consume Kernel, CLR, and dynamic provider events through Microsoft's TraceEvent library.
- Aggregate event counts by provider, event name, and process.
- Display a concise console summary.
- Export the aggregate report as JSON.
- Validate input paths and report actionable errors.

> This first version analyzes existing ETL files. It does not start privileged system-wide trace sessions or claim to replace Windows Performance Analyzer or PerfView.

## Requirements

- Windows 10 / Windows Server 2016 or later.
- .NET 8 SDK.
- An ETL trace file collected with Windows Performance Recorder (WPR), PerfView, or another compatible ETW recorder.
- Some traces may require elevated permissions to collect; this tool only reads the supplied trace.

## Build

```powershell
dotnet restore
dotnet build --configuration Release
```

## Run

```powershell
dotnet run --project src/WindowsPerformanceExplorer -- .\traces\sample.etl
```

Write a JSON report:

```powershell
dotnet run --project src/WindowsPerformanceExplorer -- .\traces\sample.etl --json .\report.json
```

You can collect a trace using Windows Performance Recorder (WPR), then pass the resulting ETL file to this application. For detailed system analysis, open the same trace in Windows Performance Analyzer (WPA) or PerfView.

## Architecture

```text
ETL file
  |
  v
TraceEvent ETWTraceEventSource
  |-- Kernel events
  |-- CLR events
  |-- Dynamic provider events
  v
EventAggregator
  |-- Provider counts
  |-- Event counts
  |-- Process counts
  v
Console summary / JSON report
```

## Learning objectives

This repository is designed to help understand:

1. Event Tracing for Windows (ETW) and its provider / consumer model.
2. How trace consumers process high-volume event streams.
3. Event aggregation and efficient in-memory counting.
4. How to turn diagnostic data into structured reports.
5. The difference between collecting traces and analyzing existing traces.

See [docs/architecture.md](docs/architecture.md), [docs/setup.md](docs/setup.md), and [docs/learning-guide.md](docs/learning-guide.md).

## Upstream references and attribution

This project is an independent, smaller learning tool. It does not copy the PerfView application source code.

- [Microsoft PerfView](https://github.com/microsoft/perfview) — open-source performance analysis tool; its documentation explains the ETW and TraceEvent ecosystem.
- [Microsoft.Diagnostics.Tracing.TraceEvent](https://www.nuget.org/packages/Microsoft.Diagnostics.Tracing.TraceEvent) — the NuGet library used here to consume ETW events.
- [Microsoft Learn: About Event Tracing](https://learn.microsoft.com/windows/win32/etw/about-event-tracing) — overview of ETW providers, controllers, and consumers.

The TraceEvent library is distributed by Microsoft under the MIT license. See the package and upstream repository for its license and notices. The source code in this repository is separately licensed under the MIT License in [LICENSE](LICENSE).

## Project status

Early development. The repository currently contains the ETL analysis foundation. Validate it against representative ETL traces on a Windows machine before relying on the report for an engineering investigation.
