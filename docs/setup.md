# Setup and Usage

## Prerequisites

- Windows 10 or later (or Windows Server 2016 or later).
- .NET 8 SDK.
- A valid ETL trace file.

## Build

From the repository root:

```powershell
dotnet restore
dotnet build src/WindowsPerformanceExplorer/WindowsPerformanceExplorer.csproj -c Release
```

## Analyze a trace

```powershell
dotnet run --project src/WindowsPerformanceExplorer -- "C:\Traces\capture.etl"
```

## Export JSON

```powershell
dotnet run --project src/WindowsPerformanceExplorer -- "C:\Traces\capture.etl" --json ".\artifacts\summary.json"
```

## Collecting a trace

Use Windows Performance Recorder (WPR) or PerfView to record a trace, then analyze the resulting ETL file. Collection profiles and elevation requirements depend on the providers and scenario being investigated.

This tool does not collect traces in its current version. It only reads an ETL file supplied by the user.
