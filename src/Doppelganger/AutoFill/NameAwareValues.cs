using System.Globalization;

namespace Doppelganger.AutoFill;

internal static class NameAwareValues
{
    private const int MinimumSuffixKeyLength = 4;
    private const string IdSuffix = "id";

    private static readonly NameRule[] _stringRules =
    [
        new(["email", "emailaddress", "mail"], doppel => doppel.Internet.Email()),
        new(["firstname", "givenname", "forename"], doppel => doppel.Name.First()),
        new(["lastname", "surname", "familyname"], doppel => doppel.Name.Last()),
        new(["middlename"], doppel => doppel.Name.First()),
        new(["fullname", "displayname", "name", "contactname", "customername"], doppel => doppel.Name.Full()),
        new(["username", "login", "handle", "nickname"], doppel => doppel.Internet.UserName()),
        new(["password", "passwordhash", "secret"], doppel => doppel.Internet.Password()),
        new(["jobtitle", "position", "occupation", "role"], doppel => doppel.Name.JobTitle()),
        new(["company", "companyname", "employer", "organization", "organisation"], doppel => doppel.Company.Name()),
        new(["department"], doppel => doppel.Company.Department()),
        new(["phone", "phonenumber", "mobile", "cell", "telephone", "fax"], doppel => doppel.Phone.Number()),
        new(["street", "streetaddress", "address", "address1", "addressline1", "line1"], doppel => doppel.Address.StreetAddress()),
        new(["address2", "addressline2", "line2"], doppel => doppel.Address.SecondaryAddress()),
        new(["city", "town"], doppel => doppel.Address.City()),
        new(["state", "province", "region"], doppel => doppel.Address.StateAbbreviation()),
        new(["zip", "zipcode", "postalcode", "postcode"], doppel => doppel.Address.ZipCode()),
        new(["country"], doppel => doppel.Address.Country()),
        new(["countrycode"], doppel => doppel.Address.CountryCode()),
        new(["url", "website", "homepage", "link", "uri"], doppel => doppel.Internet.Url()),
        new(["domain", "domainname", "host", "hostname"], doppel => doppel.Internet.DomainName()),
        new(["ip", "ipaddress", "ipv4"], doppel => doppel.Internet.Ipv4()),
        new(["ipv6"], doppel => doppel.Internet.Ipv6()),
        new(["slug"], doppel => doppel.Internet.Slug()),
        new(["useragent"], doppel => doppel.Internet.UserAgent()),
        new(["currency", "currencycode"], doppel => doppel.Finance.CurrencyCode()),
        new(["iban", "accountnumber", "account"], doppel => doppel.Finance.AccountNumber()),
        new(["routingnumber"], doppel => doppel.Finance.RoutingNumber()),
        new(["creditcard", "creditcardnumber", "cardnumber"], doppel => doppel.Finance.CreditCardNumber()),
        new(["color", "colour"], doppel => doppel.Commerce.Color()),
        new(["sku", "productcode"], doppel => doppel.Commerce.Sku()),
        new(["product", "productname"], doppel => doppel.Commerce.ProductName()),
        new(["category"], doppel => doppel.Commerce.Category()),
        new(["title", "subject", "headline", "caption", "label"], doppel => doppel.Text.Title()),
        new(
            ["description", "summary", "bio", "about", "body", "content", "text", "message", "notes", "note", "comment", "comments"],
            doppel => doppel.Text.Paragraph()),
        new(["id", "key", "externalid", "reference", "token"], doppel => doppel.Random.Guid().ToString()),
        new(["tag", "keyword", "word"], doppel => doppel.Text.Word()),
        new(["code"], doppel => doppel.Random.Pattern("???-####")),
        new(["gender", "sex"], doppel => doppel.Random.Enum<Gender>().ToString()),
    ];

    private static readonly string[] _futureHints = ["expir", "due", "deadline", "scheduled", "end", "future"];

