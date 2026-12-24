using System.Globalization;

namespace Ejafi.Lookalike.AutoFill;

internal static class NameAwareValues
{
    private const int MinimumSuffixKeyLength = 4;
    private const string IdSuffix = "id";

    private static readonly NameRule[] _stringRules =
    [
        new(["email", "emailaddress", "mail"], fake => fake.Internet.Email()),
        new(["firstname", "givenname", "forename"], fake => fake.Name.First()),
        new(["lastname", "surname", "familyname"], fake => fake.Name.Last()),
        new(["middlename"], fake => fake.Name.First()),
        new(["fullname", "displayname", "name", "contactname", "customername"], fake => fake.Name.Full()),
        new(["username", "login", "handle", "nickname"], fake => fake.Internet.UserName()),
        new(["password", "passwordhash", "secret"], fake => fake.Internet.Password()),
        new(["jobtitle", "position", "occupation", "role"], fake => fake.Name.JobTitle()),
        new(["company", "companyname", "employer", "organization", "organisation"], fake => fake.Company.Name()),
        new(["department"], fake => fake.Company.Department()),
        new(["phone", "phonenumber", "mobile", "cell", "telephone", "fax"], fake => fake.Phone.Number()),
        new(["street", "streetaddress", "address", "address1", "addressline1", "line1"], fake => fake.Address.StreetAddress()),
        new(["address2", "addressline2", "line2"], fake => fake.Address.SecondaryAddress()),
        new(["city", "town"], fake => fake.Address.City()),
        new(["state", "province", "region"], fake => fake.Address.StateAbbreviation()),
        new(["zip", "zipcode", "postalcode", "postcode"], fake => fake.Address.ZipCode()),
        new(["country"], fake => fake.Address.Country()),
        new(["countrycode"], fake => fake.Address.CountryCode()),
        new(["url", "website", "homepage", "link", "uri"], fake => fake.Internet.Url()),
        new(["domain", "domainname", "host", "hostname"], fake => fake.Internet.DomainName()),
        new(["ip", "ipaddress", "ipv4"], fake => fake.Internet.Ipv4()),
        new(["ipv6"], fake => fake.Internet.Ipv6()),
        new(["slug"], fake => fake.Internet.Slug()),
        new(["useragent"], fake => fake.Internet.UserAgent()),
        new(["currency", "currencycode"], fake => fake.Finance.CurrencyCode()),
        new(["iban"], fake => fake.Finance.Iban()),
        new(["accountnumber", "account"], fake => fake.Finance.AccountNumber()),
        new(["routingnumber"], fake => fake.Finance.RoutingNumber()),
        new(["creditcard", "creditcardnumber", "cardnumber"], fake => fake.Finance.CreditCardNumber()),
        new(["color", "colour"], fake => fake.Commerce.Color()),
        new(["sku", "productcode"], fake => fake.Commerce.Sku()),
        new(["product", "productname"], fake => fake.Commerce.ProductName()),
        new(["category"], fake => fake.Commerce.Category()),
        new(["title", "subject", "headline", "caption", "label"], fake => fake.Text.Title()),
        new(
            ["description", "summary", "bio", "about", "body", "content", "text", "message", "notes", "note", "comment", "comments"],
            fake => fake.Text.Paragraph()),
        new(["id", "key", "externalid", "reference", "token"], fake => fake.Random.Guid().ToString()),
        new(["tag", "keyword", "word"], fake => fake.Text.Word()),
        new(["code"], fake => fake.Random.Pattern("???-####")),
        new(["gender", "sex"], fake => fake.Random.Enum<Gender>().ToString()),
    ];

    private static readonly string[] _futureHints = ["expir", "due", "deadline", "scheduled", "end", "future"];

