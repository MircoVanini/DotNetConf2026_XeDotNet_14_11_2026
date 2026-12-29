using System.Globalization;
using System.Numerics;
using System.Numerics.Tensors;
using System.Text;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Numerics;

/// <summary>
/// dotnet/runtime#125799 rewrote large parts of BigInteger: limbs grew from uint to nuint (64-bit on x64/Arm64),
/// and ToString/Parse use divide-and-conquer algorithms instead of quadratic ones.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Numerics", "BigInteger")]
public class BigIntegerBenchmarks
{
    [Params(64, 512)]
    public int Limbs { get; set; }

    private BigInteger _a;
    private BigInteger _b;
    private BigInteger _shiftSubject;
    private BigInteger _hugeValueForToString;
    private string _decimalDigits100000 = "";
    private BigInteger _dividend;
    private BigInteger _divisor;

    [GlobalSetup]
    public void Setup()
    {
        _a = MakeDeterministicBigInteger(Limbs, seed: 1);
        _b = MakeDeterministicBigInteger(Limbs, seed: 2);
        _shiftSubject = MakeDeterministicBigInteger(Limbs, seed: 3);
        _dividend = MakeDeterministicBigInteger(16 + 96, seed: 5);
        _divisor = MakeDeterministicBigInteger(16, seed: 4);

        _decimalDigits100000 = MakeDeterministicDecimalDigits(100_000);
        _hugeValueForToString = BigInteger.Parse(_decimalDigits100000, CultureInfo.InvariantCulture);
    }

    [Benchmark]
    public BigInteger Multiply() => _a * _b;

    [Benchmark]
    public BigInteger Divide() => _dividend / _divisor;

    [Benchmark]
    public BigInteger ShiftLeft() => _shiftSubject << 12345;

    /// <summary>Parses a 100,000-digit decimal number (independent of <see cref="Limbs"/>).</summary>
    [Benchmark]
    public BigInteger ParseLargeDecimal() => BigInteger.Parse(_decimalDigits100000, CultureInfo.InvariantCulture);

    /// <summary>Formats a 100,000-digit decimal number (independent of <see cref="Limbs"/>).</summary>
    [Benchmark]
    public string ToStringLargeDecimal() => _hugeValueForToString.ToString(CultureInfo.InvariantCulture);

    private static BigInteger MakeDeterministicBigInteger(int limbCount, int seed)
    {
        Random rng = new(seed);
        byte[] bytes = new byte[(limbCount * 4) + 1];
        rng.NextBytes(bytes);
        bytes[^1] = 0; // keep the value positive
        return new BigInteger(bytes);
    }

    private static string MakeDeterministicDecimalDigits(int digitCount)
    {
        StringBuilder sb = new(digitCount);
        sb.Append('9'); // avoid a leading zero
        Random rng = new(42);
        for (int i = 1; i < digitCount; i++)
        {
            sb.Append((char)('0' + rng.Next(0, 10)));
        }

        return sb.ToString();
    }
}

/// <summary>
/// dotnet/runtime#126052: TensorPrimitives.Asin is now vectorized (polynomial approximation evaluated for a whole
/// vector of inputs) instead of calling MathF.Asin / Math.Asin element by element.
/// Each runtime uses its matching System.Numerics.Tensors package (see Directory.Packages.props).
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Numerics", "Tensors")]
public class TensorPrimitivesBenchmarks
{
    private const int Length = 4096;

    private readonly float[] _floatsIn = new float[Length];
    private readonly float[] _floatsOut = new float[Length];
    private readonly double[] _doublesIn = new double[Length];
    private readonly double[] _doublesOut = new double[Length];

    [GlobalSetup]
    public void Setup()
    {
        Random rng = new(42);
        for (int i = 0; i < Length; i++)
        {
            float v = (float)((rng.NextDouble() * 2.0) - 1.0); // Asin domain is [-1, 1]
            _floatsIn[i] = v;
            _doublesIn[i] = v;
        }
    }

    [Benchmark]
    public float AsinFloat()
    {
        TensorPrimitives.Asin(_floatsIn, _floatsOut);
        return _floatsOut[0];
    }

    [Benchmark]
    public double AsinDouble()
    {
        TensorPrimitives.Asin(_doublesIn, _doublesOut);
        return _doublesOut[0];
    }
}
