using System.Globalization;

namespace Ejafi.Lookalike.AutoFill;

internal static class NameAwareValues
{
    private const int MinimumSuffixKeyLength = 4;
    private const string IdSuffix = "id";

    private static readonly NameRule[] _stringRules =
    [
        new(["email", "emailaddress", "mail"], generator => generator.Internet.Email()),
        new(["firstname", "givenname", "forename"], generator => generator.Name.First()),
        new(["lastname", "surname", "familyname"], generator => generator.Name.Last()),
        new(["middlename"], generator => generator.Name.First()),
        new(["fullname", "displayname", "name", "contactname", "customername"], generator => generator.Name.Full()),
        new(["username", "login", "handle", "nickname"], generator => generator.Internet.UserName()),
        new(["password", "passwordhash", "secret"], generator => generator.Internet.Password()),
        new(["jobtitle", "position", "occupation", "role"], generator => generator.Name.JobTitle()),
        new(["company", "companyname", "employer", "organization", "organisation"], generator => generator.Company.Name()),
        new(["department"], generator => generator.Company.Department()),
        new(["phone", "phonenumber", "mobile", "cell", "telephone", "fax"], generator => generator.Phone.Number()),
        new(["street", "streetaddress", "address", "address1", "addressline1", "line1"], generator => generator.Address.StreetAddress()),
        new(["address2", "addressline2", "line2"], generator => generator.Address.SecondaryAddress()),
        new(["city", "town"], generator => generator.Address.City()),
        new(["state", "province", "region"], generator => generator.Address.StateAbbreviation()),
        new(["zip", "zipcode", "postalcode", "postcode"], generator => generator.Address.ZipCode()),
        new(["country"], generator => generator.Address.Country()),
        new(["countrycode"], generator => generator.Address.CountryCode()),
        new(["url", "website", "homepage", "link", "uri"], generator => generator.Internet.Url()),
        new(["domain", "domainname", "host", "hostname"], generator => generator.Internet.DomainName()),
        new(["ip", "ipaddress", "ipv4"], generator => generator.Internet.Ipv4()),
        new(["ipv6"], generator => generator.Internet.Ipv6()),
        new(["slug"], generator => generator.Internet.Slug()),
        new(["useragent"], generator => generator.Internet.UserAgent()),
        new(["currency", "currencycode"], generator => generator.Finance.CurrencyCode()),
        new(["iban", "accountnumber", "account"], generator => generator.Finance.AccountNumber()),
        new(["routingnumber"], generator => generator.Finance.RoutingNumber()),
        new(["creditcard", "creditcardnumber", "cardnumber"], generator => generator.Finance.CreditCardNumber()),
        new(["color", "colour"], generator => generator.Commerce.Color()),
        new(["sku", "productcode"], generator => generator.Commerce.Sku()),
        new(["product", "productname"], generator => generator.Commerce.ProductName()),
        new(["category"], generator => generator.Commerce.Category()),
        new(["title", "subject", "headline", "caption", "label"], generator => generator.Text.Title()),
        new(
            ["description", "summary", "bio", "about", "body", "content", "text", "message", "notes", "note", "comment", "comments"],
            generator => generator.Text.Paragraph()),
        new(["id", "key", "externalid", "reference", "token"], generator => generator.Random.Guid().ToString()),
        new(["tag", "keyword", "word"], generator => generator.Text.Word()),
        new(["code"], generator => generator.Random.Pattern("???-####")),
        new(["gender", "sex"], generator => generator.Random.Enum<Gender>().ToString()),
    ];

    private static readonly string[] _futureHints = ["expir", "due", "deadline", "scheduled", "end", "future"];

