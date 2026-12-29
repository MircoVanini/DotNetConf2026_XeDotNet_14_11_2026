using BenchmarkDotNet.Running;

// Examples:
//   dotnet run -c Release -f net11.0 -- --filter "*"                  (everything, ~25 min)
//   dotnet run -c Release -f net11.0 -- --filter "*Regex*"            (one area)
//   dotnet run -c Release -f net11.0 -- --list flat                   (list benchmarks)
//
// Every benchmark class is decorated with [Config(typeof(RuntimeComparisonConfig))],
// so each one runs on .NET 10 (baseline) and .NET 11 and reports the ratio between them.
BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

public partial class Program;
