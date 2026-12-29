using System.Collections.Immutable;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Collections;

/// <summary>
/// dotnet/runtime#122389: AsyncEnumerable.Append/Prepend/Concat accumulate elements in one flat representation
/// (like Enumerable already did) so enumerating a chain of N appends is O(N) instead of O(N²).
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Collections", "LINQ")]
public class AsyncEnumerableBenchmarks
{
    [Benchmark]
    public async Task<int> AppendChain()
    {
        IAsyncEnumerable<int> seq = AsyncEnumerable.Empty<int>();
        for (int i = 0; i < 1_000; i++)
        {
            seq = seq.Append(i);
        }

        return await seq.SumAsync();
    }
}

/// <summary>
/// dotnet/runtime#122952: UnionWith into an empty HashSet with a compatible comparer clones the source table
/// (copy-constructor fast path) instead of re-hashing and inserting each element.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Collections")]
public class HashSetBenchmarks
{
    private readonly HashSet<int> _source = new(Enumerable.Range(0, 4_096));

    [Benchmark]
    public HashSet<int> FreshDestinationUnionWith()
    {
        HashSet<int> destination = [];
        destination.UnionWith(_source);
        return destination;
    }
}

/// <summary>
/// dotnet/runtime#118932: ImmutableArray.SequenceEqual stays on span-based fast paths when the other
/// sequence is an array, List&lt;T&gt; or ICollection&lt;T&gt;.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Collections")]
public class ImmutableArrayBenchmarks
{
    private ImmutableArray<int> _immutable;
    private List<int> _list = [];

    [GlobalSetup]
    public void Setup()
    {
        int[] values = Enumerable.Range(0, 1_000).ToArray();
        _immutable = ImmutableArray.Create(values);
        _list = [.. values];
    }

    [Benchmark]
    public bool SequenceEqual() => _immutable.SequenceEqual(_list);
}

/// <summary>
/// dotnet/runtime#127995: Enumerable.Min/Max for byte/sbyte/short/ushort finish the reduction with vector shuffles
/// instead of spilling the final vector to the stack and scanning it element by element.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Collections", "LINQ")]
public class LinqMaxBenchmarks
{
    private byte[] _bytes = [];

    [Params(16, 64)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _bytes = Enumerable.Range(0, Length).Select(i => (byte)i).ToArray();

    [Benchmark]
    public byte MaxByte() => _bytes.Max();
}
