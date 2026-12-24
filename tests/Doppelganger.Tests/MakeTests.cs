using System.Net.Mail;

namespace Doppelganger.Tests;

public sealed class MakeTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    private Doppel CreateDoppel() => new(Reference.CreateClock(), _seed);

    [Fact]
    public void Make_GivesReservedEmail_WhenMemberIsNamedEmail()
    {
        var customer = CreateDoppel().Make<Customer>();

        new MailAddress(customer.Email).Host.Should().BeOneOf(ReservedDomains.All);
    }

    [Fact]
    public void Make_GivesFictionalPhone_WhenMemberIsNamedPhone()
    {
        var customer = CreateDoppel().Make<Customer>();

        customer.Phone.Should().MatchRegex(Patterns.FictionalPhone);
    }

    [Fact]
    public void Make_GivesAdultAge_WhenMemberIsNamedAge()
    {
        var customer = CreateDoppel().Make<Customer>();

        customer.Age.Should().BeInRange(18, 90);
    }

    [Fact]
    public void Make_GivesPastDate_WhenDateMemberHasNoFutureHint()
    {
        var customer = CreateDoppel().Make<Customer>();

        customer.CreatedAt.Should().BeOnOrBefore(Reference.Date);
    }

    [Fact]
    public void Make_GivesAdultBirthday_WhenMemberIsNamedDateOfBirth()
    {
        var customer = CreateDoppel().Make<Customer>();

        customer.DateOfBirth.Should().BeOnOrBefore(new DateOnly(2007, 6, 15));
    }

    [Fact]
    public void Make_FillsNestedObjects_ByDefault()
    {
        var customer = CreateDoppel().Make<Customer>();

        (customer.HomeAddress?.ZipCode).Should().MatchRegex(@"^\d{5}$");
    }

    [Fact]
    public void Make_FillsCollectionsWithinDefaultSize_ByDefault()
    {
        var customer = CreateDoppel().Make<Customer>();

        customer.Orders.Should().HaveCountGreaterThanOrEqualTo(1).And.HaveCountLessThanOrEqualTo(3);
    }

    [Fact]
    public void Make_FillsCollectionElements_ByDefault()
    {
        var customer = CreateDoppel().Make<Customer>();

        customer.Orders.Should().AllSatisfy(order => order.Sku.Should().MatchRegex(@"^[A-Z]{3}-\d{5}$"));
    }

    [Fact]
    public void Make_FillsDictionaries_ByDefault()
    {
        var customer = CreateDoppel().Make<Customer>();

        customer.Scores.Should().NotBeEmpty();
    }

    [Fact]
    public void Make_ReturnsEquivalentObject_WhenSeedIsRepeated()
    {
        var first = CreateDoppel().Make<Customer>();

        var second = CreateDoppel().Make<Customer>();

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void Seed_ReplaysObject_WhenDoppelDrewItsOwnSeed()
    {
        var original = new Doppel(Reference.CreateClock());
        var customer = original.Make<Customer>();

        var replayed = new Doppel(Reference.CreateClock(), original.Seed).Make<Customer>();

        replayed.Should().BeEquivalentTo(customer);
    }

    [Fact]
    public void Make_FillsConstructorParameters_WhenTypeIsPositionalRecord()
    {
        var product = CreateDoppel().Make<Product>();

        product.Url.Scheme.Should().Be(Uri.UriSchemeHttps);
    }

    [Fact]
    public void Make_FillsOwnTypeParameter_WhenRecordRefersToItself()
    {
        var category = CreateDoppel().Make<Category>();

        category.Parent.Should().NotBeNull();
    }

    [Fact]
    public void Make_LeavesOwnTypeParameterNull_WhenNestingExceedsMaxDepth()
    {
        var doppel = CreateDoppel();
        doppel.MaxDepth = 1;

        var category = doppel.Make<Category>();

        (category.Parent?.Parent).Should().BeNull();
    }

    [Fact]
    public void Make_KeepsConstructorValue_WhenConstructorSetsMember()
    {
        var coupon = CreateDoppel().Make<Coupon>();

        coupon.Code.Should().MatchRegex("^[a-z]{3}-[0-9]{4}$");
    }

    [Fact]
    public void Make_LeavesMemberNull_WhenNestingExceedsMaxDepth()
    {
        var doppel = CreateDoppel();
        doppel.MaxDepth = 2;

        var node = doppel.Make<TreeNode>();

        (node.Parent?.Parent?.Parent).Should().BeNull();
    }

    [Fact]
    public void Make_KeepsInitializedCollection_WhenNestingExceedsMaxDepth()
    {
        var doppel = CreateDoppel();
        doppel.MaxDepth = 0;

        var shipment = doppel.Make<Shipment>();

        shipment.Tags.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Make_LeavesArrayEmpty_WhenItemsExceedMaxDepth()
    {
        var doppel = CreateDoppel();
        doppel.MaxDepth = 1;

        var shipment = doppel.Make<Shipment>();

        shipment.Orders.Should().BeEmpty();
    }

    [Fact]
    public void Make_FillsNestedObject_WhenNestingIsWithinMaxDepth()
    {
        var doppel = CreateDoppel();
        doppel.MaxDepth = 2;

        var node = doppel.Make<TreeNode>();

        (node.Parent?.Parent).Should().NotBeNull();
    }

    [Fact]
    public void Make_FillsGetOnlyCollections_ByDefault()
    {
        var node = CreateDoppel().Make<TreeNode>();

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
        var doppel = CreateDoppel();
        doppel.CollectionSize = new(5);

        var list = doppel.Make<List<int>>();

        list.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsArray()
    {
        var doppel = CreateDoppel();
        doppel.CollectionSize = new(5);

        var array = doppel.Make<int[]>();

        array.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsSet()
    {
        var doppel = CreateDoppel();
        doppel.CollectionSize = new(5);

        var set = doppel.Make<HashSet<Guid>>();

        set.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsDictionaryInterface()
    {
        var doppel = CreateDoppel();
        doppel.CollectionSize = new(5);

        var dictionary = doppel.Make<IReadOnlyDictionary<Guid, string>>();

        dictionary.Should().HaveCount(5);
    }

    [Fact]
    public void Make_FillsKeysAndValues_WhenTypeIsListOfPairs()
    {
        var pairs = CreateDoppel().Make<List<KeyValuePair<string, Guid>>>();

        pairs.Should().AllSatisfy(pair =>
        {
            pair.Key.Should().NotBeNullOrEmpty();
            pair.Value.Should().NotBe(Guid.Empty);
        });
    }

    [Fact]
    public void Make_FillsPairKeys_WhenPairsExceedMaxDepth()
    {
        var doppel = CreateDoppel();
        doppel.MaxDepth = 0;

        var pairs = doppel.Make<List<KeyValuePair<string, Guid>>>();

        pairs.Should().AllSatisfy(pair => pair.Key.Should().NotBeNullOrEmpty());
    }

    [Fact]
    public void Make_CreatesNonEmptyGuid_WhenTypeIsGuid()
    {
        var guid = CreateDoppel().Make<Guid>();

        guid.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Make_CreatesNonEmptyString_WhenTypeIsString()
    {
        var text = CreateDoppel().Make<string>();

        text.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Make_FillsMembers_WhenTypeIsStruct()
    {
        var point = CreateDoppel().Make<Point>();

        point.Should().NotBe(default(Point));
    }

    [Fact]
    public void Make_FillsConstructorParameters_WhenStructIsImmutable()
    {
        var money = CreateDoppel().Make<Money>();

        money.Amount.Should().BeInRange(1, 1000);
    }

    [Fact]
    public void Make_LeavesStructDefault_WhenConstructorParameterHasNoMember()
    {
        var tokens = CreateDoppel().Make<CancellationToken>(20);

        tokens.Should().AllBeEquivalentTo(CancellationToken.None);
    }

    [Fact]
    public void Make_CreatesDefinedValue_WhenTypeIsEnum()
    {
        var status = CreateDoppel().Make<Status>();

        status.Should().BeDefined();
    }

    [Fact]
    public void Make_CreatesValue_WhenTypeIsNullable()
    {
        var value = CreateDoppel().Make<int?>();

        value.Should().NotBeNull();
    }

    [Fact]
    public void Make_FillsPublicFields_ByDefault()
    {
        var item = CreateDoppel().Make<WithFields>();

        new MailAddress(item.Email).Host.Should().BeOneOf(ReservedDomains.All);
    }

    [Fact]
    public void Make_LeavesReadOnlyFields_ByDefault()
    {
        var item = CreateDoppel().Make<WithFields>();

        item.Fixed.Should().Be(WithFields.FixedValue);
    }

    [Fact]
    public void Make_ThrowsNoUsableConstructor_WhenTypeHasNoPublicConstructor()
    {
        var doppel = CreateDoppel();

        var act = () => doppel.Make<NoPublicConstructor>();

        act.Should().Throw<NoUsableConstructorException>().Which.TargetType.Should().Be<NoPublicConstructor>();
    }

    [Fact]
    public void Make_UsesSingularMemberName_WhenFillingCollectionElements()
    {
        var contacts = CreateDoppel().Make<ContactList>();

        contacts.Emails.Should().AllSatisfy(email => new MailAddress(email).Host.Should().BeOneOf(ReservedDomains.All));
    }

    [Fact]
    public void Make_ReturnsRequestedCount_WhenCountIsGiven()
    {
        var customers = CreateDoppel().Make<Customer>(5);

        customers.Should().HaveCount(5);
    }

    [Fact]
    public void Make_ReturnsDifferentObjects_WhenCountIsGiven()
    {
        var orders = CreateDoppel().Make<Order>(2);

        orders[1].Should().NotBeEquivalentTo(orders[0]);
    }
}
