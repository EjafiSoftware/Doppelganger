using System.Globalization;

namespace Ejafi.Lookalike.Generators;

/// <summary>Fills phone fields with North American numbers from the range reserved for fiction.</summary>
public readonly struct PhoneModule(Generator generator)
{
    private const string FictionalExchange = "555";
    private const int MinAreaCode = 200;
    private const int MaxAreaCode = 999;
    private const int MinFictionalLine = 100;
    private const int MaxFictionalLine = 199;

    /// <summary>Supplies a number from 555-0100 to 555-0199, such as "(415) 555-0142".</summary>
    public string Number() =>
        $"({DrawAreaCode()}) {FictionalExchange}-0{DrawFictionalLine()}";

    /// <summary>Supplies an E.164 number from 555-0100 to 555-0199, such as "+14155550142".</summary>
    public string E164() =>
        $"+1{DrawAreaCode()}{FictionalExchange}0{DrawFictionalLine()}";

    /// <summary>Supplies a three-digit area code that doesn't start with 0 or 1.</summary>
    public string AreaCode() => DrawAreaCode().ToString(CultureInfo.InvariantCulture);

    private int DrawAreaCode() => generator.Random.Int(MinAreaCode, MaxAreaCode);

    private int DrawFictionalLine() => generator.Random.Int(MinFictionalLine, MaxFictionalLine);
}
