using Doppelganger.Data;

namespace Doppelganger.Modules;

/// <summary>Personal names and job titles.</summary>
public sealed class NameModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>A first name, optionally for a specific gender.</summary>
    public string First(Gender? gender = null) =>
        (gender ?? Random.Enum<Gender>()) == Gender.Female
            ? Random.Pick(EnglishData.FemaleFirstNames)
            : Random.Pick(EnglishData.MaleFirstNames);

    /// <summary>A last (family) name.</summary>
    public string Last() => Random.Pick(EnglishData.LastNames);

    /// <summary>A first and last name, e.g. "Amelia Okafor".</summary>
    public string Full(Gender? gender = null) => $"{First(gender)} {Last()}";

    /// <summary>A name prefix such as "Dr." or "Ms.".</summary>
    public string Prefix(Gender? gender = null) => gender switch
    {
        Gender.Female => Random.Pick("Ms.", "Mrs.", "Dr."),
        Gender.Male => Random.Pick("Mr.", "Dr."),
        _ => Random.Pick(EnglishData.NamePrefixes),
    };

    /// <summary>A name suffix such as "Jr." or "PhD".</summary>
    public string Suffix() => Random.Pick(EnglishData.NameSuffixes);

    /// <summary>A job title, e.g. "Senior Data Engineer".</summary>
    public string JobTitle() =>
        $"{Random.Pick(EnglishData.JobLevels)} {Random.Pick(EnglishData.JobAreas)} {Random.Pick(EnglishData.JobRoles)}";
}
