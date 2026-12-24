using System.Net;
using System.Net.Sockets;

namespace Ejafi.Lookalike.Tests;

public sealed class NameMatchingTests
{
    private const int SampleSize = 100;
    private const byte FirstWrappedYear = 1965 % 256;

    private readonly List<Upload> _uploads;

    public NameMatchingTests(ITestOutputHelper output)
    {
        _uploads = new Fake(Reference.CreateClock(), new TestInputs(output).SubjectSeed).Make<Upload>(SampleSize);
    }

    [Fact]
    public void Make_GivesPlainText_WhenNameBelongsToFile()
    {
        _uploads.Should().AllSatisfy(upload => upload.FileName.Should().MatchRegex("^[a-z]+[0-9]+$"));
    }

    [Fact]
    public void Make_GivesPersonName_WhenNameBelongsToCustomer()
    {
        _uploads.Should().AllSatisfy(upload => upload.CustomerName.Should().MatchRegex("^[^0-9 ]+ [^0-9 ]+$"));
    }

    [Fact]
    public void Make_GivesUserName_WhenMemberEndsWithUserName()
    {
        _uploads.Should().AllSatisfy(upload => upload.AdminUserName.Should().MatchRegex("^[a-z0-9._]+$"));
    }

    [Fact]
    public void Make_GivesIpAddress_WhenMemberEndsWithIPAddress()
    {
        _uploads.Should().AllSatisfy(upload => IPAddress.Parse(upload.ClientIPAddress).AddressFamily.Should().Be(AddressFamily.InterNetwork));
    }

    [Fact]
    public void Make_GivesUrl_WhenMemberEndsWithUrl()
    {
        _uploads.Should().AllSatisfy(upload => new Uri(upload.AvatarUrl, UriKind.Absolute).Scheme.Should().Be(Uri.UriSchemeHttps));
    }

    [Fact]
    public void Make_GivesCities_WhenCollectionIsNamedCities()
    {
        _uploads.SelectMany(upload => upload.Cities).Should().AllSatisfy(city => city.Should().MatchRegex("^[A-Z][A-Za-z ]+$"));
    }

    [Fact]
    public void Make_GivesStreetAddresses_WhenCollectionIsNamedAddresses()
    {
        _uploads.SelectMany(upload => upload.Addresses).Should().AllSatisfy(address => address.Should().MatchRegex("^[0-9]+ [A-Z]"));
    }

    [Fact]
    public void Make_GivesPastDate_WhenFutureWordIsInsideAnotherWord()
    {
        _uploads.Should().AllSatisfy(upload => upload.SuspendedAt.Should().BeOnOrBefore(Reference.Date));
    }

    [Fact]
    public void Make_GivesFutureDate_WhenMemberIsNamedExpiresAt()
    {
        _uploads.Should().AllSatisfy(upload => upload.ExpiresAt.Should().BeOnOrAfter(Reference.Date));
    }

    [Fact]
    public void Make_GivesAdultAge_WhenAgeIsByte()
    {
        _uploads.Should().AllSatisfy(upload => ((int)upload.Age).Should().BeInRange(18, 90));
    }

    [Fact]
    public void Make_GivesRecentYear_WhenYearIsShort()
    {
        _uploads.Should().AllSatisfy(upload => ((int)upload.Year).Should().BeInRange(1965, 2025));
    }

    [Fact]
    public void Make_UsesWholeTypeRange_WhenNamedRangeDoesNotFitType()
    {
        _uploads.Min(upload => upload.BuildYear).Should().BeLessThan(FirstWrappedYear);
    }

    [Fact]
    public void Make_GivesCount_WhenNameContainsQuantityWord()
    {
        _uploads.Should().AllSatisfy(upload => upload.QuantityInStock.Should().BeInRange(1, 100));
    }

    [Fact]
    public void Make_IgnoresCountRange_WhenCountIsInsideAnotherWord()
    {
        _uploads.Max(upload => upload.AccountNumber).Should().BeGreaterThan(100);
    }
}
