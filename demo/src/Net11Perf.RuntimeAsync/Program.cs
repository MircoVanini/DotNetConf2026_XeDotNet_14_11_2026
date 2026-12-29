using BenchmarkDotNet.Running;

// dotnet run -c Release -- --filter "*"
// Requires the .NET 11 SDK; the project enables <Features>runtime-async=on</Features>.
BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

public partial class Program;
