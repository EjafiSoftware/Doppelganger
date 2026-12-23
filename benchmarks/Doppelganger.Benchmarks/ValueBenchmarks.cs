using BenchmarkDotNet.Attributes;

namespace Doppelganger.Benchmarks;

[MemoryDiagnoser]
public class ValueBenchmarks
{
    private const int Seed = 42;

    private readonly Doppel _doppel = new(Reference.CreateClock(), Seed);

    [Benchmark]
    public string Email() => _doppel.Internet.Email();

    [Benchmark]
    public string Password() => _doppel.Internet.Password();

    [Benchmark]
    public string Ipv6() => _doppel.Internet.Ipv6();

    [Benchmark]
    public string PhoneNumber() => _doppel.Phone.Number();

    [Benchmark]
    public string StreetAddress() => _doppel.Address.StreetAddress();

    [Benchmark]
    public string CreditCardNumber() => _doppel.Finance.CreditCardNumber();

    [Benchmark]
    public string Paragraph() => _doppel.Text.Paragraph();

    [Benchmark]
    public Status EnumValue() => _doppel.Random.Enum<Status>();
}
