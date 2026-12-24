using System.Diagnostics;
using System.Text;

namespace Ejafi.Lookalike.Generators;

/// <summary>Fills account, web, and network fields in test data.</summary>
public readonly struct InternetModule(Fake fake)
{
    private const string PasswordSymbols = "!@#$%^&*-_=+?";
    private const string PasswordAlphanumerics =
        RandomSource.LowercaseLetterCharacters + RandomSource.UppercaseLetterCharacters + RandomSource.DigitCharacters;

    private const int MinimumPasswordLength = 4;
    private const int MaxStackCharacters = 128;
    private const string FallbackFirstName = "user";
    private const int FallbackLastNameDigits = 3;
    private const int Ipv6Groups = 8;
    private const int Ipv6GroupDigits = 4;
    private const int MacAddressOctets = 6;
    private const int OctetDigits = 2;

    private RandomSource Random => fake.Random;

    /// <summary>Supplies an e-mail address at example.com, example.net, or example.org, which RFC 2606 reserves, so mail can't reach a real inbox.</summary>
    public string Email(string? firstName = null, string? lastName = null) =>
        $"{UserName(firstName, lastName)}@{Random.Pick(EnglishWords.ReservedDomains)}";

    /// <summary>Supplies an e-mail address at a domain the caller chooses.</summary>
    public string EmailAt(string domain, string? firstName = null, string? lastName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
        return $"{UserName(firstName, lastName)}@{domain}";
    }

    /// <summary>Supplies a login such as "amelia.okafor" or "lchen42", built from the names when they're passed.</summary>
    public string UserName(string? firstName = null, string? lastName = null)
    {
        var first = ToAsciiToken(firstName ?? fake.Name.First());
        var last = ToAsciiToken(lastName ?? fake.Name.Last());
        if (first.Length == 0)
        {
            first = FallbackFirstName;
        }

        if (last.Length == 0)
        {
            last = Random.Digits(FallbackLastNameDigits);
        }

        return Random.Int(0, 3) switch
        {
            0 => $"{first}.{last}",
            1 => $"{first}_{last}",
            2 => $"{first[0]}{last}{Random.Int(1, 99)}",
            3 => $"{first}{Random.Int(1, 999)}",
            _ => throw new UnreachableException(),
        };
    }

    /// <summary>Supplies the label of a domain without its suffix, such as "tallpine".</summary>
    public string DomainWord() => Random.Pick(EnglishWords.DomainWords);

    /// <summary>Supplies a top-level domain such as "org".</summary>
    public string DomainSuffix() => Random.Pick(EnglishWords.TopLevelDomains);

    /// <summary>Supplies a host such as "copperleaf.example.com", under a domain that RFC 2606 reserves, so a request can't reach a real site.</summary>
    public string DomainName() => $"{DomainWord()}.{Random.Pick(EnglishWords.ReservedDomains)}";

    /// <summary>Supplies a site address such as "https://www.copperleaf.example.com".</summary>
    public string Url() => $"https://www.{DomainName()}";

    /// <summary>Supplies a page address such as "https://www.copperleaf.example.com/dolor-magna".</summary>
    public string UrlWithPath() => $"{Url()}/{Slug()}";

    /// <summary>Supplies a lowercase, hyphenated path segment such as "lorem-ipsum-dolor".</summary>
    public string Slug(int wordCount = 3) => fake.Text.JoinWords(wordCount, '-');

    /// <summary>Supplies a dotted-quad address in the unicast range.</summary>
    public string Ipv4() => $"{Random.Int(1, 223)}.{Random.Int(0, 255)}.{Random.Int(0, 255)}.{Random.Int(1, 254)}";

    /// <summary>Supplies an address written as eight full groups of four hex digits.</summary>
    public string Ipv6() => HexGroups(Ipv6Groups, Ipv6GroupDigits);

    /// <summary>Supplies a hardware address written as six colon-separated hex pairs.</summary>
    public string MacAddress() => HexGroups(MacAddressOctets, OctetDigits);

    /// <summary>Supplies a TCP or UDP port from 1024 to 65535.</summary>
    public int Port() => Random.Int(1024, 65535);

    /// <summary>Supplies a password that meets common complexity rules, with at least one lowercase letter, uppercase letter, digit, and symbol.</summary>
    public string Password(int length = 12)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, MinimumPasswordLength);
        var password = length <= MaxStackCharacters ? stackalloc char[length] : new char[length];
        password[0] = Random.Character(RandomSource.LowercaseLetterCharacters);
        password[1] = Random.Character(RandomSource.UppercaseLetterCharacters);
        password[2] = Random.Character(RandomSource.DigitCharacters);
        password[3] = Random.Character(PasswordSymbols);
        Random.FillCharacters(password[MinimumPasswordLength..], PasswordAlphanumerics);
        Random.ShuffleInPlace(password);
        return new string(password);
    }

    /// <summary>Supplies a browser-style User-Agent header value.</summary>
    public string UserAgent() =>
        $"Mozilla/5.0 ({Random.Pick("Windows NT 10.0; Win64; x64", "Macintosh; Intel Mac OS X 14_5", "X11; Linux x86_64")}) " +
        $"Lookalike/{Random.Int(1, 9)}.{Random.Int(0, 9)}";

    private string HexGroups(int groupCount, int groupDigits) =>
        string.Create(
            (groupCount * (groupDigits + 1)) - 1,
            (Random, GroupLength: groupDigits + 1),
            static (characters, state) =>
            {
                state.Random.FillCharacters(characters, RandomSource.HexCharacters);
                for (var i = state.GroupLength - 1; i < characters.Length; i += state.GroupLength)
                {
                    characters[i] = ':';
                }
            });

    private static string ToAsciiToken(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var token = normalized.Length <= MaxStackCharacters ? stackalloc char[normalized.Length] : new char[normalized.Length];
        var length = 0;
        foreach (var character in normalized)
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                token[length++] = char.ToLowerInvariant(character);
            }
        }

        return new string(token[..length]);
    }
}
