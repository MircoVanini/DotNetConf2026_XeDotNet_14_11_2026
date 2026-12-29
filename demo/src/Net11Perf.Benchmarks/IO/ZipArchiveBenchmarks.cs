using System.IO.Compression;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.IO;

/// <summary>
/// ZipArchive now rents the central-directory buffer from ArrayPool&lt;byte&gt; and uses spans instead of
/// several temporary arrays and hand-written loops.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("IO")]
public class ZipArchiveBenchmarks
{
    private byte[] _archive = [];

    [GlobalSetup]
    public void Setup()
    {
        using MemoryStream destination = new();
        using (ZipArchive archive = new(destination, ZipArchiveMode.Create, leaveOpen: true))
        {
            ZipArchiveEntry entry = archive.CreateEntry("entry.txt");
            using Stream stream = entry.Open();
            stream.WriteByte(42);
        }

        _archive = destination.ToArray();
    }

    [Benchmark]
    public int ReadCentralDirectory()
    {
        using MemoryStream source = new(_archive, writable: false);
        using ZipArchive archive = new(source, ZipArchiveMode.Read);
        return archive.Entries.Count;
    }
}
