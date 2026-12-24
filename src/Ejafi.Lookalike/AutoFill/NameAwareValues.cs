using System.Diagnostics;
using System.Globalization;

namespace Ejafi.Lookalike.AutoFill;

internal static class NameAwareValues
{
    private const string PersonNameKey = "name";

    private static readonly NameRule[] _stringRules =
    [
        new(["email", "emailaddress", "mail"], fake => fake.Internet.Email()),
        new(["firstname", "givenname", "forename"], fake => fake.Name.First()),
        new(["lastname", "surname", "familyname"], fake => fake.Name.Last()),
        new(["middlename"], fake => fake.Name.First()),
        new(
            [
                "fullname", "displayname", PersonNameKey, "contactname", "customername", "personname", "employeename", "ownername",
                "authorname", "recipientname", "sendername",
            ],
            fake => fake.Name.Full()),
        new(["username", "login", "handle", "nickname"], fake => fake.Internet.UserName()),
        new(["password", "passwordhash", "secret"], fake => fake.Internet.Password()),
        new(["jobtitle", "position", "occupation", "role"], fake => fake.Name.JobTitle()),
        new(["company", "companyname", "employer", "organization", "organisation"], fake => fake.Company.Name()),
        new(["department", "departmentname"], fake => fake.Company.Department()),
        new(["phone", "phonenumber", "mobile", "cell", "telephone", "fax"], fake => fake.Phone.Number()),
        new(["street", "streetaddress", "address", "address1", "addressline1", "line1"], fake => fake.Address.StreetAddress()),
        new(["address2", "addressline2", "line2"], fake => fake.Address.SecondaryAddress()),
        new(["city", "cityname", "town"], fake => fake.Address.City()),
        new(["state", "province", "region"], fake => fake.Address.StateAbbreviation()),
        new(["zip", "zipcode", "postalcode", "postcode"], fake => fake.Address.ZipCode()),
        new(["country", "countryname"], fake => fake.Address.Country()),
        new(["countrycode"], fake => fake.Address.CountryCode()),
        new(["url", "website", "homepage", "link", "uri"], fake => fake.Internet.Url()),
        new(["domain", "domainname", "host", "hostname"], fake => fake.Internet.DomainName()),
        new(["ip", "ipaddress", "ipv4"], fake => fake.Internet.Ipv4()),
        new(["ipv6"], fake => fake.Internet.Ipv6()),
        new(["macaddress"], fake => fake.Internet.MacAddress()),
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
        new(["category", "categoryname"], fake => fake.Commerce.Category()),
        new(["title", "subject", "headline", "caption", "label"], fake => fake.Text.Title()),
        new(
            ["description", "summary", "bio", "about", "body", "content", "text", "message", "notes", "note", "comment", "comments"],
            fake => fake.Text.Paragraph()),
        new(["id", "key", "externalid", "reference", "token"], fake => fake.Random.Guid().ToString()),
        new(["tag", "keyword", "word"], fake => fake.Text.Word()),
        new(["code"], fake => fake.Random.Pattern("???-####")),
        new(["gender", "sex"], fake => fake.Random.Enum<Gender>().ToString()),
    ];

    private static readonly IntegerRule[] _integerRules =
    [
        new(["age"], 18, 90),
        new(["year"], fake => new IntegerRange(fake.UtcNow.Year - 60, fake.UtcNow.Year)),
        new(["month"], 1, 12),
        new(["day"], 1, 28),
        new(["hour"], 0, 23),
        new(["minute", "second"], 0, 59),
        new(["port"], 1024, 65535),
        new(["rating", "stars"], 1, 5),
        new(["percent", "percentage"], 0, 100),
        new(["id"], 1, 100_000),
    ];

    private static readonly IntegerRule _countRule = new(["count", "quantity", "qty"], 1, 100);

    private static readonly IntegerRange _allIntegers = new(int.MinValue, int.MaxValue);

    private static readonly IntegerRange _unnamedIntegers = new(1, 10_000);

    private static readonly string[] _futureWords =
        ["expiry", "expires", "expiration", "expire", "due", "deadline", "scheduled", "end", "ends", "future"];

    private static readonly string[] _birthWords = ["birth", "birthday", "birthdate", "dob"];

