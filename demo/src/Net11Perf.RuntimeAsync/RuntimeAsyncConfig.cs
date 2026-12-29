using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Reports;

namespace Net11Perf.RuntimeAsync;

/// <summary>
/// Single-runtime config (.NET 11): the comparison is between two lowerings of the same code,
/// with the "Classic" benchmark of each pair marked as baseline.
/// </summary>
public sealed class RuntimeAsyncConfig : ManualConfig
{
    public RuntimeAsyncConfig()
    {
        bool full = Environment.GetEnvironmentVariable("NET11PERF_FULL") == "1";

        Job job = full
            ? Job.Default
            : Job.Default.WithLaunchCount(1).WithWarmupCount(4).WithIterationCount(12)
                .WithIterationTime(Perfolizer.Horology.TimeInterval.FromMilliseconds(250));

        AddJob(job.WithRuntime(CoreRuntime.Core11_0).WithGcServer(true).WithGcConcurrent(false).WithId(".NET 11.0"));
        AddDiagnoser(MemoryDiagnoser.Default);
        AddColumn(StatisticColumn.Mean, StatisticColumn.StdDev, StatisticColumn.Median, BaselineRatioColumn.RatioMean);
        AddExporter(MarkdownExporter.GitHub);
        AddExporter(CsvExporter.Default);
        AddExporter(JsonExporter.Full);
        WithSummaryStyle(SummaryStyle.Default.WithRatioStyle(RatioStyle.Value));
        WithOptions(ConfigOptions.JoinSummary | ConfigOptions.DisableLogFile);
        HideColumns(Column.Job, Column.Error, Column.RatioSD);
    }
}
