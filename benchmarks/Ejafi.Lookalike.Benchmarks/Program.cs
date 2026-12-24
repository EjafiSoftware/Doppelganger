using BenchmarkDotNet.Running;
using Ejafi.Lookalike.Benchmarks;

var summaries = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
var failures = BenchmarkGate.FindFailures([.. summaries]);
foreach (var failure in failures)
{
    Console.Error.WriteLine(failure);
}

return failures.Count == 0 ? 0 : 1;
