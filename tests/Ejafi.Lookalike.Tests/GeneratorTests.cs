using System.Globalization;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Time.Testing;
using System.Net.Sockets;
using Ejafi.Lookalike.Generators;

namespace Ejafi.Lookalike.Tests;

public sealed class GeneratorTests
{
    private const int SampleSize = 200;
    private const int LeapDaySampleSize = 5000;
    private const int MinimumPasswordLength = 4;
    private const int TextLength = 12;

    private readonly TestInputs _inputs;
    private readonly Fake _fake;

    public GeneratorTests(ITestOutputHelper output)
    {
        _inputs = new TestInputs(output);
        _fake = new Fake(Reference.CreateClock(), _inputs.SubjectSeed);
    }

    [Fact]
    public void Email_UsesReservedDomain_ByDefault()
    {
        var emails = Samples.Draw(SampleSize, () => _fake.Internet.Email());

        emails.Should().AllSatisfy(email => new MailAddress(email).Host.Should().BeOneOf(ReservedDomains.All));
    }

    [Fact]
    public void Email_StripsAccentsAndPunctuation_WhenNamesAreGiven()
    {
        var email = _fake.Internet.Email("José", "O'Brien");

        email.Should().MatchRegex(@"^(jose[._]obrien|jobrien\d+|jose\d+)@example\.(com|net|org)$");
    }

    [Fact]
    public void Ipv4_ReturnsParsableAddress_ByDefault()
    {
        var address = IPAddress.Parse(_fake.Internet.Ipv4());

        address.AddressFamily.Should().Be(AddressFamily.InterNetwork);
    }

    [Fact]
    public void Ipv6_ReturnsParsableAddress_ByDefault()
    {
        var address = IPAddress.Parse(_fake.Internet.Ipv6());

        address.AddressFamily.Should().Be(AddressFamily.InterNetworkV6);
    }

    [Fact]
    public void MacAddress_ReturnsSixHexPairs_ByDefault()
    {
        var address = _fake.Internet.MacAddress();

        address.Should().MatchRegex("^([0-9a-f]{2}:){5}[0-9a-f]{2}$");
    }

    [Fact]
    public void UrlWithPath_ReturnsHttpsUrl_ByDefault()
    {
        var url = new Uri(_fake.Internet.UrlWithPath(), UriKind.Absolute);

        url.Scheme.Should().Be(Uri.UriSchemeHttps);
    }

    [Fact]
    public void Url_UsesReservedDomain_ByDefault()
    {
        var urls = Samples.Draw(SampleSize, () => _fake.Internet.Url());

        urls.Should().AllSatisfy(url => string.Join('.', new Uri(url).Host.Split('.')[^2..]).Should().BeOneOf(ReservedDomains.All));
    }

    [Fact]
    public void Password_HasRequestedLength_WhenLengthIsGiven()
    {
        var password = _fake.Internet.Password(8);

        password.Should().HaveLength(8);
    }

    [Fact]
    public void Password_ContainsEveryCharacterClass_ByDefault()
    {
        var passwords = Samples.Draw(SampleSize, () => _fake.Internet.Password(MinimumPasswordLength));

        passwords.Should().AllSatisfy(password => password.Should().MatchRegex("^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9]).+$"));
    }

    [Fact]
    public void Number_UsesFictional555Range_ByDefault()
    {
        var numbers = Samples.Draw(SampleSize, () => _fake.Phone.Number());

        numbers.Should().AllSatisfy(number => number.Should().MatchRegex(Patterns.FictionalPhone));
    }

    [Fact]
    public void E164_UsesFictional555Range_ByDefault()
    {
        var numbers = Samples.Draw(SampleSize, () => _fake.Phone.E164());

        numbers.Should().AllSatisfy(number => number.Should().MatchRegex(@"^\+1[2-9]\d{2}55501\d{2}$"));
    }

    [Fact]
    public void First_DrawsFromSeparateLists_WhenGenderIsGiven()
    {
        var female = Samples.Draw(SampleSize, () => _fake.Name.First(Gender.Female));
        var male = Samples.Draw(SampleSize, () => _fake.Name.First(Gender.Male));

        female.Should().NotIntersectWith(male);
    }

    [Fact]
    public void Past_StaysWithinYears_WhenYearsAreGiven()
    {
        var dates = Samples.Draw(SampleSize, () => _fake.Date.Past(2));

        dates.Should().AllSatisfy(date => date.Should().BeOnOrAfter(new DateTime(2023, 6, 14, 12, 0, 0, DateTimeKind.Utc)).And.BeOnOrBefore(Reference.Date));
    }

