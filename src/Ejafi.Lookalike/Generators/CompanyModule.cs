namespace Ejafi.Lookalike.Generators;

/// <summary>Fills employer and organization fields in test data.</summary>
public readonly struct CompanyModule(Generator generator)
{
    private const double SuffixChance = 0.5;

    private RandomSource Random => generator.Random;

    /// <summary>Supplies a business such as "Cobalt Analytics LLC" or "Okafor Logistics".</summary>
    public string Name()
    {
        var first = Random.Bool() ? Random.Pick(EnglishWords.CompanyAdjectives) : generator.Name.Last();
        var noun = Random.Pick(EnglishWords.CompanyNouns);
        return Random.Chance(SuffixChance) ? $"{first} {noun} {Suffix()}" : $"{first} {noun}";
    }

    /// <summary>Supplies a legal form such as "Inc." or "LLC".</summary>
    public string Suffix() => Random.Pick(EnglishWords.CompanySuffixes);

    /// <summary>Supplies a team within a company, such as "Engineering".</summary>
    public string Department() => Random.Pick(EnglishWords.Departments);

    /// <summary>Supplies a US Employer Identification Number such as "12-3456789".</summary>
    public string Ein() => Random.Pattern("##-#######");
}
