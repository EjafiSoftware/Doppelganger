using Doppelganger.Data;

namespace Doppelganger.Modules;

/// <summary>E-mail addresses, user names, URLs and network addresses.</summary>
public sealed class InternetModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>
    /// An e-mail address at a reserved domain (example.com, example.net or example.org),
    /// so it can never reach a real inbox.
    /// </summary>
    public string Email(string? firstName = null, string? lastName = null) =>
        $"{UserName(firstName, lastName)}@{Random.Pick(EnglishData.SafeEmailDomains)}";

    /// <summary>An e-mail address at the given domain.</summary>
    public string EmailAt(string domain, string? firstName = null, string? lastName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
        return $"{UserName(firstName, lastName)}@{domain}";
    }

    /// <summary>A user name such as "amelia.okafor" or "lchen42".</summary>
    public string UserName(string? firstName = null, string? lastName = null)
    {
        var first = TextUtil.ToAsciiToken(firstName ?? doppel.Name.First());
        var last = TextUtil.ToAsciiToken(lastName ?? doppel.Name.Last());
        if (first.Length == 0)
        {
            first = "user";
        }

        if (last.Length == 0)
        {
            last = Random.Digits(3);
        }

        return Random.Int(0, 3) switch
        {
            0 => $"{first}.{last}",
            1 => $"{first}_{last}",
            2 => $"{first[0]}{last}{Random.Int(1, 99)}",
            _ => $"{first}{Random.Int(1, 999)}",
        };
    }

    /// <summary>A single domain label, e.g. "contoso".</summary>
    public string DomainWord() => Random.Pick(EnglishData.DomainWords);

    /// <summary>A top-level domain, e.g. "org".</summary>
    public string DomainSuffix() => Random.Pick(EnglishData.TopLevelDomains);

    /// <summary>A domain name, e.g. "fabrikam.io".</summary>
    public string DomainName() => $"{DomainWord()}.{DomainSuffix()}";

    /// <summary>A URL, e.g. "https://www.contoso.com".</summary>
    public string Url(bool https = true) => $"{(https ? "https" : "http")}://www.{DomainName()}";

    /// <summary>A URL with a path, e.g. "https://www.contoso.com/dolor-magna".</summary>
    public string UrlWithPath(bool https = true) => $"{Url(https)}/{Slug()}";

    /// <summary>A lowercase, hyphenated slug, e.g. "lorem-ipsum-dolor".</summary>
    public string Slug(int wordCount = 3) => string.Join('-', doppel.Lorem.Words(wordCount));

    /// <summary>An IPv4 address.</summary>
    public string Ipv4() => $"{Random.Int(1, 223)}.{Random.Int(0, 255)}.{Random.Int(0, 255)}.{Random.Int(1, 254)}";

    /// <summary>An IPv6 address in full (non-compressed) form.</summary>
    public string Ipv6() => string.Join(':', Enumerable.Range(0, 8).Select(_ => Random.Hex(4)));

    /// <summary>A colon-separated MAC address.</summary>
    public string MacAddress() => string.Join(':', Enumerable.Range(0, 6).Select(_ => Random.Hex(2)));

    /// <summary>A port number in the registered/dynamic range.</summary>
    public int Port() => Random.Int(1024, 65535);

    /// <summary>
    /// A password with at least one lowercase letter, uppercase letter, digit and symbol.
    /// </summary>
    public string Password(int length = 12)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 4);
        const string symbols = "!@#$%^&*-_=+?";
        var chars = new List<char>
        {
            Random.Letters(1, lowercase: true)[0],
            Random.Letters(1)[0],
            Random.Digits(1)[0],
            Random.Pick(symbols.ToCharArray()),
        };
        while (chars.Count < length)
        {
            chars.Add(Random.Int(0, 3) switch
            {
                0 => Random.Letters(1)[0],
                1 => Random.Digits(1)[0],
                _ => Random.Letters(1, lowercase: true)[0],
            });
        }

        return new string(Random.Shuffle(chars).ToArray());
    }

    /// <summary>A browser-like user agent string.</summary>
    public string UserAgent() =>
        $"Mozilla/5.0 ({Random.Pick("Windows NT 10.0; Win64; x64", "Macintosh; Intel Mac OS X 14_5", "X11; Linux x86_64")}) " +
        $"Doppelganger/{Random.Int(1, 9)}.{Random.Int(0, 9)}";
}
