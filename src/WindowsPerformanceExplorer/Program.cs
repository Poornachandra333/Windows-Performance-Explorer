using System.Text.Json;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Session;

namespace WindowsPerformanceExplorer;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] is "-h" or "--help")
        {
            PrintUsage();
            return args.Length == 0 ? 2 : 0;
        }

        var tracePath = Path.GetFullPath(args[0]);
        var jsonIndex = Array.IndexOf(args, "--json");
        var jsonPath = jsonIndex >= 0 && jsonIndex + 1 < args.Length
            ? Path.GetFullPath(args[jsonIndex + 1])
            : null;

        if (!File.Exists(tracePath))
        {
            Console.Error.WriteLine($"Trace file not found: {tracePath}");
            return 2;
        }

        if (!string.Equals(Path.GetExtension(tracePath), ".etl", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("Input must be an ETL file.");
            return 2;
        }

        try
        {
            var report = EtlAnalyzer.Analyze(tracePath);
            PrintReport(report);

            if (jsonPath is not null)
            {
                var directory = Path.GetDirectoryName(jsonPath);
                if (!string.IsNullOrWhiteSpace(directory))
                    Directory.CreateDirectory(directory);

                var json = JsonSerializer.Serialize(report, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"\nJSON report written to: {jsonPath}");
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unable to analyze trace: {ex.Message}");
            Console.Error.WriteLine("Confirm that the ETL file is valid and readable on this Windows machine.");
            return 1;
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Windows Performance Explorer");
        Console.WriteLine("Analyze an existing Windows ETL trace.");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  wpe <trace.etl> [--json <report.json>]");
    }

    private static void PrintReport(TraceReport report)
    {
        Console.WriteLine();
        Console.WriteLine("WINDOWS PERFORMANCE EXPLORER");
        Console.WriteLine(new string('=', 32));
        Console.WriteLine($"Trace: {report.TraceFile}");
        Console.WriteLine($"Events processed: {report.TotalEvents:N0}");
        Console.WriteLine($"Processes observed: {report.Processes.Count:N0}");
        Console.WriteLine();

        Console.WriteLine("Top providers");
        foreach (var item in report.Providers.OrderByDescending(x => x.Value).Take(10))
            Console.WriteLine($"  {item.Value,10:N0}  {item.Key}");

        Console.WriteLine();
        Console.WriteLine("Top processes");
        foreach (var item in report.Processes.OrderByDescending(x => x.Value).Take(10))
            Console.WriteLine($"  {item.Value,10:N0}  {item.Key}");

        Console.WriteLine();
        Console.WriteLine("Top event types");
        foreach (var item in report.EventTypes.OrderByDescending(x => x.Value).Take(10))
            Console.WriteLine($"  {item.Value,10:N0}  {item.Key}");
    }
}

internal static class EtlAnalyzer
{
    public static TraceReport Analyze(string tracePath)
    {
        var aggregator = new EventAggregator(tracePath);

        using var source = new ETWTraceEventSource(tracePath);
        source.Kernel.All += aggregator.OnEvent;
        source.Clr.All += aggregator.OnEvent;
        source.Dynamic.All += aggregator.OnEvent;
        source.Process();

        return aggregator.Build();
    }
}

internal sealed class EventAggregator
{
    private readonly string _tracePath;
    private readonly Dictionary<string, long> _providers = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> _processes = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> _eventTypes = new(StringComparer.OrdinalIgnoreCase);
    private long _totalEvents;

    public EventAggregator(string tracePath) => _tracePath = tracePath;

    public void OnEvent(TraceEvent data)
    {
        _totalEvents++;

        Increment(_providers, string.IsNullOrWhiteSpace(data.ProviderName)
            ? "Unknown provider"
            : data.ProviderName);

        Increment(_eventTypes, string.IsNullOrWhiteSpace(data.EventName)
            ? "Unknown event"
            : data.EventName);

        var process = string.IsNullOrWhiteSpace(data.ProcessName)
            ? $"PID {data.ProcessID}"
            : $"{data.ProcessName} (PID {data.ProcessID})";
        Increment(_processes, process);
    }

    public TraceReport Build() => new(
        Path.GetFileName(_tracePath),
        _totalEvents,
        Sort(_providers),
        Sort(_processes),
        Sort(_eventTypes));

    private static void Increment(Dictionary<string, long> map, string key)
    {
        map.TryGetValue(key, out var current);
        map[key] = current + 1;
    }

    private static Dictionary<string, long> Sort(Dictionary<string, long> source) =>
        source.OrderByDescending(pair => pair.Value)
            .ToDictionary(pair => pair.Key, pair => pair.Value);
}

internal sealed record TraceReport(
    string TraceFile,
    long TotalEvents,
    Dictionary<string, long> Providers,
    Dictionary<string, long> Processes,
    Dictionary<string, long> EventTypes);
