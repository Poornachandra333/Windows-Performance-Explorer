# Setup and Usage

## Prerequisites

- Windows 10 or later (or Windows Server 2016 or later).
- .NET 8 SDK.
- A valid ETL trace file collected using Windows Performance Recorder (WPR), PerfView, or another compatible ETW recorder.

## Restore and build

From the repository root:

```powershell
dotnet restore tests/WindowsPerformanceExplorer.Tests/WindowsPerformanceExplorer.Tests.csproj
dotnet build tests/WindowsPerformanceExplorer.Tests/WindowsPerformanceExplorer.Tests.csproj --configuration Release
```

## Run the analyzer

```powershell
dotnet run --project src/WindowsPerformanceExplorer --configuration Release -- "C:\Traces\capture.etl"
```

## Export JSON

```powershell
dotnet run --project src/WindowsPerformanceExplorer --configuration Release -- "C:\Traces\capture.etl" --json ".\artifacts\summary.json"
```

## Run tests

```powershell
dotnet test tests/WindowsPerformanceExplorer.Tests/WindowsPerformanceExplorer.Tests.csproj --configuration Release
```

## Collecting a trace

Use Windows Performance Recorder (WPR) or PerfView to record a trace, then analyze the resulting ETL file. Collection profiles and elevation requirements depend on the providers and scenario.

This tool does not collect traces. It only reads an ETL file supplied by the user. For deeper CPU, disk, I/O, and stack investigations, use Windows Performance Analyzer (WPA) or PerfView.
