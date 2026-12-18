using Doppelganger.Modules;

namespace Doppelganger.Tests;

public class ModuleTests
{
    private static readonly DateTime Reference = new(2025, 6, 15, 0, 0, 0, DateTimeKind.Utc);
    private readonly Doppel _d = new(seed: 2024, referenceDate: Reference);

    [Fact]
    public void Same_seed_and_reference_date_give_identical_values()
    {
        string Sample(Doppel d) =>
            $"{d.Name.Full()}|{d.Internet.Email()}|{d.Address.FullAddress()}|{d.Date.Past()}|{d.Finance.CreditCardNumber()}";

        Assert.Equal(Sample(new Doppel(77, Reference)), Sample(new Doppel(77, Reference)));
        Assert.NotEqual(Sample(new Doppel(77, Reference)), Sample(new Doppel(78, Reference)));
    }

    [Fact]
    public void Emails_use_reserved_domains_and_are_ascii()
    {
        for (var i = 0; i < 200; i++)
        {
            var email = _d.Internet.Email();
            Assert.Matches(@"^[a-z0-9._]+@example\.(com|net|org)$", email);
        }
    }

    [Fact]
    public void Email_strips_accents_and_punctuation_from_names()
    {
        var email = _d.Internet.Email("José", "O'Brien");
        Assert.Matches(@"^(jose|j)[._]?(obrien)?\d*@example\.(com|net|org)$", email);
    }

    [Fact]
    public void Phone_numbers_use_the_fictional_555_01xx_range()
    {
        for (var i = 0; i < 100; i++)
        {
            Assert.Matches(@"^\([2-9]\d{2}\) 555-01\d{2}$", _d.Phone.Number());
            Assert.Matches(@"^\+1[2-9]\d{2}55501\d{2}$", _d.Phone.E164());
        }
    }

    [Fact]
    public void Gendered_first_names_come_from_the_right_list()
    {
        var female = Enumerable.Range(0, 100).Select(_ => _d.Name.First(Gender.Female)).ToHashSet();
        var male = Enumerable.Range(0, 100).Select(_ => _d.Name.First(Gender.Male)).ToHashSet();
        Assert.Empty(female.Intersect(male));
    }

    [Fact]
    public void Password_contains_every_character_class()
    {
        for (var i = 0; i < 100; i++)
        {
            var password = _d.Internet.Password(8);
            Assert.Equal(8, password.Length);
            Assert.Contains(password, char.IsAsciiLetterLower);
            Assert.Contains(password, char.IsAsciiLetterUpper);
            Assert.Contains(password, char.IsAsciiDigit);
            Assert.Contains(password, c => !char.IsAsciiLetterOrDigit(c));
        }
    }

    [Fact]
    public void Network_addresses_are_well_formed()
    {
        Assert.True(System.Net.IPAddress.TryParse(_d.Internet.Ipv4(), out _));
        Assert.True(System.Net.IPAddress.TryParse(_d.Internet.Ipv6(), out _));
        Assert.Matches("^([0-9a-f]{2}:){5}[0-9a-f]{2}$", _d.Internet.MacAddress());
        Assert.True(Uri.IsWellFormedUriString(_d.Internet.UrlWithPath(), UriKind.Absolute));
    }

    [Fact]
    public void Dates_fall_on_the_correct_side_of_the_reference()
    {
        for (var i = 0; i < 200; i++)
        {
            Assert.InRange(_d.Date.Past(2), Reference.AddYears(-2).AddDays(-1), Reference);
            Assert.InRange(_d.Date.Future(), Reference, Reference.AddYears(1).AddDays(1));
            Assert.InRange(_d.Date.Recent(3), Reference.AddDays(-3), Reference);
            Assert.InRange(_d.Date.Soon(3), Reference, Reference.AddDays(3));
        }
    }

    [Fact]
    public void Birthdays_match_the_requested_age_range()
    {
        var today = DateOnly.FromDateTime(Reference);
        for (var i = 0; i < 500; i++)
        {
            var birthday = _d.Date.Birthday(21, 30);
            var age = today.Year - birthday.Year - (today < birthday.AddYears(today.Year - birthday.Year) ? 1 : 0);
            Assert.InRange(age, 21, 30);
        }
    }

    [Fact]
    public void Between_is_inclusive_and_validates_order()
    {
        var day = new DateOnly(2020, 1, 1);
        Assert.Equal(day, _d.Date.Between(day, day));
        Assert.Throws<ArgumentOutOfRangeException>(() => _d.Date.Between(day.AddDays(1), day));
    }

    [Fact]
    public void Card_numbers_pass_luhn_and_routing_numbers_pass_aba_checksum()
    {
        for (var i = 0; i < 200; i++)
        {
            var card = _d.Finance.CreditCardNumber();
            Assert.Equal(16, card.Length);
            Assert.True(FinanceModule.IsLuhnValid(card));

            var routing = _d.Finance.RoutingNumber().Select(c => c - '0').ToArray();
            var checksum = (3 * (routing[0] + routing[3] + routing[6])) +
                           (7 * (routing[1] + routing[4] + routing[7])) +
                           routing[2] + routing[5] + routing[8];
            Assert.Equal(0, checksum % 10);
        }

        Assert.True(FinanceModule.IsLuhnValid("4111111111111111"));
        Assert.False(FinanceModule.IsLuhnValid("4111111111111112"));
    }

    [Fact]
    public void Ean13_has_a_valid_check_digit()
    {
        var ean = _d.Commerce.Ean13();
        var sum = ean.Take(12).Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum();
        Assert.Equal((10 - (sum % 10)) % 10, ean[12] - '0');
    }

    [Fact]
    public void Lorem_text_respects_max_length()
    {
        for (var i = 0; i < 50; i++)
        {
            var text = _d.Lorem.Text(40);
            Assert.InRange(text.Length, 1, 40);
        }

        var sentence = _d.Lorem.Sentence(5);
        Assert.True(char.IsUpper(sentence[0]));
        Assert.EndsWith(".", sentence);
        Assert.Equal(5, sentence.Split(' ').Length);
    }

    [Fact]
    public void Person_is_internally_consistent()
    {
        for (var i = 0; i < 50; i++)
        {
            var person = _d.Person();
            var today = DateOnly.FromDateTime(Reference);
            Assert.Equal(today.Year - person.DateOfBirth.Year -
                (today < person.DateOfBirth.AddYears(today.Year - person.DateOfBirth.Year) ? 1 : 0), person.Age);
            Assert.Equal($"{person.FirstName} {person.LastName}", person.FullName);
            Assert.Matches("@example\\.(com|net|org)$", person.Email);
        }
    }

    [Fact]
    public void OrNull_returns_null_at_the_extremes()
    {
        Assert.Null(_d.OrNull("x", 1));
        Assert.Equal("x", _d.OrNull("x", 0));
        Assert.Null(_d.OrNullValue(5, 1));
    }
}
