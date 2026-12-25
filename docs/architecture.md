# Architecture

## Scope

Windows Performance Explorer (WPE) is a read-only ETL trace consumer. It analyzes a trace that has already been recorded and produces aggregate event counts. Trace acquisition and trace analysis are intentionally separate.

## Data flow

1. The CLI validates the ETL input path and optional JSON destination.
2. `ETWTraceEventSource` opens the supplied ETL file.
3. A single `AllEvents` callback receives decoded events, avoiding duplicate subscriptions across parser collections.
4. `EventAggregator` maps trace metadata to provider, event-name, and process dimensions.
5. `TraceReportBuilder` updates case-insensitive counters and produces deterministic, count-sorted dictionaries.
6. The CLI prints the ten largest groups in each dimension and optionally serializes the report as JSON.

## Why ETW and TraceEvent?

Event Tracing for Windows (ETW) is a Windows tracing facility. Providers emit events, controllers configure tracing sessions, and consumers process the resulting trace. TraceEvent provides .NET APIs for consuming ETW data and is used by PerfView.

## Design considerations

- **Streaming aggregation:** the application counts events as they arrive rather than retaining every event object.
- **Single subscription:** one event callback avoids accidental double-counting from overlapping event collections.
- **Deterministic output:** aggregate keys are case-insensitive and sorted by count, then name.
- **Separation of concerns:** CLI validation, trace consumption, aggregation, and presentation are distinct responsibilities.
- **No unsupported claims:** event counts alone do not establish a performance bottleneck.

## Current limitations

The current report does not calculate CPU utilization, sampled stack costs, disk or network latency, memory working sets, power consumption, or trace-loss rates. Those require additional ETW providers, event interpretation, and validation against WPA/PerfView. See [testing.md](testing.md) for the current automated and manual validation approach.
