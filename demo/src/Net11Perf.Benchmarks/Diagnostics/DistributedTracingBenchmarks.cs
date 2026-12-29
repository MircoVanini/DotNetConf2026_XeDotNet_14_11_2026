using System.Diagnostics;
using BenchmarkDotNet.Attributes;
using Net11Perf.Benchmarks.Infrastructure;

namespace Net11Perf.Benchmarks.Diagnostics;

/// <summary>
/// The W3C propagator (used on every incoming/outgoing HTTP request with OpenTelemetry) validates and copies
/// traceparent/baggage values in bulk rather than character by character.
/// </summary>
[Config(typeof(RuntimeComparisonConfig)), BenchmarkCategory("Diagnostics")]
public class W3CPropagatorBenchmarks
{
    private static readonly DistributedContextPropagator s_propagator =
        DistributedContextPropagator.CreateW3CPropagator();

    private readonly Activity _activity = new("Test");

    [GlobalSetup]
    public void Setup()
    {
        _activity.AddBaggage("a", "aaaaabbbbbcccccddddd");
        _activity.Start();
    }

    [GlobalCleanup]
    public void Cleanup() => _activity.Stop();

    [Benchmark]
    public void ExtractTraceParent() =>
        s_propagator.ExtractTraceIdAndState(
            null,
            static (object? carrier, string name, out string? value, out IEnumerable<string>? values) =>
            {
                value = name == "traceparent" ? "00-0af7651916cd43dd8448eb211c80319c-b9c7c989f97918e1-01" : null;
                values = null;
            },
            out _,
            out _);

    [Benchmark]
    public void InjectBaggage() =>
        s_propagator.Inject(_activity, null, static (object? carrier, string name, string value) => { });
}
