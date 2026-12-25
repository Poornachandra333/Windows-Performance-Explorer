# Learning Guide

This guide maps the code to the Windows performance concepts it demonstrates.

## 1. Understand ETW

Read Microsoft's [About Event Tracing](https://learn.microsoft.com/windows/win32/etw/about-event-tracing). Be able to explain:

- Providers emit events.
- Controllers start and configure tracing sessions.
- Consumers read and process events.
- ETL files store recorded trace data.

## 2. Understand the TraceEvent layer

Read the [TraceEvent library guide](https://github.com/microsoft/perfview/blob/main/documentation/TraceEvent/TraceEventLibrary.md). The project uses `ETWTraceEventSource` as a consumer for an existing ETL file.

## 3. Follow one event through the code

Start at `EtlAnalyzer.Analyze`:

- The trace source is opened.
- Kernel, CLR, and dynamic events are routed to `EventAggregator.OnEvent`.
- The aggregator increments dictionaries instead of retaining every event.
- `Build` creates the report consumed by the CLI.

## 4. Be ready to discuss trade-offs

- Why aggregate counts instead of storing all events?
- What information is lost when events are reduced to counts?
- Why is event count not the same as CPU utilization?
- Why do stack traces and symbol resolution matter?
- How could the design handle very large traces or cancellation?
- How would you compare two traces before and after a code change?

## 5. Suggested next milestones

1. Add unit tests for the aggregation logic.
2. Add top-N and process-name filtering.
3. Add timestamp range filtering.
4. Add event-loss and trace metadata reporting.
5. Add CPU sampling and stack aggregation with a representative trace.
6. Add benchmark traces and document reproducible before/after analysis.

Do not claim a feature is implemented until its code and tests are present.
