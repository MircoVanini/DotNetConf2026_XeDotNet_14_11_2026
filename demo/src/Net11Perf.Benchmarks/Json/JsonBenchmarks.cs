using System.Text.Json;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Json;

/// <summary>
/// dotnet/runtime#129803: the Utf8JsonWriter escaping loop passes only the range known to be writable,
/// letting the JIT prove once that the escape sequence fits and drop per-store bounds checks.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("JSON")]
public class JsonEscapingBenchmarks
{
    private static readonly string s_fullyEscaped = new('"', 2_048);

    [Benchmark]
    public byte[] SerializeFullyEscapedString() => JsonSerializer.SerializeToUtf8Bytes(s_fullyEscaped);
}
