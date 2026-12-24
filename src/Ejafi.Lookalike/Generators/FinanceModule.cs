using System.Globalization;

namespace Ejafi.Lookalike.Generators;

/// <summary>Fills payment and banking fields in test data.</summary>
public readonly struct FinanceModule(Fake fake)
{
    private const int RoutingDigits = 9;
    private const int MaxFederalReserveDistrict = 12;
    private const string FederalReserveDistrictFormat = "00";
    private const int CvvDigits = 3;
    private const int MaxCardExpiryMonths = 60;
    private const string CardExpiryFormat = "MM/yy";

    private static readonly IbanFormat[] _ibanFormats =
    [
        new("AT", "################"),
        new("DE", "##################"),
        new("GB", "????##############"),
        new("IE", "????##############"),
        new("NL", "????##########"),
    ];

    private RandomSource Random => fake.Random;

    /// <summary>Supplies a money amount between <paramref name="min"/> and <paramref name="max"/>.</summary>
    public decimal Amount(decimal min = 0, decimal max = 1000, int decimals = 2) => Random.Decimal(min, max, decimals);

    /// <summary>Supplies an ISO 4217 currency code such as "EUR".</summary>
    public string CurrencyCode() => Random.Pick(EnglishWords.CurrencyCodes);

    /// <summary>Supplies a bank account number made of random digits.</summary>
    public string AccountNumber(int length = 10) => Random.Digits(length);

    /// <summary>Supplies an IBAN such as "GB29NWBK60161331926819", in the format of Austria, Germany, Ireland, the Netherlands, or the United Kingdom, that passes the check-digit validation.</summary>
    public string Iban()
    {
        var format = Random.Pick(_ibanFormats);
        var account = Random.Pattern(format.AccountPattern);
        return $"{format.CountryCode}{CheckDigits.ComputeIban(format.CountryCode, account)}{account}";
    }

    /// <summary>Supplies a random 9-digit US bank routing number that starts with a Federal Reserve district from 01 to 12 and passes the ABA checksum, which can belong to a real bank.</summary>
    public string RoutingNumber()
    {
        Span<char> number = stackalloc char[RoutingDigits];
        Random.FillCharacters(number, RandomSource.DigitCharacters);
        var district = Random.Int(1, MaxFederalReserveDistrict);
        district.TryFormat(number, out _, FederalReserveDistrictFormat, CultureInfo.InvariantCulture);
        number[^1] = CheckDigits.Aba(number[..^1]);
        return new string(number);
    }

    /// <summary>Supplies one of nine 16-digit Visa, Mastercard, and Discover numbers that Stripe publishes for testing, so it passes the Luhn check but repeats often.</summary>
    public string CreditCardNumber() => Random.Pick(EnglishWords.TestCardNumbers);

    /// <summary>Supplies a 3-digit card security code.</summary>
    public string Cvv() => Random.Digits(CvvDigits);

    /// <summary>Supplies an MM/yy card expiry within five years after <see cref="Fake.UtcNow"/>.</summary>
    public string CardExpiry() =>
        fake.UtcNow
            .AddMonths(Random.Int(1, MaxCardExpiryMonths))
            .ToString(CardExpiryFormat, CultureInfo.InvariantCulture);

    /// <summary>Verifies that a number is all digits and passes the Luhn check.</summary>
    public static bool IsLuhnValid(string number)
    {
        ArgumentNullException.ThrowIfNull(number);
        if (number.Length < 2 || !CheckDigits.IsDigits(number))
        {
            return false;
        }

        return CheckDigits.Luhn(number.AsSpan()[..^1]) == number[^1];
    }

    /// <summary>Verifies that a number has 9 digits and passes the ABA routing checksum.</summary>
    public static bool IsRoutingNumberValid(string number)
    {
        ArgumentNullException.ThrowIfNull(number);
        if (number.Length != RoutingDigits || !CheckDigits.IsDigits(number))
        {
            return false;
        }

        return CheckDigits.Aba(number.AsSpan()[..^1]) == number[^1];
    }
}
