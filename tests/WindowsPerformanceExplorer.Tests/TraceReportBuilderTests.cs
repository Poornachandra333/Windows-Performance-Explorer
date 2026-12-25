using WindowsPerformanceExplorer;
using Xunit;

namespace WindowsPerformanceExplorer.Tests;

public sealed class TraceReportBuilderTests
{
    [Fact]
    public void Build_CountsEventsByProviderEventAndProcess()
    {
        var builder = new TraceReportBuilder();
        builder.Add("Kernel", "ProcessStart", "app.exe (PID 42)");
        builder.Add("Kernel", "ProcessStart", "app.exe (PID 42)");
        builder.Add("CLR", "GCStart", "worker.exe (PID 7)");

        var report = builder.Build("capture.etl");

        Assert.Equal("capture.etl", report.TraceFile);
        Assert.Equal(3, report.TotalEvents);
        Assert.Equal(2, report.Providers["Kernel"]);
        Assert.Equal(1, report.Providers["CLR"]);
        Assert.Equal(2, report.EventTypes["ProcessStart"]);
        Assert.Equal(2, report.Processes["app.exe (PID 42)"]);
    }

    [Fact]
    public void Build_IsCaseInsensitiveAndNormalizesBlankValues()
    {
        var builder = new TraceReportBuilder();
        builder.Add("Kernel", "Start", "app");
        builder.Add("kernel", "Start", "app");
        builder.Add(" ", "", "");

        var report = builder.Build("trace.etl");

        Assert.Equal(3, report.TotalEvents);
        Assert.Equal(3, report.Providers["Kernel"]);
        Assert.Equal(1, report.Providers["Unknown provider"]);
        Assert.Equal(1, report.EventTypes["Unknown event"]);
        Assert.Equal(1, report.Processes["Unknown process"]);
    }

    [Fact]
    public void Build_ReturnsDeterministicDescendingCounts()
    {
        var builder = new TraceReportBuilder();
        builder.Add("B", "Event", "proc");
        builder.Add("A", "Event", "proc");
        builder.Add("A", "Event", "proc");

        var report = builder.Build("trace.etl");

        Assert.Equal(new[] { "A", "B" }, report.Providers.Keys);
        Assert.Equal(new long[] { 2, 1 }, report.Providers.Values);
    }

    [Fact]
    public void TryParseArguments_AcceptsTraceAndJsonOutput()
    {
        var ok = Program.TryParseArguments(
            new[] { "capture.etl", "--json", "report.json" },
            out var trace, out var json, out var error);

        Assert.True(ok);
        Assert.Equal("capture.etl", trace);
        Assert.Equal("report.json", json);
        Assert.Empty(error);
    }

    [Fact]
    public void TryParseArguments_RejectsUnknownAndIncompleteOptions()
    {
        Assert.False(Program.TryParseArguments(
            new[] { "capture.etl", "--verbose" }, out _, out _, out _));
        Assert.False(Program.TryParseArguments(
            new[] { "capture.etl", "--json" }, out _, out _, out _));
    }
}
