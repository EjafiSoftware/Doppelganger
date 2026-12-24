namespace Ejafi.Lookalike.Generators;

/// <summary>Fills person-name and job-title fields in test data.</summary>
public readonly struct NameModule(Generator generator)
{
    private RandomSource Random => generator.Random;

    /// <summary>Supplies a given name, from the list for <paramref name="gender"/> when one is passed.</summary>
    public string First(Gender? gender = null) =>
        (gender ?? (Random.Bool() ? Gender.Female : Gender.Male)) == Gender.Female
            ? Random.Pick(EnglishWords.FemaleFirstNames)
            : Random.Pick(EnglishWords.MaleFirstNames);

    /// <summary>Supplies a family name such as "Okafor".</summary>
    public string Last() => Random.Pick(EnglishWords.LastNames);

    /// <summary>Supplies a given and family name such as "Amelia Okafor".</summary>
    public string Full(Gender? gender = null) => $"{First(gender)} {Last()}";

    /// <summary>Supplies an honorific such as "Dr." or "Ms." that suits <paramref name="gender"/>.</summary>
    public string Prefix(Gender? gender = null) => gender switch
    {
        Gender.Female => Random.Pick(EnglishWords.FemaleNamePrefixes),
        Gender.Male => Random.Pick(EnglishWords.MaleNamePrefixes),
        null => Random.Pick(EnglishWords.NamePrefixes),
        _ => throw new ArgumentOutOfRangeException(nameof(gender), gender, null),
    };

    /// <summary>Supplies a generational or professional suffix such as "Jr." or "PhD".</summary>
    public string Suffix() => Random.Pick(EnglishWords.NameSuffixes);

    /// <summary>Supplies an occupation such as "Logistics Coordinator".</summary>
    public string JobTitle() => Random.Pick(EnglishWords.JobTitles);
}
