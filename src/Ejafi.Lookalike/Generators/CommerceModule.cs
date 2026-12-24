namespace Ejafi.Lookalike.Generators;

/// <summary>Fills product and barcode fields in test data.</summary>
public readonly struct CommerceModule(Generator generator)
{
    private const double VariantChance = 0.3;
    private const int Ean13PayloadDigits = 12;
    private const int HexColorDigits = 6;

    private RandomSource Random => generator.Random;

    /// <summary>Supplies a catalog item such as "Kestrel Wireless Earbuds" or "Alder Yoga Mat Pro".</summary>
    public string ProductName()
    {
        var line = Random.Pick(EnglishWords.ProductLines);
        var type = Random.Pick(EnglishWords.ProductTypes);
        return Random.Chance(VariantChance) ? $"{line} {type} {Random.Pick(EnglishWords.ProductVariants)}" : $"{line} {type}";
    }

    /// <summary>Supplies a store department such as "Garden".</summary>
    public string Category() => Random.Pick(EnglishWords.ProductCategories);

    /// <summary>Supplies a stock keeping unit such as "KXQ-40921".</summary>
    public string Sku() => Random.Pattern("???-#####");

    /// <summary>Supplies a plain color word such as "teal".</summary>
    public string Color() => Random.Pick(EnglishWords.Colors);

    /// <summary>Supplies a CSS hex color such as "#3fa2c4".</summary>
    public string HexColor() => $"#{Random.Hex(HexColorDigits)}";

    /// <summary>Supplies a 13-digit barcode that passes EAN check-digit validation.</summary>
    public string Ean13()
    {
        Span<char> barcode = stackalloc char[Ean13PayloadDigits + 1];
        Random.FillCharacters(barcode, RandomSource.DigitCharacters);
        barcode[^1] = CheckDigits.Ean13(barcode[..^1]);
        return new string(barcode);
    }

    /// <summary>Verifies that a barcode has 13 digits and a correct EAN check digit.</summary>
    public static bool IsEan13Valid(string barcode)
    {
        ArgumentNullException.ThrowIfNull(barcode);
        if (barcode.Length != Ean13PayloadDigits + 1 || !CheckDigits.IsDigits(barcode))
        {
            return false;
        }

        return CheckDigits.Ean13(barcode.AsSpan()[..^1]) == barcode[^1];
    }
}
