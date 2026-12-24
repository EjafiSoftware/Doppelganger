using BenchmarkDotNet.Attributes;

namespace Ejafi.Lookalike.Benchmarks;

[MemoryDiagnoser]
public class MakeBenchmarks
{
    private const int Seed = 42;
    private const int BatchSize = 1000;

    private static readonly Recipe<Customer> _recipe = new Recipe<Customer>()
        .With(customer => customer.Id, generator => generator.Index + 1)
        .With(customer => customer.Status, Status.Active);

    private readonly Generator _generator = new(Reference.CreateClock(), Seed);

    [Benchmark]
    [AllocationLimit(120)]
    public Generator CreateGenerator() => new(TimeProvider.System, Seed);

    [Benchmark]
    [AllocationLimit(3000)]
    public Customer MakeCustomer() => _generator.Make<Customer>();

    [Benchmark]
    [AllocationLimit(3000)]
    public Customer MakeCustomerFromRecipe() => _recipe.Make(_generator);

    [Benchmark]
    [AllocationLimit(7700)]
    public Customer MakeCustomerFromExtendedRecipe() =>
        _recipe.With(customer => customer.Status, Status.Closed).Make(_generator);

    [Benchmark]
    [AllocationLimit(700)]
    public Product MakePositionalRecord() => _generator.Make<Product>();

    [Benchmark]
    [AllocationLimit(34_000)]
    public List<int> MakeIntegers() => _generator.Make<int>(BatchSize);
}
