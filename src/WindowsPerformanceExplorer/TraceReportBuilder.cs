namespace WindowsPerformanceExplorer;

internal sealed class TraceReportBuilder
{
    private readonly Dictionary<string, long> _providers = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> _processes = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> _eventTypes = new(StringComparer.OrdinalIgnoreCase);
    private long _totalEvents;

    public void Add(string provider, string eventType, string process)
    {
        Increment(_providers, Normalize(provider, "Unknown provider"));
        Increment(_eventTypes, Normalize(eventType, "Unknown event"));
        Increment(_processes, Normalize(process, "Unknown process"));
        _totalEvents++;
    }

    public TraceReport Build(string traceFile) => new(
        traceFile, _totalEvents, Sort(_providers), Sort(_processes), Sort(_eventTypes));

    private static string Normalize(string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

    private static void Increment(Dictionary<string, long> counters, string key)
    {
        counters.TryGetValue(key, out var count);
        counters[key] = count + 1;
    }

    private static Dictionary<string, long> Sort(Dictionary<string, long> source) =>
        source.OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .ToDictionary(pair => pair.Key, pair => pair.Value);
}

internal sealed record TraceReport(
    string TraceFile,
    long TotalEvents,
    Dictionary<string, long> Providers,
    Dictionary<string, long> Processes,
    Dictionary<string, long> EventTypes);
