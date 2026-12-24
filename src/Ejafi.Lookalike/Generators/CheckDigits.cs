using System.Globalization;

namespace Ejafi.Lookalike.Generators;

internal static class CheckDigits
{
    private const int Modulus = 10;
    private const int IbanModulus = 97;
    private const int IbanDigitShift = 10;
    private const int IbanLetterShift = 100;
    private const int IbanLetterOffset = 10;
    private const string IbanPlaceholder = "00";
    private const string IbanCheckDigitFormat = "00";

    private static ReadOnlySpan<byte> AbaWeights => [3, 7, 1];

    public static char Luhn(ReadOnlySpan<char> payload)
    {
        var sum = 0;
        var isDoubled = true;
        for (var i = payload.Length - 1; i >= 0; i--)
        {
            var digit = payload[i] - '0';
            if (isDoubled)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            isDoubled = !isDoubled;
        }

        return Complement(sum);
    }

    public static char Aba(ReadOnlySpan<char> payload)
    {
        var sum = 0;
        for (var i = 0; i < payload.Length; i++)
        {
            sum += (payload[i] - '0') * AbaWeights[i % AbaWeights.Length];
        }

        return Complement(sum);
    }

    public static char Ean13(ReadOnlySpan<char> payload)
    {
        var sum = 0;
        for (var i = 0; i < payload.Length; i++)
        {
            sum += (payload[i] - '0') * (i % 2 == 0 ? 1 : 3);
        }

        return Complement(sum);
    }

    public static string ComputeIban(string countryCode, string account)
    {
        var remainder = 0;
        foreach (var character in $"{account}{countryCode}{IbanPlaceholder}")
        {
            remainder = char.IsAsciiDigit(character)
                ? ((remainder * IbanDigitShift) + character - '0') % IbanModulus
                : ((remainder * IbanLetterShift) + character - 'A' + IbanLetterOffset) % IbanModulus;
        }

        return (IbanModulus + 1 - remainder).ToString(IbanCheckDigitFormat, CultureInfo.InvariantCulture);
    }

    public static bool IsDigits(ReadOnlySpan<char> value) => !value.ContainsAnyExceptInRange('0', '9');

    private static char Complement(int sum) => (char)('0' + ((Modulus - (sum % Modulus)) % Modulus));
}
