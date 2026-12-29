using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Reports;

namespace Net11Perf.Benchmarks.Infrastructure;

/// <summary>
/// Runs every benchmark twice, once on .NET 10 (baseline) and once on .NET 11,
/// so the <c>Ratio</c> column directly answers "how much faster is .NET 11 for this exact code?".
/// </summary>
/// <remarks>
/// The job is intentionally shorter than BenchmarkDotNet's default to keep a full run in the
/// 20-30 minute range. Set <c>NET11PERF_FULL=1</c> to use BenchmarkDotNet's default (more rigorous) settings.
/// </remarks>
public sealed class RuntimeComparisonConfig : ManualConfig
{
    public RuntimeComparisonConfig()
    {
        bool full = Environment.GetEnvironmentVariable("NET11PERF_FULL") == "1";

        Job baseJob = full
            ? Job.Default
            : Job.Default
                .WithLaunchCount(1)
                .WithWarmupCount(4)
                .WithIterationCount(12)
                .WithIterationTime(Perfolizer.Horology.TimeInterval.FromMilliseconds(250));

        baseJob = baseJob.WithGcServer(true).WithGcConcurrent(false);

        AddJob(baseJob.WithRuntime(CoreRuntime.Core10_0).WithId(".NET 10.0").AsBaseline());
        AddJob(baseJob.WithRuntime(CoreRuntime.Core11_0).WithId(".NET 11.0"));

        AddDiagnoser(MemoryDiagnoser.Default);

        AddColumn(StatisticColumn.Mean, StatisticColumn.StdDev, StatisticColumn.Median);
        AddColumn(BaselineRatioColumn.RatioMean);
        AddColumn(RankColumn.Arabic);

        AddExporter(MarkdownExporter.GitHub);
        AddExporter(CsvExporter.Default);
        AddExporter(JsonExporter.Full);

        WithOrderer(new DefaultOrderer(SummaryOrderPolicy.Declared, MethodOrderPolicy.Declared));
        WithSummaryStyle(SummaryStyle.Default.WithRatioStyle(RatioStyle.Value));
        AddLogicalGroupRules(BenchmarkLogicalGroupRule.ByMethod, BenchmarkLogicalGroupRule.ByParams);
        WithOptions(ConfigOptions.JoinSummary | ConfigOptions.DisableLogFile);
        HideColumns(Column.Job, Column.Error, Column.RatioSD);
    }
}
