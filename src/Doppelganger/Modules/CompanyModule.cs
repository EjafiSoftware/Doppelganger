using Doppelganger.Data;

namespace Doppelganger.Modules;

/// <summary>Company names and corporate filler.</summary>
public sealed class CompanyModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>A company name, e.g. "Cobalt Analytics LLC" or "Nguyen-Patel".</summary>
    public string Name() => Random.Int(0, 3) switch
    {
        0 => $"{doppel.Name.Last()} {Suffix()}",
        1 => $"{doppel.Name.Last()}-{doppel.Name.Last()}",
        2 => $"{doppel.Name.Last()}, {doppel.Name.Last()} and {doppel.Name.Last()}",
        _ => $"{Random.Pick(EnglishData.CompanyAdjectives)} {Random.Pick(EnglishData.CompanyNouns)} {Suffix()}",
    };

    /// <summary>A company suffix, e.g. "Inc.".</summary>
    public string Suffix() => Random.Pick(EnglishData.CompanySuffixes);

    /// <summary>A marketing catch phrase, e.g. "Scalable real-time workflow".</summary>
    public string CatchPhrase() =>
        $"{Random.Pick(EnglishData.CatchPhraseAdjectives)} {Random.Pick(EnglishData.CatchPhraseDescriptors)} {Random.Pick(EnglishData.CatchPhraseNouns)}";

    /// <summary>A department name, e.g. "Engineering".</summary>
    public string Department() => Random.Pick(EnglishData.Departments);

    /// <summary>A 9-digit US Employer Identification Number, e.g. "12-3456789".</summary>
    public string Ein() => Random.Replace("##-#######");
}