    public static Func<Fake, object>? Find(Type type, string memberName)
    {
        if (type.IsEnum)
        {
            return null;
        }

        var name = new MemberName(memberName);
        return Type.GetTypeCode(type) switch
        {
            TypeCode.String => FindString(name),
            TypeCode.Boolean => fake => fake.Random.Bool(),
            TypeCode.Char => fake => fake.Random.Character(RandomSource.UppercaseLetterCharacters),
            TypeCode.SByte => Map(FindInteger(name, new(sbyte.MinValue, sbyte.MaxValue)), value => (sbyte)value),
            TypeCode.Byte => Map(FindInteger(name, new(0, byte.MaxValue)), value => (byte)value),
            TypeCode.Int16 => Map(FindInteger(name, new(0, short.MaxValue)), value => (short)value),
            TypeCode.UInt16 => Map(FindInteger(name, new(0, ushort.MaxValue)), value => (ushort)value),
            TypeCode.Int32 => Map(FindInteger(name), value => value),
            TypeCode.UInt32 => Map(FindInteger(name), value => (uint)value),
            TypeCode.Int64 => Map(FindInteger(name), value => (long)value),
            TypeCode.UInt64 => Map(FindInteger(name), value => (ulong)value),
            TypeCode.Single => Map(FindDouble(name.Whole), value => (float)value),
            TypeCode.Double => Map(FindDouble(name.Whole), value => value),
            TypeCode.Decimal => Map(FindDecimal(name.Whole), value => value),
            TypeCode.DateTime => Map(FindDateTime(name), value => value),
            TypeCode.Object or TypeCode.DBNull or TypeCode.Empty => FindWithoutTypeCode(type, name),
            _ => throw new UnreachableException(),
        };
    }

    private static Func<Fake, object>? FindWithoutTypeCode(Type type, MemberName name) =>
        type switch
        {
            _ when type == typeof(DateTimeOffset) => Map(FindDateTime(name), value => new DateTimeOffset(value)),
            _ when type == typeof(DateOnly) => Map(FindDateTime(name), DateOnly.FromDateTime),
            _ when type == typeof(TimeOnly) => fake => fake.Date.TimeOfDay(),
            _ when type == typeof(TimeSpan) => fake => fake.Date.Duration(),
            _ when type == typeof(Guid) => fake => fake.Random.Guid(),
            _ when type == typeof(Uri) => fake => new Uri(fake.Internet.UrlWithPath()),
            _ when type == typeof(byte[]) => fake => fake.Random.Bytes(fake.Random.Int(8, 32)),
            _ => null,
        };

    private static Func<Fake, object> Map<TSource, TResult>(Func<Fake, TSource> generate, Func<TSource, TResult> convert)
        where TResult : struct =>
        fake => convert(generate(fake));

    private static Func<Fake, string> FindString(MemberName name)
    {
        var rule = name.FindLongestEnding(
            ending => ending == PersonNameKey && name.Whole != PersonNameKey
                ? null
                : Array.Find(_stringRules, candidate => candidate.Keys.Contains(ending)));
        return rule?.Generate ?? (fake => fake.Text.Word() + fake.Random.Int(1, 999).ToString(CultureInfo.InvariantCulture));
    }

    private static Func<Fake, int> FindInteger(MemberName name) => FindInteger(name, _allIntegers, _unnamedIntegers);

    private static Func<Fake, int> FindInteger(MemberName name, IntegerRange typeRange) => FindInteger(name, typeRange, typeRange);

    private static Func<Fake, int> FindInteger(MemberName name, IntegerRange typeRange, IntegerRange defaultRange)
    {
        var rule = name.FindLongestEnding(ending => Array.Find(_integerRules, candidate => candidate.Keys.Contains(ending)))
            ?? (name.HasAny(_countRule.Keys) ? _countRule : null);
        return fake =>
        {
            var range = rule?.FindRange(fake) ?? defaultRange;
            return range.FitsIn(typeRange)
                ? fake.Random.Int(range.Min, range.Max)
                : fake.Random.Int(defaultRange.Min, defaultRange.Max);
        };
    }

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

    private static Func<Fake, DateTime> FindDateTime(MemberName name)
    {
        if (name.HasAny(_birthWords))
        {
            return fake => fake.Date.Birthday().ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        }

        return name.HasAny(_futureWords) ? fake => fake.Date.Future() : fake => fake.Date.Past();
    }
}
