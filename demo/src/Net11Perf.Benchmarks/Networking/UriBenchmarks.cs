using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Networking;

/// <summary>
/// dotnet/runtime#124433 and #119435: Uri uses IndexOfAny/SearchValues to find component delimiters and to
/// classify reserved/unsafe characters, scanning a vector at a time instead of char by char.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Networking")]
public class UriBenchmarks
{
    private readonly string _longHost = $"https://{new string('a', 64)}.example.com/path";

    private readonly string _escapedAscii =
        "https://example.com/" + string.Concat(Enumerable.Range('a', 26).Select(i => $"%{i:X2}"));

    [Benchmark]
    public Uri LongHost() => new(_longHost);

    [Benchmark]
    public Uri EscapedAscii() => new(_escapedAscii);
}
