using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;

namespace Ejafi.Lookalike.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RunStrategy.ColdStart, launchCount: 20, warmupCount: 0, iterationCount: 1, invocationCount: 1)]
public class FirstMakeBenchmarks
{
    private const int Seed = 42;

    [Params(1, 20)]
    public int Count { get; set; }

    [Benchmark]
    public List<Customer> MakeCustomersInNewProcess() => new Generator(Reference.CreateClock(), Seed).Make<Customer>(Count);
}
