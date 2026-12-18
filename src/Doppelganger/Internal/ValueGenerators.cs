using System.Globalization;

namespace Doppelganger.Internal;

/// <summary>
/// Name-aware generators for simple types. The member name (lowercased, underscores removed)
/// picks a realistic value: <c>Email</c> gets an address, <c>Age</c> an age, and so on.
/// </summary>
internal static class ValueGenerators
{
    private static readonly (string[] Keys, Func<Doppel, string> Generate)[] StringRules =
    [
        (["email", "emailaddress", "mail"], d => d.Internet.Email()),
        (["firstname", "givenname", "forename"], d => d.Name.First()),
        (["lastname", "surname", "familyname"], d => d.Name.Last()),
        (["middlename"], d => d.Name.First()),
        (["fullname", "displayname", "name", "contactname", "customername"], d => d.Name.Full()),
        (["username", "login", "handle", "nickname"], d => d.Internet.UserName()),
        (["password", "passwordhash", "secret"], d => d.Internet.Password()),
        (["jobtitle", "position", "occupation", "role"], d => d.Name.JobTitle()),
        (["company", "companyname", "employer", "organization", "organisation"], d => d.Company.Name()),
        (["department"], d => d.Company.Department()),
        (["phone", "phonenumber", "mobile", "cell", "telephone", "fax"], d => d.Phone.Number()),
        (["street", "streetaddress", "address", "address1", "addressline1", "line1"], d => d.Address.StreetAddress()),
        (["address2", "addressline2", "line2"], d => d.Address.SecondaryAddress()),
        (["city", "town"], d => d.Address.City()),
        (["state", "province", "region"], d => d.Address.StateAbbreviation()),
        (["zip", "zipcode", "postalcode", "postcode"], d => d.Address.ZipCode()),
        (["country"], d => d.Address.Country()),
        (["countrycode"], d => d.Address.CountryCode()),
        (["url", "website", "homepage", "link", "uri"], d => d.Internet.Url()),
        (["domain", "domainname", "host", "hostname"], d => d.Internet.DomainName()),
        (["ip", "ipaddress", "ipv4"], d => d.Internet.Ipv4()),
        (["ipv6"], d => d.Internet.Ipv6()),
        (["slug"], d => d.Internet.Slug()),
        (["useragent"], d => d.Internet.UserAgent()),
        (["currency", "currencycode"], d => d.Finance.CurrencyCode()),
        (["iban", "accountnumber", "account"], d => d.Finance.AccountNumber()),
        (["routingnumber"], d => d.Finance.RoutingNumber()),
        (["creditcard", "creditcardnumber", "cardnumber"], d => d.Finance.CreditCardNumber()),
        (["color", "colour"], d => d.Commerce.Color()),
        (["sku", "productcode"], d => d.Commerce.Sku()),
        (["product", "productname"], d => d.Commerce.ProductName()),
        (["category"], d => d.Commerce.Category()),
        (["title", "subject", "headline", "caption", "label"], d => d.Lorem.Sentence(d.Random.Int(2, 5)).TrimEnd('.')),
        (["description", "summary", "bio", "about", "body", "content", "text", "message", "notes", "note", "comment", "comments"],
            d => d.Lorem.Paragraph()),
        (["id", "key", "externalid", "reference", "token"], d => d.Random.Guid().ToString()),
        (["tag", "keyword", "word"], d => d.Lorem.Word()),
        (["code"], d => d.Random.Replace("???-####")),
        (["gender", "sex"], d => d.Random.Enum<Gender>().ToString()),
    ];

    private static readonly Dictionary<string, Func<Doppel, string>> StringLookup = BuildLookup();

    public static bool TryCreate(Type type, string key, Doppel d, out object? value)
    {
        var r = d.Random;
        value = type switch
        {
            _ when type == typeof(string) => MakeString(key, d),
            _ when type == typeof(bool) => r.Bool(),
            _ when type == typeof(int) => MakeInt(key, d),
            _ when type == typeof(long) => (long)MakeInt(key, d),
            _ when type == typeof(short) => (short)r.Int(0, short.MaxValue),
            _ when type == typeof(byte) => (byte)r.Int(0, byte.MaxValue),
            _ when type == typeof(sbyte) => (sbyte)r.Int(sbyte.MinValue, sbyte.MaxValue),
            _ when type == typeof(ushort) => (ushort)r.Int(0, ushort.MaxValue),
            _ when type == typeof(uint) => (uint)MakeInt(key, d),
            _ when type == typeof(ulong) => (ulong)MakeInt(key, d),
            _ when type == typeof(double) => MakeDouble(key, d),
            _ when type == typeof(float) => (float)MakeDouble(key, d),
            _ when type == typeof(decimal) => MakeDecimal(key, d),
            _ when type == typeof(char) => r.Letters(1)[0],
            _ when type == typeof(DateTime) => MakeDateTime(key, d),
            _ when type == typeof(DateTimeOffset) => new DateTimeOffset(DateTime.SpecifyKind(MakeDateTime(key, d), DateTimeKind.Utc)),
            _ when type == typeof(DateOnly) => MakeDateOnly(key, d),
            _ when type == typeof(TimeOnly) => d.Date.TimeOfDay(),
            _ when type == typeof(TimeSpan) => d.Date.Duration(),
            _ when type == typeof(Guid) => r.Guid(),
            _ when type == typeof(Uri) => new Uri(d.Internet.UrlWithPath()),
            _ when type == typeof(byte[]) => r.Bytes(r.Int(8, 32)),
            _ => NoValue,
        };

        if (ReferenceEquals(value, NoValue))
        {
            value = null;
            return false;
        }

        return true;
    }