    public static Func<Fake, object>? Find(Type type, string memberName)
    {
        var key = memberName.Replace("_", string.Empty, StringComparison.Ordinal).ToLowerInvariant();
        return Type.GetTypeCode(type) switch
        {
            _ when type.IsEnum => null,
            TypeCode.String => FindString(key),
            TypeCode.Boolean => fake => fake.Random.Bool(),
            TypeCode.Char => fake => fake.Random.Character(RandomSource.UppercaseLetterCharacters),
            TypeCode.SByte => fake => (sbyte)fake.Random.Int(sbyte.MinValue, sbyte.MaxValue),
            TypeCode.Byte => fake => (byte)fake.Random.Int(0, byte.MaxValue),
            TypeCode.Int16 => fake => (short)fake.Random.Int(0, short.MaxValue),
            TypeCode.UInt16 => fake => (ushort)fake.Random.Int(0, ushort.MaxValue),
            TypeCode.Int32 => Map(FindInt(key), value => value),
            TypeCode.UInt32 => Map(FindInt(key), value => (uint)value),
            TypeCode.Int64 => Map(FindInt(key), value => (long)value),
            TypeCode.UInt64 => Map(FindInt(key), value => (ulong)value),
            TypeCode.Single => Map(FindDouble(key), value => (float)value),
            TypeCode.Double => Map(FindDouble(key), value => value),
            TypeCode.Decimal => Map(FindDecimal(key), value => value),
            TypeCode.DateTime => Map(FindDateTime(key), value => value),
            _ when type == typeof(DateTimeOffset) => Map(FindDateTime(key), value => new DateTimeOffset(value)),
            _ when type == typeof(DateOnly) => Map(FindDateTime(key), DateOnly.FromDateTime),
            _ when type == typeof(TimeOnly) => fake => fake.Date.TimeOfDay(),
            _ when type == typeof(TimeSpan) => fake => fake.Date.Duration(),
            _ when type == typeof(Guid) => fake => fake.Random.Guid(),
            _ when type == typeof(Uri) => fake => new Uri(fake.Internet.UrlWithPath()),
            _ when type == typeof(byte[]) => fake => fake.Random.Bytes(fake.Random.Int(8, 32)),
            _ => null,
        };
    }

    private static Func<Fake, object> Map<TSource, TResult>(Func<Fake, TSource> generate, Func<TSource, TResult> convert)
        where TResult : struct =>
        fake => convert(generate(fake));

    private static Func<Fake, string> FindString(string key)
    {
        if (Array.Find(_stringRules, rule => rule.Keys.Contains(key)) is { } exact)
        {
            return exact.Generate;
        }

        if (key.EndsWith(IdSuffix, StringComparison.Ordinal))
        {
            return fake => fake.Random.Guid().ToString();
        }

        var suffixRule = Array.Find(
            _stringRules,
            rule => rule.Keys.Any(ruleKey => ruleKey.Length >= MinimumSuffixKeyLength && key.EndsWith(ruleKey, StringComparison.Ordinal)));
        return suffixRule?.Generate ?? (fake => fake.Text.Word() + fake.Random.Int(1, 999).ToString(CultureInfo.InvariantCulture));
    }

    private static Func<Fake, int> FindInt(string key) => key switch
    {
        "age" => fake => fake.Random.Int(18, 90),
        "year" or "birthyear" => fake => fake.Random.Int(fake.UtcNow.Year - 60, fake.UtcNow.Year),
        "month" => fake => fake.Random.Int(1, 12),
        "day" => fake => fake.Random.Int(1, 28),
        "hour" => fake => fake.Random.Int(0, 23),
        "minute" or "second" => fake => fake.Random.Int(0, 59),
        "port" => fake => fake.Internet.Port(),
        "rating" or "stars" => fake => fake.Random.Int(1, 5),
        "percent" or "percentage" => fake => fake.Random.Int(0, 100),
        _ when key.EndsWith(IdSuffix, StringComparison.Ordinal) => fake => fake.Random.Int(1, 100_000),
        _ when IsCountKey(key) => fake => fake.Random.Int(1, 100),
        _ => fake => fake.Random.Int(1, 10_000),
    };

    private static bool IsCountKey(string key) =>
        key.Contains("count", StringComparison.Ordinal) || key.Contains("quantity", StringComparison.Ordinal) || key == "qty";

    private static Func<Fake, double> FindDouble(string key) => key switch
    {
        "latitude" or "lat" => fake => fake.Address.Latitude(),
        "longitude" or "lng" or "lon" or "long" => fake => fake.Address.Longitude(),
        "rating" => fake => Math.Round(fake.Random.Double(1, 5), 1),
        "percent" or "percentage" => fake => Math.Round(fake.Random.Double(0, 100), 2),
        _ => fake => Math.Round(fake.Random.Double(0, 1000), 4),
    };

    private static Func<Fake, decimal> FindDecimal(string key) => key switch
    {
        "latitude" or "lat" => fake => (decimal)fake.Address.Latitude(),
        "longitude" or "lng" or "lon" => fake => (decimal)fake.Address.Longitude(),
        "rate" or "taxrate" or "discount" => fake => fake.Random.Decimal(0, 1, 4),
        _ => fake => fake.Finance.Amount(1, 1000),
    };

    private static Func<Fake, DateTime> FindDateTime(string key)
    {
        if (key.Contains("birth", StringComparison.Ordinal) || key == "dob")
        {
            return fake => fake.Date.Birthday().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        }

        return Array.Exists(_futureHints, hint => key.Contains(hint, StringComparison.Ordinal))
            ? fake => fake.Date.Future()
            : fake => fake.Date.Past();
    }
}
