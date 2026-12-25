# Architecture

## Scope

Windows Performance Explorer (WPE) is an ETL trace consumer. It reads a trace that has already been recorded and produces aggregate counts. It deliberately separates trace acquisition from trace analysis.

## Data flow

1. The CLI validates the input path and optional JSON destination.
2. `ETWTraceEventSource` opens the ETL file.
3. Kernel, CLR, and dynamic event callbacks are connected to one event aggregator.
4. Each callback increments provider, event-name, and process counters.
5. The aggregator builds an immutable report model.
6. The CLI prints the largest groups and can serialize the report as JSON.

## Why ETW and TraceEvent?

ETW is a Windows tracing facility. Providers emit events, controllers configure tracing sessions, and consumers process the events. TraceEvent provides .NET APIs for consuming ETW events and is also used by PerfView.

## Design considerations

- **Streaming:** events are aggregated as they are processed; the application does not retain every event object.
- **Bounded output:** the console displays only the ten largest groups in each category.
- **Separation of concerns:** command-line validation, trace consumption, aggregation, and presentation are separate responsibilities.
- **Limitations:** counts alone do not identify a performance bottleneck. CPU sampling, stack analysis, disk and I/O analysis, time-window filtering, and trace-loss diagnostics are future enhancements.
