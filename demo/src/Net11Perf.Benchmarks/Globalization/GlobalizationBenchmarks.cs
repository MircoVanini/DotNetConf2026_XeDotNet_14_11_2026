using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Globalization;

/// <summary>
/// dotnet/runtime#120685: ToUpperInvariant / ToLowerInvariant try a vectorized managed ASCII path first,
/// avoiding (or delaying) the call into ICU for pure-ASCII text.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Globalization")]
public class InvariantCasingBenchmarks
{
    private readonly string _short = "runtime";
    private readonly string _long = new('a', 139);

    [Benchmark]
    public string ShortAscii() => _short.ToUpperInvariant();

    [Benchmark]
    public string LongAscii() => _long.ToUpperInvariant();
}

/// <summary>
/// dotnet/runtime#119662: TimeZoneInfo caches per-year transition data and DateTime.Now caches the active
/// UTC offset together with the instant at which it must be recomputed.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Globalization")]
public class TimeZoneBenchmarks
{
    private readonly DateTime _utc = new(2026, 7, 15, 12, 0, 0, DateTimeKind.Utc);
    private readonly DateTime _local = new(2026, 7, 15, 5, 0, 0, DateTimeKind.Unspecified);
    private readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById(
        OperatingSystem.IsWindows() ? "Pacific Standard Time" : "America/Los_Angeles");

    [Benchmark]
    public DateTime ConvertTimeFromUtc() => TimeZoneInfo.ConvertTimeFromUtc(_utc, _zone);

    [Benchmark]
    public DateTime ConvertTimeToUtc() => TimeZoneInfo.ConvertTimeToUtc(_local, _zone);

    [Benchmark]
    public DateTime GetLocalNow() => DateTime.Now;
}