    [Fact]
    public void Future_StaysWithinOneYear_ByDefault()
    {
        var dates = Samples.Draw(SampleSize, () => _fake.Date.Future());

        dates.Should().AllSatisfy(date => date.Should().BeOnOrAfter(Reference.Date).And.BeOnOrBefore(new DateTime(2026, 6, 15, 6, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Recent_StaysWithinDays_WhenDaysAreGiven()
    {
        var dates = Samples.Draw(SampleSize, () => _fake.Date.Recent(3));

        dates.Should().AllSatisfy(date => date.Should().BeOnOrAfter(new DateTime(2025, 6, 12, 0, 0, 0, DateTimeKind.Utc)).And.BeOnOrBefore(Reference.Date));
    }

    [Fact]
    public void Soon_StaysWithinDays_WhenDaysAreGiven()
    {
        var dates = Samples.Draw(SampleSize, () => _fake.Date.Soon(3));

        dates.Should().AllSatisfy(date => date.Should().BeOnOrAfter(Reference.Date).And.BeOnOrBefore(new DateTime(2025, 6, 18, 0, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Birthday_MatchesAgeRange_WhenAgesAreGiven()
    {
        var birthdays = Samples.Draw(SampleSize, () => _fake.Date.Birthday(21, 30));

        birthdays.Should().AllSatisfy(birthday => birthday.Should().BeOnOrAfter(new DateOnly(1994, 6, 16)).And.BeOnOrBefore(new DateOnly(2004, 6, 15)));
    }

    [Fact]
    public void Birthday_ExcludesLeapDayOlderThanMaxAge_WhenReferenceIsFebruary28()
    {
        var fake = new Fake(new FakeTimeProvider(new DateTimeOffset(2027, 2, 28, 0, 0, 0, TimeSpan.Zero)), _inputs.SubjectSeed);

        var birthdays = Samples.Draw(LeapDaySampleSize, () => fake.Date.Birthday(18, 18));

        birthdays.Should().AllSatisfy(birthday => birthday.Should().BeOnOrAfter(new DateOnly(2008, 3, 1)).And.BeOnOrBefore(new DateOnly(2009, 2, 28)));
    }

    [Fact]
    public void Past_ReturnsUtc_ByDefault()
    {
        var date = _fake.Date.Past();

        date.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public void Past_ReturnsWholeSeconds_ByDefault()
    {
        var dates = Samples.Draw(SampleSize, () => _fake.Date.Past());

        dates.Should().AllSatisfy(date => (date.Ticks % TimeSpan.TicksPerSecond).Should().Be(0));
    }

    [Fact]
    public void Future_ReturnsWholeSeconds_WhenFromHasFraction()
    {
        var from = new DateTime(2025, 6, 15, 8, 30, 0, 250, DateTimeKind.Utc);

        var dates = Samples.Draw(SampleSize, () => _fake.Date.Future(1, from));

        dates.Should().AllSatisfy(date => (date.Ticks % TimeSpan.TicksPerSecond).Should().Be(0));
    }

    [Fact]
    public void Future_Throws_WhenFromIsLocal()
    {
        var from = new DateTime(2025, 6, 15, 0, 0, 0, DateTimeKind.Local);

        var act = () => _fake.Date.Future(1, from);

        act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("from");
    }

    [Fact]
    public void TimeOfDay_ReturnsWholeSeconds_ByDefault()
    {
        var times = Samples.Draw(SampleSize, () => _fake.Date.TimeOfDay());

        times.Should().AllSatisfy(time => (time.Ticks % TimeSpan.TicksPerSecond).Should().Be(0));
    }

    [Fact]
    public void Duration_ReturnsWholeSeconds_ByDefault()
    {
        var durations = Samples.Draw(SampleSize, () => _fake.Date.Duration());

        durations.Should().AllSatisfy(duration => (duration.Ticks % TimeSpan.TicksPerSecond).Should().Be(0));
    }

    [Fact]
    public void Duration_ReturnsFractionsOfSecond_WhenMaxIsUnderOneSecond()
    {
        var durations = Samples.Draw(SampleSize, () => _fake.Date.Duration(TimeSpan.FromMilliseconds(500)));

        durations.Max().Should().BePositive();
    }

    [Fact]
    public void Duration_StaysWithinMax_WhenMaxIsUnderOneSecond()
    {
        var durations = Samples.Draw(SampleSize, () => _fake.Date.Duration(TimeSpan.FromMilliseconds(500)));

        durations.Should().AllSatisfy(duration => duration.Should().BeGreaterThanOrEqualTo(TimeSpan.Zero).And.BeLessThanOrEqualTo(TimeSpan.FromMilliseconds(500)));
    }

    [Fact]
    public void Between_ReturnsUtc_WhenBoundsAreUnspecified()
    {
        var date = _fake.Date.Between(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31));

        date.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public void Between_Throws_WhenEndIsLocal()
    {
        var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Local);

        var act = () => _fake.Date.Between(start, end);

        act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("end");
    }

    [Fact]
    public void Between_ReturnsWholeSeconds_WhenBoundsHaveFractions()
    {
        var start = new DateTime(2025, 1, 1, 0, 0, 0, 250, DateTimeKind.Utc);
        var end = new DateTime(2025, 1, 1, 0, 0, 10, 750, DateTimeKind.Utc);

        var dates = Samples.Draw(SampleSize, () => _fake.Date.Between(start, end));

        dates.Should().AllSatisfy(date => date.Should().BeOnOrAfter(new DateTime(2025, 1, 1, 0, 0, 1, DateTimeKind.Utc)).And.BeOnOrBefore(new DateTime(2025, 1, 1, 0, 0, 10, DateTimeKind.Utc)));
    }

    [Fact]
    public void Between_StaysWithinBounds_WhenRangeIsUnderOneSecond()
    {
        var start = new DateTime(2025, 1, 1, 0, 0, 0, 250, DateTimeKind.Utc);
        var end = new DateTime(2025, 1, 1, 0, 0, 0, 750, DateTimeKind.Utc);

        var dates = Samples.Draw(SampleSize, () => _fake.Date.Between(start, end));

        dates.Should().AllSatisfy(date => date.Should().BeOnOrAfter(start).And.BeOnOrBefore(end));
    }

    [Fact]
    public void Between_ReturnsBound_WhenStartEqualsEnd()
    {
        var day = _inputs.DrawDay(Reference.Day.AddYears(-1), Reference.Day);

        var result = _fake.Date.Between(day, day);

        result.Should().Be(day);
    }

    [Fact]
    public void Between_Throws_WhenStartIsAfterEnd()
    {
        var day = _inputs.DrawDay(Reference.Day.AddYears(-1), Reference.Day);

        var act = () => _fake.Date.Between(day.AddDays(1), day);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void CreditCardNumber_UsesPublishedTestCard_ByDefault()
    {
        var numbers = Samples.Draw(SampleSize, () => _fake.Finance.CreditCardNumber());

        numbers.Should().BeSubsetOf(PublishedTestCards.All);
    }

    [Fact]
    public void CreditCardNumber_HasSixteenDigits_ByDefault()
    {
        var number = _fake.Finance.CreditCardNumber();

        number.Should().MatchRegex(@"^\d{16}$");
    }

    [Fact]
    public void CreditCardNumber_PassesLuhnCheck_ByDefault()
    {
        var numbers = Samples.Draw(SampleSize, () => _fake.Finance.CreditCardNumber());

        numbers.Should().AllSatisfy(number => FinanceModule.IsLuhnValid(number).Should().BeTrue());
    }

    [Theory]
    [InlineData("79927398713", true)]
    [InlineData("79927398710", false)]
    [InlineData("7992739871a", false)]
    public void IsLuhnValid_ReturnsExpected_WhenNumberIsGiven(string number, bool expected)
    {
        var isValid = FinanceModule.IsLuhnValid(number);

        isValid.Should().Be(expected);
    }

    [Fact]
    public void RoutingNumber_PassesAbaChecksum_ByDefault()
    {
        var numbers = Samples.Draw(SampleSize, () => _fake.Finance.RoutingNumber());

        numbers.Should().AllSatisfy(number => FinanceModule.IsRoutingNumberValid(number).Should().BeTrue());
    }

    [Theory]
    [InlineData("111000025", true)]
    [InlineData("111000026", false)]
    [InlineData("11100002", false)]
    public void IsRoutingNumberValid_ReturnsExpected_WhenNumberIsGiven(string number, bool expected)
    {
        var isValid = FinanceModule.IsRoutingNumberValid(number);

        isValid.Should().Be(expected);
    }

    [Fact]
    public void RoutingNumber_StartsWithFederalReserveDistrict_ByDefault()
    {
        var numbers = Samples.Draw(SampleSize, () => _fake.Finance.RoutingNumber());

        numbers.Should().AllSatisfy(number => int.Parse(number[..2], CultureInfo.InvariantCulture).Should().BeInRange(1, 12));
    }

    [Theory]
    [InlineData("DE89370400440532013000")]
    [InlineData("GB29NWBK60161331926819")]
    [InlineData("NL91ABNA0417164300")]
    public void ComputeRemainder_ReturnsOne_WhenIbanIsFromRegistry(string iban)
    {
        var remainder = IbanChecksum.ComputeRemainder(iban);

        remainder.Should().Be(1);
    }

    [Fact]
    public void Iban_PassesChecksum_ByDefault()
    {
        var ibans = Samples.Draw(SampleSize, () => _fake.Finance.Iban());

        ibans.Should().AllSatisfy(iban => IbanChecksum.ComputeRemainder(iban).Should().Be(1));
    }

    [Fact]
    public void Iban_HasNationalFormat_ByDefault()
    {
        var ibans = Samples.Draw(SampleSize, () => _fake.Finance.Iban());

        ibans.Should().AllSatisfy(iban => iban.Should().MatchRegex(@"^((AT\d{18})|(DE\d{20})|((GB|IE)\d{2}[A-Z]{4}\d{14})|(NL\d{2}[A-Z]{4}\d{10}))$"));
    }

    [Fact]
    public void Ean13_HasValidCheckDigit_ByDefault()
    {
        var barcodes = Samples.Draw(SampleSize, () => _fake.Commerce.Ean13());

        barcodes.Should().AllSatisfy(barcode => CommerceModule.IsEan13Valid(barcode).Should().BeTrue());
    }

    [Theory]
    [InlineData("4006381333931", true)]
    [InlineData("4006381333932", false)]
    [InlineData("400638133393", false)]
    public void IsEan13Valid_ReturnsExpected_WhenBarcodeIsGiven(string barcode, bool expected)
    {
        var isValid = CommerceModule.IsEan13Valid(barcode);

        isValid.Should().Be(expected);
    }

    [Fact]
    public void Snippet_StaysWithinMaxLength_WhenMaxLengthIsGiven()
    {
        var snippets = Samples.Draw(SampleSize, () => _fake.Text.Snippet(40));

        snippets.Should().AllSatisfy(snippet => snippet.Length.Should().BeInRange(1, 40));
    }

    [Fact]
    public void Paragraphs_SeparatesWithLineFeeds_ByDefault()
    {
        var text = _fake.Text.Paragraphs(2);

        text.Split("\n\n").Should().HaveCount(2);
    }

    [Fact]
    public void Sentence_IsCapitalizedWithPeriod_ByDefault()
    {
        var sentence = _fake.Text.Sentence();

        sentence.Should().MatchRegex(@"^[A-Z][a-z ]*\.$");
    }

    [Fact]
    public void Sentence_HasRequestedWordCount_WhenCountIsGiven()
    {
        var sentence = _fake.Text.Sentence(5);

        sentence.Split(' ').Should().HaveCount(5);
    }

    [Fact]
    public void Person_HasAgeMatchingDateOfBirth_ByDefault()
    {
        var people = Samples.Draw(SampleSize, () => _fake.Person());

        people.Should().AllSatisfy(person =>
        {
            person.DateOfBirth.AddYears(person.Age).Should().BeOnOrBefore(Reference.Day);
            person.DateOfBirth.AddYears(person.Age + 1).Should().BeAfter(Reference.Day);
        });
    }

    [Fact]
    public void Person_HasReservedEmail_ByDefault()
    {
        var person = _fake.Person();

        new MailAddress(person.Email).Host.Should().BeOneOf(ReservedDomains.All);
    }

    [Fact]
    public void Name_ReturnsSameValues_WhenSeedIsRepeated()
    {
        var first = new Fake(Reference.CreateClock(), _inputs.SubjectSeed).Name.Full();
        var second = new Fake(Reference.CreateClock(), _inputs.SubjectSeed).Name.Full();

        second.Should().Be(first);
    }

    [Fact]
    public void OrNull_ReturnsNull_WhenProbabilityIsOne()
    {
        var result = _fake.OrNull(_inputs.DrawText(TextLength), 1);

        result.Should().BeNull();
    }

    [Fact]
    public void OrNull_ReturnsValue_WhenProbabilityIsZero()
    {
        var text = _inputs.DrawText(TextLength);

        var result = _fake.OrNull(text, 0);

        result.Should().Be(text);
    }

    [Fact]
    public void OrNullValue_ReturnsNull_WhenProbabilityIsOne()
    {
        var result = _fake.OrNullValue(_inputs.DrawInt(int.MinValue, int.MaxValue), 1);

        result.Should().BeNull();
    }
}
