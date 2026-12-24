using System.Globalization;
using System.Numerics;

namespace Ejafi.Lookalike.Tests;

/// <summary>Computes the ISO 7064 remainder separately from the library, which is 1 for a valid IBAN.</summary>
internal static class IbanChecksum
{
    private const int Modulus = 97;
    private const int HeaderLength = 4;
    private const int LetterOffset = 10;

    public static int ComputeRemainder(string iban)
    {
        var rearranged = iban[HeaderLength..] + iban[..HeaderLength];
        var digits = string.Concat(rearranged.Select(character => char.IsAsciiDigit(character) ? character - '0' : character - 'A' + LetterOffset));
        return (int)(BigInteger.Parse(digits, CultureInfo.InvariantCulture) % Modulus);
    }
}