    public static Func<Doppel, object>? Find(Type type, string memberName)
    {
        var key = memberName.Replace("_", string.Empty, StringComparison.Ordinal).ToLowerInvariant();
        return Type.GetTypeCode(type) switch
        {
            _ when type.IsEnum => null,
            TypeCode.String => FindString(key),
            TypeCode.Boolean => doppel => doppel.Random.Bool(),
            TypeCode.Char => doppel => doppel.Random.Character(RandomSource.UppercaseLetterCharacters),
            TypeCode.SByte => doppel => (sbyte)doppel.Random.Int(sbyte.MinValue, sbyte.MaxValue),
            TypeCode.Byte => doppel => (byte)doppel.Random.Int(0, byte.MaxValue),
            TypeCode.Int16 => doppel => (short)doppel.Random.Int(0, short.MaxValue),
            TypeCode.UInt16 => doppel => (ushort)doppel.Random.Int(0, ushort.MaxValue),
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
            _ when type == typeof(TimeOnly) => doppel => doppel.Date.TimeOfDay(),
            _ when type == typeof(TimeSpan) => doppel => doppel.Date.Duration(),
            _ when type == typeof(Guid) => doppel => doppel.Random.Guid(),
            _ when type == typeof(Uri) => doppel => new Uri(doppel.Internet.UrlWithPath()),
            _ when type == typeof(byte[]) => doppel => doppel.Random.Bytes(doppel.Random.Int(8, 32)),
            _ => null,
        };
    }

    private static Func<Doppel, object> Map<TSource, TResult>(Func<Doppel, TSource> generate, Func<TSource, TResult> convert)
        where TResult : struct =>
        doppel => convert(generate(doppel));

    private static Func<Doppel, string> FindString(string key)
    {
        if (Array.Find(_stringRules, rule => rule.Keys.Contains(key)) is { } exact)
        {
            return exact.Generate;
        }

        if (key.EndsWith(IdSuffix, StringComparison.Ordinal))
        {
            return doppel => doppel.Random.Guid().ToString();
        }

        var suffixRule = Array.Find(
            _stringRules,
            rule => rule.Keys.Any(ruleKey => ruleKey.Length >= MinimumSuffixKeyLength && key.EndsWith(ruleKey, StringComparison.Ordinal)));
        return suffixRule?.Generate ?? (doppel => doppel.Text.Word() + doppel.Random.Int(1, 999).ToString(CultureInfo.InvariantCulture));
    }

    private static Func<Doppel, int> FindInt(string key) => key switch
    {
        "age" => doppel => doppel.Random.Int(18, 90),
        "year" or "birthyear" => doppel => doppel.Random.Int(doppel.UtcNow.Year - 60, doppel.UtcNow.Year),
        "month" => doppel => doppel.Random.Int(1, 12),
        "day" => doppel => doppel.Random.Int(1, 28),
        "hour" => doppel => doppel.Random.Int(0, 23),
        "minute" or "second" => doppel => doppel.Random.Int(0, 59),
        "port" => doppel => doppel.Internet.Port(),
        "rating" or "stars" => doppel => doppel.Random.Int(1, 5),
        "percent" or "percentage" => doppel => doppel.Random.Int(0, 100),
        _ when key.EndsWith(IdSuffix, StringComparison.Ordinal) => doppel => doppel.Random.Int(1, 100_000),
        _ when IsCountKey(key) => doppel => doppel.Random.Int(1, 100),
        _ => doppel => doppel.Random.Int(1, 10_000),
    };

    private static bool IsCountKey(string key) =>
        key.Contains("count", StringComparison.Ordinal) || key.Contains("quantity", StringComparison.Ordinal) || key == "qty";

    private static Func<Doppel, double> FindDouble(string key) => key switch
    {
        "latitude" or "lat" => doppel => doppel.Address.Latitude(),
        "longitude" or "lng" or "lon" or "long" => doppel => doppel.Address.Longitude(),
        "rating" => doppel => Math.Round(doppel.Random.Double(1, 5), 1),
        "percent" or "percentage" => doppel => Math.Round(doppel.Random.Double(0, 100), 2),
        _ => doppel => Math.Round(doppel.Random.Double(0, 1000), 4),
    };

    private static Func<Doppel, decimal> FindDecimal(string key) => key switch
    {
        "latitude" or "lat" => doppel => (decimal)doppel.Address.Latitude(),
        "longitude" or "lng" or "lon" => doppel => (decimal)doppel.Address.Longitude(),
        "rate" or "taxrate" or "discount" => doppel => doppel.Random.Decimal(0, 1, 4),
        _ => doppel => doppel.Finance.Amount(1, 1000),
    };

    private static Func<Doppel, DateTime> FindDateTime(string key)
    {
        if (key.Contains("birth", StringComparison.Ordinal) || key == "dob")
        {
            return doppel => doppel.Date.Birthday().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        }

        return Array.Exists(_futureHints, hint => key.Contains(hint, StringComparison.Ordinal))
            ? doppel => doppel.Date.Future()
            : doppel => doppel.Date.Past();
    }
}
