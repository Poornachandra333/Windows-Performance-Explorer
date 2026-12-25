# Testing and validation

## Automated tests

The xUnit test project covers the aggregation layer:

- Event totals and grouping by provider, event name, and process.
- Case-insensitive provider grouping and fallback labels for missing values.
- Deterministic ordering of aggregate results.

Run from the repository root:

```powershell
dotnet test tests/WindowsPerformanceExplorer.Tests/WindowsPerformanceExplorer.Tests.csproj --configuration Release
```

GitHub Actions restores, builds, and tests on Windows for pushes and pull requests to `main`.

## Manual ETL smoke test

1. Install the .NET 8 SDK and Windows Performance Toolkit.
2. Capture a short trace with Windows Performance Recorder (WPR), or use a trace you are authorized to inspect.
3. Run:

```powershell
dotnet run --project src/WindowsPerformanceExplorer --configuration Release -- "C:\Traces\sample.etl" --json ".\artifacts\sample-report.json"
```

4. Confirm that the command prints event/provider/process totals and creates valid JSON.
5. Open the same ETL in Windows Performance Analyzer (WPA). WPE's aggregate counts are a learning summary, not a replacement for WPA's CPU, disk, or stack analysis.

Real ETL integration testing requires Windows and representative trace files; it is not claimed by the unit tests.
