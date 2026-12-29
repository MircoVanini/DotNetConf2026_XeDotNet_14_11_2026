using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.RegularExpressions;

/// <summary>
/// dotnet/runtime#124736: for alternations of literals the source generator now searches for the complete
/// strings with SearchValues&lt;string&gt; instead of a weak [ag]-at-offset-3 character-class filter.
/// The regex source generator ships with each target framework, so each runtime runs its own generated code.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Regex")]
public partial class RegexPrefixBenchmarks
{
    private const string Pattern = "agggtaaa|tttaccct";

    private readonly string _match = new string('a', 100_000) + "tttaccct";
    private readonly string _miss = new('a', 100_000);

    [Benchmark]
    public bool Match() => Generated.IsMatch(_match);

    [Benchmark]
    public bool Miss() => Generated.IsMatch(_miss);

    [GeneratedRegex(Pattern)]
    private static partial Regex Generated { get; }
}

/// <summary>
/// dotnet/runtime#124881: for "(http|https)" with IgnoreCase the extracted prefix is now "http" instead of "htt",
/// so the vectorized prefix search skips the 25,000 false "httx" candidates.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Regex")]
public partial class RegexIgnoreCaseBenchmarks
{
    private readonly string _input = string.Concat(Enumerable.Repeat("httx", 25_000)) + "https";

    [Benchmark]
    public bool IgnoreCaseAlternation() => Http.IsMatch(_input);

    [GeneratedRegex("(http|https)", RegexOptions.IgnoreCase)]
    private static partial Regex Http { get; }
}
