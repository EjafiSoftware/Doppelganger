using BenchmarkDotNet.Attributes;

namespace Ejafi.Lookalike.Benchmarks;

[MemoryDiagnoser]
public class MakeBenchmarks
{
    private const int Seed = 42;
    private const int BatchSize = 1000;

    private static readonly Fake<Customer> _recipe = new Fake<Customer>()
        .With(customer => customer.Id, fake => fake.Index + 1)
        .With(customer => customer.Status, Status.Active);

    private readonly Fake _fake = new(Reference.CreateClock(), Seed);

    [Benchmark]
    [AllocationLimit(120)]
    public Fake CreateFake() => new(TimeProvider.System, Seed);

    [Benchmark]
    [AllocationLimit(3000)]
    public Customer MakeCustomer() => _fake.Make<Customer>();

    [Benchmark]
    [AllocationLimit(3000)]
    public Customer MakeCustomerFromRecipe() => _recipe.Make(_fake);

    [Benchmark]
    [AllocationLimit(7700)]
    public Customer MakeCustomerFromExtendedRecipe() =>
        _recipe.With(customer => customer.Status, Status.Closed).Make(_fake);

    [Benchmark]
    [AllocationLimit(700)]
    public Product MakePositionalRecord() => _fake.Make<Product>();

    [Benchmark]
    [AllocationLimit(34_000)]
    public List<int> MakeIntegers() => _fake.Make<int>(BatchSize);
}
