using Doppelganger.Data;

namespace Doppelganger.Modules;

/// <summary>Postal addresses and geographic coordinates (United States format).</summary>
public sealed class AddressModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>A building number, e.g. "4821".</summary>
    public string BuildingNumber() => Random.Int(1, 9999).ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>A street name, e.g. "Maple Avenue".</summary>
    public string StreetName() => $"{Random.Pick(EnglishData.StreetNames)} {Random.Pick(EnglishData.StreetSuffixes)}";

    /// <summary>A street address, e.g. "4821 Maple Avenue", optionally with a unit.</summary>
    public string StreetAddress(bool includeUnit = false) =>
        includeUnit ? $"{BuildingNumber()} {StreetName()} {SecondaryAddress()}" : $"{BuildingNumber()} {StreetName()}";

    /// <summary>A secondary address line, e.g. "Suite 210".</summary>
    public string SecondaryAddress() => $"{Random.Pick(EnglishData.SecondaryUnits)} {Random.Int(1, 999)}";

    /// <summary>A (fictional) city name, e.g. "West Maplewood".</summary>
    public string City() =>
        Random.Chance(0.3)
            ? $"{Random.Pick(EnglishData.CityPrefixes)} {Random.Pick(EnglishData.CityRoots)}"
            : Random.Pick(EnglishData.CityRoots);

    /// <summary>A US state name, e.g. "Oregon".</summary>
    public string State() => Random.Pick(EnglishData.States).Name;

    /// <summary>A US state's two-letter code, e.g. "OR".</summary>
    public string StateAbbreviation() => Random.Pick(EnglishData.States).Abbreviation;

    /// <summary>A ZIP code, five digits or ZIP+4.</summary>
    public string ZipCode(bool plusFour = false) => plusFour ? Random.Replace("#####-####") : Random.Replace("#####");

    /// <summary>A country name.</summary>
    public string Country() => Random.Pick(EnglishData.Countries).Name;

    /// <summary>An ISO 3166-1 alpha-2 country code.</summary>
    public string CountryCode() => Random.Pick(EnglishData.Countries).Code;

    /// <summary>A latitude in degrees.</summary>
    public double Latitude(double min = -90, double max = 90) => Math.Round(Random.Double(min, max), 6);

    /// <summary>A longitude in degrees.</summary>
    public double Longitude(double min = -180, double max = 180) => Math.Round(Random.Double(min, max), 6);

    /// <summary>A one-line address, e.g. "4821 Maple Avenue, Lakewood, OR 97035".</summary>
    public string FullAddress() => $"{StreetAddress()}, {City()}, {StateAbbreviation()} {ZipCode()}";
}
