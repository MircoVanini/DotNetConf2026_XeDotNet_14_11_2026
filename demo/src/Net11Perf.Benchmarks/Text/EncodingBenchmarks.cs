using System.Text;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Text;

/// <summary>
/// dotnet/runtime#123403: Convert.ToBase64String with InsertLineBreaks now uses the vectorized span-based
/// Base64 core for each 76-char line instead of a separate scalar path.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Text")]
public class Base64Benchmarks
{
    [Params(57, 570)]
    public int ByteLength { get; set; }

    private byte[] _bytes = [];

    [GlobalSetup]
    public void Setup()
    {
        _bytes = new byte[ByteLength];
        new Random(42).NextBytes(_bytes);
    }

    [Benchmark]
    public string ToBase64String_InsertLineBreaks() =>
        Convert.ToBase64String(_bytes, Base64FormattingOptions.InsertLineBreaks);
}

/// <summary>
/// UTF-8 counting/transcoding: the vector loop performs a cheap "any non-ASCII lane?" test first and only computes
/// the exact lane index when needed (notably improved on Arm64).
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Text")]
public class Utf8Benchmarks
{
    private readonly byte[] _ascii = Enumerable.Repeat((byte)'a', 16_384).ToArray();

    [Benchmark]
    public int Utf8GetCharCount() => Encoding.UTF8.GetCharCount(_ascii);
}
