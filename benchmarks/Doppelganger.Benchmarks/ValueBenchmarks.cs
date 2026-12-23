using BenchmarkDotNet.Attributes;

namespace Doppelganger.Benchmarks;

[MemoryDiagnoser]
public class ValueBenchmarks
{
    private const int Seed = 42;

    private readonly Doppel _doppel = new(Reference.CreateClock(), Seed);

    [Benchmark]
    [AllocationLimit(230)]
    public string Email() => _doppel.Internet.Email();

    [Benchmark]
    [AllocationLimit(60)]
    public string Password() => _doppel.Internet.Password();

    [Benchmark]
    [AllocationLimit(125)]
    public string Ipv6() => _doppel.Internet.Ipv6();

    [Benchmark]
    [AllocationLimit(70)]
    public string PhoneNumber() => _doppel.Phone.Number();

    [Benchmark]
    [AllocationLimit(75)]
    public string StreetAddress() => _doppel.Address.StreetAddress();

    [Benchmark]
    [AllocationLimit(70)]
    public string CreditCardNumber() => _doppel.Finance.CreditCardNumber();

    [Benchmark]
    [AllocationLimit(625)]
    public string Paragraph() => _doppel.Text.Paragraph();

    [Benchmark]
    [AllocationLimit(0)]
    public Status EnumValue() => _doppel.Random.Enum<Status>();
}
