using BenchmarkDotNet.Attributes;

namespace Ejafi.Lookalike.Benchmarks;

[MemoryDiagnoser]
public class ValueBenchmarks
{
    private const int Seed = 42;

    private readonly Generator _generator = new(Reference.CreateClock(), Seed);

    [Benchmark]
    [AllocationLimit(230)]
    public string Email() => _generator.Internet.Email();

    [Benchmark]
    [AllocationLimit(60)]
    public string Password() => _generator.Internet.Password();

    [Benchmark]
    [AllocationLimit(125)]
    public string Ipv6() => _generator.Internet.Ipv6();

    [Benchmark]
    [AllocationLimit(70)]
    public string PhoneNumber() => _generator.Phone.Number();

    [Benchmark]
    [AllocationLimit(75)]
    public string StreetAddress() => _generator.Address.StreetAddress();

    [Benchmark]
    [AllocationLimit(70)]
    public string CreditCardNumber() => _generator.Finance.CreditCardNumber();

    [Benchmark]
    [AllocationLimit(625)]
    public string Paragraph() => _generator.Text.Paragraph();

    [Benchmark]
    [AllocationLimit(0)]
    public Status EnumValue() => _generator.Random.Enum<Status>();
}