    public static Func<Generator, object>? Find(Type type, string memberName)
    {
        var key = memberName.Replace("_", string.Empty, StringComparison.Ordinal).ToLowerInvariant();
        return Type.GetTypeCode(type) switch
        {
            _ when type.IsEnum => null,
            TypeCode.String => FindString(key),
            TypeCode.Boolean => generator => generator.Random.Bool(),
            TypeCode.Char => generator => generator.Random.Character(RandomSource.UppercaseLetterCharacters),
            TypeCode.SByte => generator => (sbyte)generator.Random.Int(sbyte.MinValue, sbyte.MaxValue),
            TypeCode.Byte => generator => (byte)generator.Random.Int(0, byte.MaxValue),
            TypeCode.Int16 => generator => (short)generator.Random.Int(0, short.MaxValue),
            TypeCode.UInt16 => generator => (ushort)generator.Random.Int(0, ushort.MaxValue),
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
            _ when type == typeof(TimeOnly) => generator => generator.Date.TimeOfDay(),
            _ when type == typeof(TimeSpan) => generator => generator.Date.Duration(),
            _ when type == typeof(Guid) => generator => generator.Random.Guid(),
            _ when type == typeof(Uri) => generator => new Uri(generator.Internet.UrlWithPath()),
            _ when type == typeof(byte[]) => generator => generator.Random.Bytes(generator.Random.Int(8, 32)),
            _ => null,
        };
    }

    private static Func<Generator, object> Map<TSource, TResult>(Func<Generator, TSource> generate, Func<TSource, TResult> convert)
        where TResult : struct =>
        generator => convert(generate(generator));

    private static Func<Generator, string> FindString(string key)
    {
        if (Array.Find(_stringRules, rule => rule.Keys.Contains(key)) is { } exact)
        {
            return exact.Generate;
        }

        if (key.EndsWith(IdSuffix, StringComparison.Ordinal))
        {
            return generator => generator.Random.Guid().ToString();
        }

        var suffixRule = Array.Find(
            _stringRules,
            rule => rule.Keys.Any(ruleKey => ruleKey.Length >= MinimumSuffixKeyLength && key.EndsWith(ruleKey, StringComparison.Ordinal)));
        return suffixRule?.Generate ?? (generator => generator.Text.Word() + generator.Random.Int(1, 999).ToString(CultureInfo.InvariantCulture));
    }

    private static Func<Generator, int> FindInt(string key) => key switch
    {
        "age" => generator => generator.Random.Int(18, 90),
        "year" or "birthyear" => generator => generator.Random.Int(generator.UtcNow.Year - 60, generator.UtcNow.Year),
        "month" => generator => generator.Random.Int(1, 12),
        "day" => generator => generator.Random.Int(1, 28),
        "hour" => generator => generator.Random.Int(0, 23),
        "minute" or "second" => generator => generator.Random.Int(0, 59),
        "port" => generator => generator.Internet.Port(),
        "rating" or "stars" => generator => generator.Random.Int(1, 5),
        "percent" or "percentage" => generator => generator.Random.Int(0, 100),
        _ when key.EndsWith(IdSuffix, StringComparison.Ordinal) => generator => generator.Random.Int(1, 100_000),
        _ when IsCountKey(key) => generator => generator.Random.Int(1, 100),
        _ => generator => generator.Random.Int(1, 10_000),
    };

    private static bool IsCountKey(string key) =>
        key.Contains("count", StringComparison.Ordinal) || key.Contains("quantity", StringComparison.Ordinal) || key == "qty";

    private static Func<Generator, double> FindDouble(string key) => key switch
    {
        "latitude" or "lat" => generator => generator.Address.Latitude(),
        "longitude" or "lng" or "lon" or "long" => generator => generator.Address.Longitude(),
        "rating" => generator => Math.Round(generator.Random.Double(1, 5), 1),
        "percent" or "percentage" => generator => Math.Round(generator.Random.Double(0, 100), 2),
        _ => generator => Math.Round(generator.Random.Double(0, 1000), 4),
    };

    private static Func<Generator, decimal> FindDecimal(string key) => key switch
    {
        "latitude" or "lat" => generator => (decimal)generator.Address.Latitude(),
        "longitude" or "lng" or "lon" => generator => (decimal)generator.Address.Longitude(),
        "rate" or "taxrate" or "discount" => generator => generator.Random.Decimal(0, 1, 4),
        _ => generator => generator.Finance.Amount(1, 1000),
    };

    private static Func<Generator, DateTime> FindDateTime(string key)
    {
        if (key.Contains("birth", StringComparison.Ordinal) || key == "dob")
        {
            return generator => generator.Date.Birthday().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        }

        return Array.Exists(_futureHints, hint => key.Contains(hint, StringComparison.Ordinal))
            ? generator => generator.Date.Future()
            : generator => generator.Date.Past();
    }
}