    private static readonly object NoValue = new();

    private static string MakeString(string key, Doppel d)
    {
        if (key.Length > 0)
        {
            if (StringLookup.TryGetValue(key, out var exact))
            {
                return exact(d);
            }

            if (key.EndsWith("id", StringComparison.Ordinal) && key.Length > 2)
            {
                return d.Random.Guid().ToString();
            }

            // Fall back to suffix matching so "BillingEmail" or "HomePhone" still work.
            foreach (var (keys, generate) in StringRules)
            {
                if (keys.Any(k => k.Length > 3 && key.EndsWith(k, StringComparison.Ordinal)))
                {
                    return generate(d);
                }
            }
        }

        return d.Lorem.Word() + d.Random.Int(1, 999).ToString(CultureInfo.InvariantCulture);
    }

    private static int MakeInt(string key, Doppel d) => key switch
    {
        "age" => d.Random.Int(18, 90),
        "year" or "birthyear" => d.Random.Int(d.ReferenceDate.Year - 60, d.ReferenceDate.Year),
        "month" => d.Random.Int(1, 12),
        "day" => d.Random.Int(1, 28),
        "hour" => d.Random.Int(0, 23),
        "minute" or "second" => d.Random.Int(0, 59),
        "port" => d.Internet.Port(),
        "rating" or "stars" => d.Random.Int(1, 5),
        "percent" or "percentage" => d.Random.Int(0, 100),
        _ when key.EndsWith("id", StringComparison.Ordinal) => d.Random.Int(1, 100_000),
        _ when key.Contains("count", StringComparison.Ordinal) || key.Contains("quantity", StringComparison.Ordinal) ||
               key == "qty" => d.Random.Int(1, 100),
        _ => d.Random.Int(1, 10_000),
    };

    private static double MakeDouble(string key, Doppel d) => key switch
    {
        "latitude" or "lat" => d.Address.Latitude(),
        "longitude" or "lng" or "lon" or "long" => d.Address.Longitude(),
        "rating" => Math.Round(d.Random.Double(1, 5), 1),
        "percent" or "percentage" => Math.Round(d.Random.Double(0, 100), 2),
        _ => Math.Round(d.Random.Double(0, 1000), 4),
    };

    private static decimal MakeDecimal(string key, Doppel d) => key switch
    {
        "latitude" or "lat" => (decimal)d.Address.Latitude(),
        "longitude" or "lng" or "lon" => (decimal)d.Address.Longitude(),
        "rate" or "taxrate" or "discount" => d.Random.Decimal(0, 1, 4),
        _ => d.Finance.Amount(1, 1000),
    };

    private static DateTime MakeDateTime(string key, Doppel d)
    {
        if (key.Contains("birth", StringComparison.Ordinal) || key == "dob")
        {
            return d.Date.Birthday().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        }

        if (key.Contains("expir", StringComparison.Ordinal) || key.Contains("due", StringComparison.Ordinal) ||
            key.Contains("deadline", StringComparison.Ordinal) || key.Contains("scheduled", StringComparison.Ordinal) ||
            key.Contains("end", StringComparison.Ordinal) || key.Contains("future", StringComparison.Ordinal))
        {
            return d.Date.Future();
        }

        return d.Date.Past();
    }

    private static DateOnly MakeDateOnly(string key, Doppel d) =>
        key.Contains("birth", StringComparison.Ordinal) || key == "dob"
            ? d.Date.Birthday()
            : DateOnly.FromDateTime(MakeDateTime(key, d));

    private static Dictionary<string, Func<Doppel, string>> BuildLookup()
    {
        var lookup = new Dictionary<string, Func<Doppel, string>>(StringComparer.Ordinal);
        foreach (var (keys, generate) in StringRules)
        {
            foreach (var key in keys)
            {
                lookup.TryAdd(key, generate);
            }
        }

        return lookup;
    }
}
