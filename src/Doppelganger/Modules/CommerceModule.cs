using Doppelganger.Data;

namespace Doppelganger.Modules;

/// <summary>Products, prices and colors.</summary>
public sealed class CommerceModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>A product name, e.g. "Ergonomic Bamboo Lamp".</summary>
    public string ProductName() =>
        $"{Random.Pick(EnglishData.ProductAdjectives)} {Random.Pick(EnglishData.ProductMaterials)} {Random.Pick(EnglishData.ProductNouns)}";

    /// <summary>A product category, e.g. "Garden".</summary>
    public string Category() => Random.Pick(EnglishData.ProductCategories);

    /// <summary>A price, e.g. 49.99.</summary>
    public decimal Price(decimal min = 1, decimal max = 1000) => Random.Decimal(min, max, 2);

    /// <summary>A stock keeping unit, e.g. "KXQ-40921".</summary>
    public string Sku() => Random.Replace("???-#####");

    /// <summary>A color name, e.g. "teal".</summary>
    public string Color() => Random.Pick(EnglishData.Colors);

    /// <summary>A hex color, e.g. "#3fa2c4".</summary>
    public string HexColor() => $"#{Random.Hex(6)}";

    /// <summary>A valid 13-digit EAN barcode (with check digit).</summary>
    public string Ean13()
    {
        var digits = Random.Digits(12);
        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);
        }

        return digits + ((10 - (sum % 10)) % 10);
    }
}
