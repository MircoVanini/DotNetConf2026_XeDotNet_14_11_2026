using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Jit;

/// <summary>
/// dotnet/runtime#122167: Nullable&lt;T&gt; boxing is now expanded inside the JIT instead of being hidden
/// behind a runtime helper, so escape analysis can see the temporary box and remove it when it never escapes.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("JIT", "Deabstraction")]
public class NullableBoxingBenchmarks
{
    private int? _nullableNull = null;
    private int? _nullableValue = 42;

    /// <summary>Null input: nothing to box on either runtime.</summary>
    [Benchmark]
    public object? BoxNullableNull() => (object?)_nullableNull;

    /// <summary>The box is returned (it escapes), so the 24 B allocation must remain, but the path is cheaper.</summary>
    [Benchmark]
    public object? BoxNullableValue() => (object?)_nullableValue;

    /// <summary>The box only lives inside <see cref="Format{T}"/>: .NET 11 removes the heap allocation.</summary>
    [Benchmark]
    public string? FormatNullableInt() => Format(_nullableValue);

    private static string? Format<T>(T value)
    {
        if (value is IFormattable formattable)
        {
            return formattable.ToString(null, null);
        }

        return null;
    }
}

/// <summary>
/// Conditional Escape Analysis (CEA) now also covers enumerators obtained from instance readonly fields:
/// after guarded devirtualization, the array enumerator is proven not to escape and is stack allocated.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("JIT", "Deabstraction")]
public class EnumeratorEscapeBenchmarks
{
    private static readonly IEnumerable<int> s_readOnlyStatic = [1, 2, 3, 4, 5];
    private readonly IEnumerable<int> _readOnlyInstance = [1, 2, 3, 4, 5];

    [Benchmark]
    public int ReadOnlyStatic()
    {
        int sum = 0;
        foreach (int item in s_readOnlyStatic)
        {
            sum += item;
        }

        return sum;
    }

    [Benchmark]
    public int ReadOnlyInstance()
    {
        int sum = 0;
        foreach (int item in _readOnlyInstance)
        {
            sum += item;
        }

        return sum;
    }
}

/// <summary>
/// dotnet/runtime#121918: taking the address of a local for a <c>constrained.</c> call no longer marks it as
/// "exposed", so the short-lived <see cref="Value"/> passed to EqualityComparer.Default.Equals can be stack allocated.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("JIT", "Deabstraction")]
public class ConstrainedCallEscapeBenchmarks
{
    private static readonly Value s_other = new(42);

    [Benchmark]
    public bool EqualityComparerEquals() => EqualityComparer<Value>.Default.Equals(new Value(42), s_other);

    public sealed class Value(int value)
    {
        private readonly int _value = value;

        public override bool Equals(object? obj) => obj is Value other && _value == other._value;

        public override int GetHashCode() => _value;
    }
}

/// <summary>
/// Generic virtual methods (GVM) on interfaces are devirtualized when the exact receiver type is known,
/// even for shared (reference-type) instantiations. Inlining then folds Unsafe.SizeOf&lt;T&gt;() to a constant
/// and the Processor allocation disappears.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("JIT", "Deabstraction")]
public class GenericVirtualDevirtualizationBenchmarks
{
    [Benchmark]
    public int NonShared() => ((IProcessor)new Processor()).SizeOf(42);

    [Benchmark]
    public int Shared() => ((IProcessor)new Processor()).SizeOf("hello");

    private interface IProcessor
    {
        int SizeOf<T>(T value);
    }

    private sealed class Processor : IProcessor
    {
        public int SizeOf<T>(T value) => Unsafe.SizeOf<T>();
    }
}
