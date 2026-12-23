using BenchmarkDotNet.Attributes;

namespace Doppelganger.Benchmarks;

[MemoryDiagnoser]
public class MakeBenchmarks
{
    private const int Seed = 42;
    private const int BatchSize = 1000;

    private static readonly Doppel<Customer> _recipe = new Doppel<Customer>()
        .With(customer => customer.Id, doppel => doppel.Index + 1)
        .With(customer => customer.Status, Status.Active);

    private readonly Doppel _doppel = new(Reference.CreateClock(), Seed);

    [Benchmark]
    public Doppel CreateDoppel() => new(TimeProvider.System, Seed);

    [Benchmark]
    public Customer MakeCustomer() => _doppel.Make<Customer>();

    [Benchmark]
    public Customer MakeCustomerFromRecipe() => _recipe.Make(_doppel);

    [Benchmark]
    public Customer MakeCustomerFromExtendedRecipe() =>
        _recipe.With(customer => customer.Status, Status.Closed).Make(_doppel);

    [Benchmark]
    public Product MakePositionalRecord() => _doppel.Make<Product>();

    [Benchmark]
    public List<int> MakeIntegers() => _doppel.Make<int>(BatchSize);
}
