# Interview Notes

Use this guide to understand and explain the implementation. Do not claim features or measurements that are not present in the code.

## 60-second project explanation

"Windows Performance Explorer is a C#/.NET command-line learning tool that reads an existing Windows ETL trace through Microsoft's TraceEvent library. It consumes decoded ETW events, aggregates event counts by provider, event name, and process, then prints a concise summary or exports JSON. I separated trace consumption from aggregation so the counting logic can be unit-tested independently. I also added Windows CI to restore, build, and test the solution."

## Core concepts

### Event Tracing for Windows (ETW)

ETW is a Windows tracing infrastructure. Providers emit events, controllers configure sessions, and consumers process recorded or live event streams. This project is currently a consumer of an already-recorded ETL file; it does not configure or start a trace session.

### TraceEvent

The `Microsoft.Diagnostics.Tracing.TraceEvent` package exposes .NET APIs for reading and decoding ETW traces. `ETWTraceEventSource` opens the ETL file, `AllEvents` forwards decoded events to the callback, and `Process()` drives event processing.

### Aggregation

For every event, the aggregator increments three counters:

- Provider name.
- Event name.
- Process name and process ID.

The builder uses dictionaries for average constant-time counter updates. If there are N events and U distinct aggregate keys, processing is approximately O(N) time with O(U) counter storage. Sorting the final aggregate dictionaries adds O(U log U) work per dimension.

## Design decisions

- **One event subscription:** one `AllEvents` callback avoids accidentally counting the same event through overlapping parser collections.
- **Separate report builder:** aggregation is independent of ETL parsing and can be tested using synthetic event metadata.
- **Deterministic output:** keys are grouped case-insensitively and sorted by descending count, then by name.
- **Read-only input:** trace acquisition is intentionally outside the current project; this avoids requiring the application to start privileged system trace sessions.

## Honest limitations

The current implementation reports event counts. It does not yet calculate CPU utilization, sampled CPU stack cost, disk/network latency, memory working set, battery/power consumption, or performance improvements. It does not replace Windows Performance Analyzer or PerfView. Those capabilities require additional event interpretation and validation with real traces.

## Questions to practice

1. What are ETW providers, controllers, and consumers?
2. What is an ETL file, and how is it different from a live trace session?
3. Why use a dictionary for aggregation?
4. What is the time and space complexity of processing N events?
5. Why subscribe to one event stream instead of multiple parser collections?
6. Why are unit tests written against the report builder rather than a real ETL file?
7. How would you extend the project to calculate CPU sample counts or time-window summaries?
8. How would you validate that an observed high event count represents a real performance issue?

## Suggested next engineering steps

1. Validate with multiple representative ETL files and compare interpretations with WPA.
2. Add time-window filtering and per-provider breakdowns.
3. Add CPU sampled-profile analysis with stack attribution.
4. Add trace metadata and lost-event diagnostics.
5. Add integration tests using a small, redistributable ETL fixture if licensing and repository size permit.
