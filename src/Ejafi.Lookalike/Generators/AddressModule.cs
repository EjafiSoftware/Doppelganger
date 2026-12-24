using System.Globalization;

namespace Ejafi.Lookalike.Generators;

/// <summary>Fills address fields in test data with US-format values.</summary>
public readonly struct AddressModule(Generator generator)
{
    private const double PrefixedCityChance = 0.3;
    private const int CoordinateDecimals = 6;
    private const int MaxBuildingNumber = 9999;

    private RandomSource Random => generator.Random;

    /// <summary>Supplies the house number of a street address, from 1 to 9999.</summary>
    public string BuildingNumber() => DrawBuildingNumber().ToString(CultureInfo.InvariantCulture);

    /// <summary>Supplies a street without a house number, such as "Maple Avenue".</summary>
    public string StreetName() => $"{Random.Pick(EnglishWords.StreetNames)} {Random.Pick(EnglishWords.StreetSuffixes)}";

    /// <summary>Supplies the first line of an address, such as "4821 Maple Avenue".</summary>
    public string StreetAddress() =>
        $"{DrawBuildingNumber()} {Random.Pick(EnglishWords.StreetNames)} {Random.Pick(EnglishWords.StreetSuffixes)}";

    /// <summary>Supplies the second line of an address, such as "Suite 210".</summary>
    public string SecondaryAddress() => $"{Random.Pick(EnglishWords.SecondaryUnits)} {Random.Int(1, 999)}";

    /// <summary>Supplies an invented town such as "West Maplewood".</summary>
    public string City() =>
        Random.Chance(PrefixedCityChance)
            ? $"{Random.Pick(EnglishWords.CityPrefixes)} {Random.Pick(EnglishWords.CityRoots)}"
            : Random.Pick(EnglishWords.CityRoots);

    /// <summary>Supplies the full name of one of the 50 US states.</summary>
    public string State() => Random.Pick(EnglishWords.States).Name;

    /// <summary>Supplies the two-letter postal code of one of the 50 US states.</summary>
    public string StateAbbreviation() => Random.Pick(EnglishWords.States).Abbreviation;

    /// <summary>Supplies a five-digit ZIP code.</summary>
    public string ZipCode() => Random.Pattern("#####");

    /// <summary>Supplies a nine-digit ZIP code such as "97035-1182".</summary>
    public string ZipCodePlusFour() => Random.Pattern("#####-####");

    /// <summary>Supplies one of 25 country names.</summary>
    public string Country() => Random.Pick(EnglishWords.Countries).Name;

    /// <summary>Supplies the ISO 3166-1 alpha-2 code of one of the 25 countries <see cref="Country"/> draws from.</summary>
    public string CountryCode() => Random.Pick(EnglishWords.Countries).Code;

    /// <summary>Supplies a latitude in degrees, rounded to six decimal places.</summary>
    public double Latitude(double min = -90, double max = 90) => Math.Round(Random.Double(min, max), CoordinateDecimals);

    /// <summary>Supplies a longitude in degrees, rounded to six decimal places.</summary>
    public double Longitude(double min = -180, double max = 180) => Math.Round(Random.Double(min, max), CoordinateDecimals);

    /// <summary>Supplies a one-line mailing address such as "4821 Maple Avenue, Lakewood, OR 97035".</summary>
    public string FullAddress() => $"{StreetAddress()}, {City()}, {StateAbbreviation()} {ZipCode()}";

    private int DrawBuildingNumber() => Random.Int(1, MaxBuildingNumber);
}
