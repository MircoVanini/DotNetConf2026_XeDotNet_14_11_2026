using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Jit;

/// <summary>
/// Enum.Equals called from a generic <c>T : Enum</c> context used to box both operands and make a virtual call.
/// .NET 11's JIT recognizes it as an intrinsic and emits a plain integer comparison: no boxes, no dispatch.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("JIT", "Intrinsics")]
public class EnumEqualsBenchmarks
{
    private static readonly StringComparison[] s_values =
    [
        StringComparison.Ordinal, StringComparison.OrdinalIgnoreCase,
        StringComparison.CurrentCulture, StringComparison.CurrentCultureIgnoreCase,
        StringComparison.InvariantCulture, StringComparison.Ordinal,
    ];

    [Benchmark]
    public int CountOrdinal_Generic()
    {
        int count = 0;
        foreach (StringComparison v in s_values)
        {
            if (EqualsGeneric(v, StringComparison.Ordinal))
            {
                count++;
            }
        }

        return count;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool EqualsGeneric<T>(T a, T b) where T : Enum => a.Equals(b);
}
