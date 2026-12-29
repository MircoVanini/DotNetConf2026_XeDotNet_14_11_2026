using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Gc;

/// <summary>
/// dotnet/runtime#78746: dependent handles (the mechanism behind ConditionalWeakTable) now age together with
/// their referents. Once promoted to gen2 they are no longer rescanned by every gen0 collection, so the cost
/// of an ephemeral GC stops scaling with the number of long-lived table entries.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("GC")]
public class ConditionalWeakTableBenchmarks
{
    private ConditionalWeakTable<object, object> _table = new();
    private object[] _keys = [];

    [Params(100_000, 1_000_000)]
    public int Handles { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _table = new ConditionalWeakTable<object, object>();
        _keys = new object[Handles];

        for (int i = 0; i < _keys.Length; i++)
        {
            object key = new();
            _keys[i] = key;
            _table.Add(key, new object());
        }

        // Promote keys, values and handles to gen2.
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
    }

    [Benchmark]
    public void CollectGen0() => GC.Collect(0, GCCollectionMode.Forced, blocking: true, compacting: false);
}
