using BenchmarkDotNet.Attributes;

namespace Ejafi.Lookalike.Benchmarks;

[MemoryDiagnoser]
public class ValueBenchmarks
{
    private const int Seed = 42;

    private readonly Fake _fake = new(Reference.CreateClock(), Seed);

    [Benchmark]
    [AllocationLimit(230)]
    public string Email() => _fake.Internet.Email();

    [Benchmark]
    [AllocationLimit(60)]
    public string Password() => _fake.Internet.Password();

    [Benchmark]
    [AllocationLimit(125)]
    public string Ipv6() => _fake.Internet.Ipv6();

    [Benchmark]
    [AllocationLimit(70)]
    public string PhoneNumber() => _fake.Phone.Number();

    [Benchmark]
    [AllocationLimit(75)]
    public string StreetAddress() => _fake.Address.StreetAddress();

    [Benchmark]
    [AllocationLimit(70)]
    public string CreditCardNumber() => _fake.Finance.CreditCardNumber();

    [Benchmark]
    [AllocationLimit(625)]
    public string Paragraph() => _fake.Text.Paragraph();

    [Benchmark]
    [AllocationLimit(0)]
    public Status EnumValue() => _fake.Random.Enum<Status>();
}
