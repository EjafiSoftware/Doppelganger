using Doppelganger.Data;

namespace Doppelganger.Modules;

/// <summary>Money, account numbers and payment-card numbers.</summary>
public sealed class FinanceModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>A monetary amount.</summary>
    public decimal Amount(decimal min = 0, decimal max = 1000, int decimals = 2) => Random.Decimal(min, max, decimals);

    /// <summary>An ISO 4217 currency code, e.g. "EUR".</summary>
    public string CurrencyCode() => Random.Pick(EnglishData.CurrencyCodes);

    /// <summary>A bank account number of the given length.</summary>
    public string AccountNumber(int length = 10) => Random.Digits(length);

    /// <summary>A 9-digit ABA routing number with a valid checksum.</summary>
    public string RoutingNumber()
    {
        var digits = Random.Digits(8);
        int D(int i) => digits[i] - '0';
        var partial = (3 * (D(0) + D(3) + D(6))) + (7 * (D(1) + D(4) + D(7))) + D(2) + D(5);
        return digits + ((10 - (partial % 10)) % 10);
    }

    /// <summary>
    /// A 16-digit card number that passes the Luhn check. It starts with 4 (the Visa range),
    /// so it looks real to validators; do not send it to a live payment processor.
    /// </summary>
    public string CreditCardNumber() => WithLuhnCheckDigit("4" + Random.Digits(14));

    /// <summary>A card verification value (3 digits).</summary>
    public string Cvv() => Random.Digits(3);

    /// <summary>A card expiry in MM/yy form, in the future relative to the reference date.</summary>
    public string CardExpiry()
    {
        var date = doppel.ReferenceDate.AddMonths(Random.Int(1, 60));
        return date.ToString("MM/yy", System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Returns <c>true</c> if <paramref name="number"/> passes the Luhn (mod 10) check.</summary>
    public static bool IsLuhnValid(string number)
    {
        ArgumentNullException.ThrowIfNull(number);
        if (number.Length < 2 || !number.All(char.IsAsciiDigit))
        {
            return false;
        }

        return LuhnSum(number, hasCheckDigit: true) % 10 == 0;
    }

    internal static string WithLuhnCheckDigit(string payload) =>
        payload + ((10 - (LuhnSum(payload, hasCheckDigit: false) % 10)) % 10);

    private static int LuhnSum(string digits, bool hasCheckDigit)
    {
        var sum = 0;
        var doubleIt = !hasCheckDigit;
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var d = digits[i] - '0';
            if (doubleIt)
            {
                d *= 2;
                if (d > 9)
                {
                    d -= 9;
                }
            }

            sum += d;
            doubleIt = !doubleIt;
        }

        return sum;
    }
}
