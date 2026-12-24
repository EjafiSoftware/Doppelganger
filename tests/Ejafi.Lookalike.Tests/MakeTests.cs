using System.Net.Mail;

namespace Ejafi.Lookalike.Tests;

public sealed class MakeTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    private Fake CreateFake() => new(Reference.CreateClock(), _seed);

    [Fact]
    public void Make_GivesReservedEmail_WhenMemberIsNamedEmail()
    {
        var customer = CreateFake().Make<Customer>();

        new MailAddress(customer.Email).Host.Should().BeOneOf(ReservedDomains.All);
    }

    [Fact]
    public void Make_GivesFictionalPhone_WhenMemberIsNamedPhone()
    {
        var customer = CreateFake().Make<Customer>();

        customer.Phone.Should().MatchRegex(Patterns.FictionalPhone);
    }

    [Fact]
    public void Make_GivesAdultAge_WhenMemberIsNamedAge()
    {
        var customer = CreateFake().Make<Customer>();

        customer.Age.Should().BeInRange(18, 90);
    }

    [Fact]
    public void Make_GivesPastDate_WhenDateMemberHasNoFutureHint()
    {
        var customer = CreateFake().Make<Customer>();

        customer.CreatedAt.Should().BeOnOrBefore(Reference.Date);
    }

    [Fact]
    public void Make_GivesAdultBirthday_WhenMemberIsNamedDateOfBirth()
    {
        var customer = CreateFake().Make<Customer>();

        customer.DateOfBirth.Should().BeOnOrBefore(new DateOnly(2007, 6, 15));
    }

    [Fact]
    public void Make_GivesValidIban_WhenMemberIsNamedIban()
    {
        var payee = CreateFake().Make<Payee>();

        IbanChecksum.ComputeRemainder(payee.Iban).Should().Be(1);
    }

    [Fact]
    public void Make_FillsNestedObjects_ByDefault()
    {
        var customer = CreateFake().Make<Customer>();

        (customer.HomeAddress?.ZipCode).Should().MatchRegex(@"^\d{5}$");
    }

    [Fact]
    public void Make_FillsCollectionsWithinDefaultSize_ByDefault()
    {
        var customer = CreateFake().Make<Customer>();

        customer.Orders.Should().HaveCountGreaterThanOrEqualTo(1).And.HaveCountLessThanOrEqualTo(3);
    }

    [Fact]
    public void Make_FillsCollectionElements_ByDefault()
    {
        var customer = CreateFake().Make<Customer>();

        customer.Orders.Should().AllSatisfy(order => order.Sku.Should().MatchRegex(@"^[A-Z]{3}-\d{5}$"));
    }

    [Fact]
    public void Make_FillsDictionaries_ByDefault()
    {
        var customer = CreateFake().Make<Customer>();

        customer.Scores.Should().NotBeEmpty();
    }

    [Fact]
    public void Make_ReturnsEquivalentObject_WhenSeedIsRepeated()
    {
        var first = CreateFake().Make<Customer>();

        var second = CreateFake().Make<Customer>();

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void Seed_ReplaysObject_WhenFakeDrewItsOwnSeed()
    {
        var original = new Fake(Reference.CreateClock());
        var customer = original.Make<Customer>();

        var replayed = new Fake(Reference.CreateClock(), original.Seed).Make<Customer>();

        replayed.Should().BeEquivalentTo(customer);
    }

    [Fact]
    public void Make_FillsConstructorParameters_WhenTypeIsPositionalRecord()
    {
        var product = CreateFake().Make<Product>();

        product.Url.Scheme.Should().Be(Uri.UriSchemeHttps);
    }

    [Fact]
    public void Make_FillsOwnTypeParameter_WhenRecordRefersToItself()
    {
        var category = CreateFake().Make<Category>();

        category.Parent.Should().NotBeNull();
    }

    [Fact]
    public void Make_LeavesOwnTypeParameterNull_WhenNestingExceedsMaxDepth()
    {
        var fake = CreateFake();
        fake.MaxDepth = 1;

        var category = fake.Make<Category>();

        (category.Parent?.Parent).Should().BeNull();
    }

    [Fact]
    public void Make_KeepsConstructorValue_WhenConstructorSetsMember()
    {
        var coupon = CreateFake().Make<Coupon>();

        coupon.Code.Should().MatchRegex("^[a-z]{3}-[0-9]{4}$");
    }

    [Fact]
    public void Make_LeavesMemberNull_WhenNestingExceedsMaxDepth()
    {
        var fake = CreateFake();
        fake.MaxDepth = 2;

        var node = fake.Make<TreeNode>();

        (node.Parent?.Parent?.Parent).Should().BeNull();
    }

    [Fact]
    public void Make_KeepsInitializedCollection_WhenNestingExceedsMaxDepth()
    {
        var fake = CreateFake();
        fake.MaxDepth = 0;

        var shipment = fake.Make<Shipment>();

        shipment.Tags.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Make_LeavesArrayEmpty_WhenItemsExceedMaxDepth()
    {
        var fake = CreateFake();
        fake.MaxDepth = 1;

        var shipment = fake.Make<Shipment>();

        shipment.Orders.Should().BeEmpty();
    }

    [Fact]
    public void Make_FillsNestedObject_WhenNestingIsWithinMaxDepth()
    {
        var fake = CreateFake();
        fake.MaxDepth = 2;

        var node = fake.Make<TreeNode>();

        (node.Parent?.Parent).Should().NotBeNull();
    }

    [Fact]
    public void Make_FillsGetOnlyCollections_ByDefault()
    {
        var node = CreateFake().Make<TreeNode>();

        node.Children.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(-1, 3)]
    [InlineData(5, 3)]
    public void CollectionSize_Throws_WhenRangeIsInvalid(int min, int max)
    {
        var act = () => new CollectionSize(min, max);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsList()
    {
        var fake = CreateFake();
        fake.CollectionSize = new(5);

        var list = fake.Make<List<int>>();

        list.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsArray()
    {
        var fake = CreateFake();
        fake.CollectionSize = new(5);

        var array = fake.Make<int[]>();

        array.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsSet()
    {
        var fake = CreateFake();
        fake.CollectionSize = new(5);

        var set = fake.Make<HashSet<Guid>>();

        set.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsDictionaryInterface()
    {
        var fake = CreateFake();
        fake.CollectionSize = new(5);

        var dictionary = fake.Make<IReadOnlyDictionary<Guid, string>>();

        dictionary.Should().HaveCount(5);
    }

    [Fact]
    public void Make_FillsMember_WhenTypeIsImmutableArray()
    {
        var fake = CreateFake();
        fake.CollectionSize = new(5);

        var playlist = fake.Make<Playlist>();

        playlist.Songs.ToArray().Should().HaveCount(5);
    }

    [Fact]
    public void Make_FillsMember_WhenTypeIsQueue()
    {
        var fake = CreateFake();
        fake.CollectionSize = new(5);

        var playlist = fake.Make<Playlist>();

        playlist.Upcoming.Should().HaveCount(5);
    }

    [Fact]
    public void Make_FillsKeysAndValues_WhenTypeIsListOfPairs()
    {
        var pairs = CreateFake().Make<List<KeyValuePair<string, Guid>>>();

        pairs.Should().AllSatisfy(pair =>
        {
            pair.Key.Should().NotBeNullOrEmpty();
            pair.Value.Should().NotBe(Guid.Empty);
        });
    }

    [Fact]
    public void Make_FillsPairKeys_WhenPairsExceedMaxDepth()
    {
        var fake = CreateFake();
        fake.MaxDepth = 0;

        var pairs = fake.Make<List<KeyValuePair<string, Guid>>>();

        pairs.Should().AllSatisfy(pair => pair.Key.Should().NotBeNullOrEmpty());
    }

    [Fact]
    public void Make_CreatesNonEmptyGuid_WhenTypeIsGuid()
    {
        var guid = CreateFake().Make<Guid>();

        guid.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Make_CreatesNonEmptyString_WhenTypeIsString()
    {
        var text = CreateFake().Make<string>();

        text.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Make_FillsMembers_WhenTypeIsStruct()
    {
        var point = CreateFake().Make<Point>();

        point.Should().NotBe(default(Point));
    }

    [Fact]
    public void Make_FillsConstructorParameters_WhenStructIsImmutable()
    {
        var money = CreateFake().Make<Money>();

        money.Amount.Should().BeInRange(1, 1000);
    }

    [Fact]
    public void Make_LeavesStructDefault_WhenConstructorParameterHasNoMember()
    {
        var tokens = CreateFake().Make<CancellationToken>(20);

        tokens.Should().AllBeEquivalentTo(CancellationToken.None);
    }

    [Fact]
    public void Make_CreatesDefinedValue_WhenTypeIsEnum()
    {
        var status = CreateFake().Make<Status>();

        status.Should().BeDefined();
    }

    [Fact]
    public void Make_CreatesValue_WhenTypeIsNullable()
    {
        var value = CreateFake().Make<int?>();

        value.Should().NotBeNull();
    }

    [Fact]
    public void Make_FillsPublicFields_ByDefault()
    {
        var item = CreateFake().Make<WithFields>();

        new MailAddress(item.Email).Host.Should().BeOneOf(ReservedDomains.All);
    }

    [Fact]
    public void Make_LeavesReadOnlyFields_ByDefault()
    {
        var item = CreateFake().Make<WithFields>();

        item.Fixed.Should().Be(WithFields.FixedValue);
    }

    [Fact]
    public void Make_ThrowsNoUsableConstructor_WhenTypeHasNoPublicConstructor()
    {
        var fake = CreateFake();

        var act = () => fake.Make<NoPublicConstructor>();

        act.Should().Throw<NoUsableConstructorException>().Which.TargetType.Should().Be<NoPublicConstructor>();
    }

    [Fact]
    public void Make_UsesSingularMemberName_WhenFillingCollectionElements()
    {
        var contacts = CreateFake().Make<ContactList>();

        contacts.Emails.Should().AllSatisfy(email => new MailAddress(email).Host.Should().BeOneOf(ReservedDomains.All));
    }

    [Fact]
    public void Make_ReturnsRequestedCount_WhenCountIsGiven()
    {
        var customers = CreateFake().Make<Customer>(5);

        customers.Should().HaveCount(5);
    }

    [Fact]
    public void Make_ReturnsDifferentObjects_WhenCountIsGiven()
    {
        var orders = CreateFake().Make<Order>(2);

        orders[1].Should().NotBeEquivalentTo(orders[0]);
    }
}
