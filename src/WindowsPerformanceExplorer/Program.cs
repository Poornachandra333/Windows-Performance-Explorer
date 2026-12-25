using System.Text.Json;
using Microsoft.Diagnostics.Tracing;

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

        if (!TryParseArguments(args, out var tracePath, out var jsonPath, out var error))
        {
            Console.Error.WriteLine(error);
            PrintUsage();
            return 2;
        }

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
                var fullJsonPath = Path.GetFullPath(jsonPath);
                var directory = Path.GetDirectoryName(fullJsonPath);
                if (!string.IsNullOrWhiteSpace(directory))
                    Directory.CreateDirectory(directory);

                var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(fullJsonPath, json);
                Console.WriteLine($"\nJSON report written to: {fullJsonPath}");
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unable to analyze trace: {ex.Message}");
            Console.Error.WriteLine("Check that the ETL file is valid, readable, and compatible with the installed TraceEvent version.");
            return 1;
        }
    }

    internal static bool TryParseArguments(string[] args, out string tracePath, out string? jsonPath, out string error)
    {
        tracePath = string.Empty;
        jsonPath = null;
        error = string.Empty;

        if (args.Length == 0)
        {
            error = "A trace file path is required.";
            return false;
        }

        if (args[0].StartsWith("-", StringComparison.Ordinal))
        {
            error = $"Unexpected option: {args[0]}";
            return false;
        }

        tracePath = args[0];
        for (var i = 1; i < args.Length; i++)
        {
            if (args[i] != "--json")
            {
                error = $"Unknown option: {args[i]}";
                return false;
            }

            if (jsonPath is not null || i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                error = "--json must be followed by one output file path and may only be specified once.";
                return false;
            }

            jsonPath = args[++i];
        }

        return true;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Windows Performance Explorer");
        Console.WriteLine("Analyze an existing Windows Event Trace Log (ETL) file.");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  wpe <trace.etl> [--json <report.json>]");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  wpe C:\\Traces\\startup.etl");
        Console.WriteLine("  wpe C:\\Traces\\startup.etl --json .\\reports\\startup.json");
    }

    private static void PrintReport(TraceReport report)
    {
        Console.WriteLine();
        Console.WriteLine("WINDOWS PERFORMANCE EXPLORER");
        Console.WriteLine(new string('=', 32));
        Console.WriteLine($"Trace: {report.TraceFile}");
        Console.WriteLine($"Events processed: {report.TotalEvents:N0}");
        Console.WriteLine($"Unique providers: {report.Providers.Count:N0}");
        Console.WriteLine($"Processes observed: {report.Processes.Count:N0}");
        Console.WriteLine();

        PrintTop("Top providers", report.Providers);
        PrintTop("Top processes", report.Processes);
        PrintTop("Top event types", report.EventTypes);
    }

    private static void PrintTop(string heading, IReadOnlyDictionary<string, long> values)
    {
        Console.WriteLine(heading);
        foreach (var item in values.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).Take(10))
            Console.WriteLine($"  {item.Value,10:N0}  {item.Key}");
        Console.WriteLine();
    }
}

internal static class EtlAnalyzer
{
    public static TraceReport Analyze(string tracePath)
    {
        var aggregator = new EventAggregator(tracePath);
        using var source = new ETWTraceEventSource(tracePath);
        source.AllEvents += aggregator.OnEvent;
        source.Process();
        return aggregator.Build();
    }
}

internal sealed class EventAggregator
{
    private readonly string _tracePath;
    private readonly TraceReportBuilder _builder = new();

    public EventAggregator(string tracePath) => _tracePath = tracePath;

    public void OnEvent(TraceEvent data)
    {
        var provider = string.IsNullOrWhiteSpace(data.ProviderName) ? "Unknown provider" : data.ProviderName;
        var eventName = string.IsNullOrWhiteSpace(data.EventName) ? "Unknown event" : data.EventName;
        var processName = string.IsNullOrWhiteSpace(data.ProcessName) ? "Unknown process" : data.ProcessName;
        _builder.Add(provider, eventName, $"{processName} (PID {data.ProcessID})");
    }

    public TraceReport Build() => _builder.Build(Path.GetFileName(_tracePath));
}
