using System.Globalization;

namespace Ejafi.Lookalike.Generators;

/// <summary>Fills payment and banking fields in test data.</summary>
public readonly struct FinanceModule(Fake fake)
{
    private const int RoutingDigits = 9;
    private const int CvvDigits = 3;
    private const int MaxCardExpiryMonths = 60;
    private const string CardExpiryFormat = "MM/yy";

    private RandomSource Random => fake.Random;

    /// <summary>Supplies a money amount between <paramref name="min"/> and <paramref name="max"/>.</summary>
    public decimal Amount(decimal min = 0, decimal max = 1000, int decimals = 2) => Random.Decimal(min, max, decimals);

    /// <summary>Supplies an ISO 4217 currency code such as "EUR".</summary>
    public string CurrencyCode() => Random.Pick(EnglishWords.CurrencyCodes);

    /// <summary>Supplies a bank account number made of random digits.</summary>
    public string AccountNumber(int length = 10) => Random.Digits(length);

    /// <summary>Supplies a random 9-digit US bank routing number that passes the ABA checksum, which can belong to a real bank.</summary>
    public string RoutingNumber()
    {
        Span<char> number = stackalloc char[RoutingDigits];
        Random.FillCharacters(number, RandomSource.DigitCharacters);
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
