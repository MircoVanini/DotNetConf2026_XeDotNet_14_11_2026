using System.Security.Cryptography;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Cryptography;

/// <summary>
/// dotnet/runtime#129921 (Windows) and #129911 (Apple): AES key wrap (RFC 5649) creates one native cipher and
/// reuses it for the whole operation, instead of creating/destroying a native cipher for every AES block.
/// On macOS this is one of the largest wins in the release.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Cryptography")]
public class AesKeyWrapBenchmarks
{
    private const int PlaintextLength = 4096;
    private static readonly byte[] s_key = new byte[32]; // fixed AES-256 key

    private readonly Aes _aes = Aes.Create();
    private byte[] _plaintext = [];
    private byte[] _ciphertext = [];
    private byte[] _encryptDestination = [];
    private byte[] _decryptDestination = [];

    [GlobalSetup]
    public void Setup()
    {
        _aes.Key = s_key;

        _plaintext = new byte[PlaintextLength];
        new Random(42).NextBytes(_plaintext);

        int wrappedLength = Aes.GetKeyWrapPaddedLength(PlaintextLength);
        _ciphertext = new byte[wrappedLength];
        _aes.EncryptKeyWrapPadded(_plaintext, _ciphertext);
        _encryptDestination = new byte[wrappedLength];
        _decryptDestination = new byte[PlaintextLength];
    }

    [Benchmark]
    public byte[] EncryptKeyWrapPadded()
    {
        _aes.EncryptKeyWrapPadded(_plaintext, _encryptDestination);
        return _encryptDestination;
    }

    [Benchmark]
    public int DecryptKeyWrapPadded()
    {
        _aes.TryDecryptKeyWrapPadded(_ciphertext, _decryptDestination, out int written);
        return written;
    }

    [GlobalCleanup]
    public void Cleanup() => _aes.Dispose();
}
