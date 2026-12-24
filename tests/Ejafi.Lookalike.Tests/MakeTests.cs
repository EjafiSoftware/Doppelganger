using System.Net.Mail;

namespace Ejafi.Lookalike.Tests;

public sealed class MakeTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    private Generator CreateGenerator() => new(Reference.CreateClock(), _seed);

    [Fact]
    public void Make_GivesReservedEmail_WhenMemberIsNamedEmail()
    {
        var customer = CreateGenerator().Make<Customer>();

        new MailAddress(customer.Email).Host.Should().BeOneOf(ReservedDomains.All);
    }

    [Fact]
    public void Make_GivesFictionalPhone_WhenMemberIsNamedPhone()
    {
        var customer = CreateGenerator().Make<Customer>();

        customer.Phone.Should().MatchRegex(Patterns.FictionalPhone);
    }

    [Fact]
    public void Make_GivesAdultAge_WhenMemberIsNamedAge()
    {
        var customer = CreateGenerator().Make<Customer>();

        customer.Age.Should().BeInRange(18, 90);
    }

    [Fact]
    public void Make_GivesPastDate_WhenDateMemberHasNoFutureHint()
    {
        var customer = CreateGenerator().Make<Customer>();

        customer.CreatedAt.Should().BeOnOrBefore(Reference.Date);
    }

    [Fact]
    public void Make_GivesAdultBirthday_WhenMemberIsNamedDateOfBirth()
    {
        var customer = CreateGenerator().Make<Customer>();

        customer.DateOfBirth.Should().BeOnOrBefore(new DateOnly(2007, 6, 15));
    }

    [Fact]
    public void Make_FillsNestedObjects_ByDefault()
    {
        var customer = CreateGenerator().Make<Customer>();

        (customer.HomeAddress?.ZipCode).Should().MatchRegex(@"^\d{5}$");
    }

    [Fact]
    public void Make_FillsCollectionsWithinDefaultSize_ByDefault()
    {
        var customer = CreateGenerator().Make<Customer>();

        customer.Orders.Should().HaveCountGreaterThanOrEqualTo(1).And.HaveCountLessThanOrEqualTo(3);
    }

    [Fact]
    public void Make_FillsCollectionElements_ByDefault()
    {
        var customer = CreateGenerator().Make<Customer>();

        customer.Orders.Should().AllSatisfy(order => order.Sku.Should().MatchRegex(@"^[A-Z]{3}-\d{5}$"));
    }

    [Fact]
    public void Make_FillsDictionaries_ByDefault()
    {
        var customer = CreateGenerator().Make<Customer>();

        customer.Scores.Should().NotBeEmpty();
    }

    [Fact]
    public void Make_ReturnsEquivalentObject_WhenSeedIsRepeated()
    {
        var first = CreateGenerator().Make<Customer>();

        var second = CreateGenerator().Make<Customer>();

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void Seed_ReplaysObject_WhenGeneratorDrewItsOwnSeed()
    {
        var original = new Generator(Reference.CreateClock());
        var customer = original.Make<Customer>();

        var replayed = new Generator(Reference.CreateClock(), original.Seed).Make<Customer>();

        replayed.Should().BeEquivalentTo(customer);
    }

    [Fact]
    public void Make_FillsConstructorParameters_WhenTypeIsPositionalRecord()
    {
        var product = CreateGenerator().Make<Product>();

        product.Url.Scheme.Should().Be(Uri.UriSchemeHttps);
    }

    [Fact]
    public void Make_FillsOwnTypeParameter_WhenRecordRefersToItself()
    {
        var category = CreateGenerator().Make<Category>();

        category.Parent.Should().NotBeNull();
    }

    [Fact]
    public void Make_LeavesOwnTypeParameterNull_WhenNestingExceedsMaxDepth()
    {
        var generator = CreateGenerator();
        generator.MaxDepth = 1;

        var category = generator.Make<Category>();

        (category.Parent?.Parent).Should().BeNull();
    }

    [Fact]
    public void Make_KeepsConstructorValue_WhenConstructorSetsMember()
    {
        var coupon = CreateGenerator().Make<Coupon>();

        coupon.Code.Should().MatchRegex("^[a-z]{3}-[0-9]{4}$");
    }

    [Fact]
    public void Make_LeavesMemberNull_WhenNestingExceedsMaxDepth()
    {
        var generator = CreateGenerator();
        generator.MaxDepth = 2;

        var node = generator.Make<TreeNode>();

        (node.Parent?.Parent?.Parent).Should().BeNull();
    }

    [Fact]
    public void Make_KeepsInitializedCollection_WhenNestingExceedsMaxDepth()
    {
        var generator = CreateGenerator();
        generator.MaxDepth = 0;

        var shipment = generator.Make<Shipment>();

        shipment.Tags.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Make_LeavesArrayEmpty_WhenItemsExceedMaxDepth()
    {
        var generator = CreateGenerator();
        generator.MaxDepth = 1;

        var shipment = generator.Make<Shipment>();

        shipment.Orders.Should().BeEmpty();
    }

    [Fact]
    public void Make_FillsNestedObject_WhenNestingIsWithinMaxDepth()
    {
        var generator = CreateGenerator();
        generator.MaxDepth = 2;

        var node = generator.Make<TreeNode>();

        (node.Parent?.Parent).Should().NotBeNull();
    }

    [Fact]
    public void Make_FillsGetOnlyCollections_ByDefault()
    {
        var node = CreateGenerator().Make<TreeNode>();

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
        var generator = CreateGenerator();
        generator.CollectionSize = new(5);

        var list = generator.Make<List<int>>();

        list.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsArray()
    {
        var generator = CreateGenerator();
        generator.CollectionSize = new(5);

        var array = generator.Make<int[]>();

        array.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsSet()
    {
        var generator = CreateGenerator();
        generator.CollectionSize = new(5);

        var set = generator.Make<HashSet<Guid>>();

        set.Should().HaveCount(5);
    }

    [Fact]
    public void Make_UsesConfiguredSize_WhenTypeIsDictionaryInterface()
    {
        var generator = CreateGenerator();
        generator.CollectionSize = new(5);

        var dictionary = generator.Make<IReadOnlyDictionary<Guid, string>>();

        dictionary.Should().HaveCount(5);
    }

    [Fact]
    public void Make_FillsKeysAndValues_WhenTypeIsListOfPairs()
    {
        var pairs = CreateGenerator().Make<List<KeyValuePair<string, Guid>>>();

        pairs.Should().AllSatisfy(pair =>
        {
            pair.Key.Should().NotBeNullOrEmpty();
            pair.Value.Should().NotBe(Guid.Empty);
        });
    }

    [Fact]
    public void Make_FillsPairKeys_WhenPairsExceedMaxDepth()
    {
        var generator = CreateGenerator();
        generator.MaxDepth = 0;

        var pairs = generator.Make<List<KeyValuePair<string, Guid>>>();

        pairs.Should().AllSatisfy(pair => pair.Key.Should().NotBeNullOrEmpty());
    }

    [Fact]
    public void Make_CreatesNonEmptyGuid_WhenTypeIsGuid()
    {
        var guid = CreateGenerator().Make<Guid>();

        guid.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Make_CreatesNonEmptyString_WhenTypeIsString()
    {
        var text = CreateGenerator().Make<string>();

        text.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Make_FillsMembers_WhenTypeIsStruct()
    {
        var point = CreateGenerator().Make<Point>();

        point.Should().NotBe(default(Point));
    }

    [Fact]
    public void Make_FillsConstructorParameters_WhenStructIsImmutable()
    {
        var money = CreateGenerator().Make<Money>();

        money.Amount.Should().BeInRange(1, 1000);
    }

    [Fact]
    public void Make_LeavesStructDefault_WhenConstructorParameterHasNoMember()
    {
        var tokens = CreateGenerator().Make<CancellationToken>(20);

        tokens.Should().AllBeEquivalentTo(CancellationToken.None);
    }

    [Fact]
    public void Make_CreatesDefinedValue_WhenTypeIsEnum()
    {
        var status = CreateGenerator().Make<Status>();

        status.Should().BeDefined();
    }

    [Fact]
    public void Make_CreatesValue_WhenTypeIsNullable()
    {
        var value = CreateGenerator().Make<int?>();

        value.Should().NotBeNull();
    }

    [Fact]
    public void Make_FillsPublicFields_ByDefault()
    {
        var item = CreateGenerator().Make<WithFields>();

        new MailAddress(item.Email).Host.Should().BeOneOf(ReservedDomains.All);
    }

    [Fact]
    public void Make_LeavesReadOnlyFields_ByDefault()
    {
        var item = CreateGenerator().Make<WithFields>();

        item.Fixed.Should().Be(WithFields.FixedValue);
    }

    [Fact]
    public void Make_ThrowsNoUsableConstructor_WhenTypeHasNoPublicConstructor()
    {
        var generator = CreateGenerator();

        var act = () => generator.Make<NoPublicConstructor>();

        act.Should().Throw<NoUsableConstructorException>().Which.TargetType.Should().Be<NoPublicConstructor>();
    }

    [Fact]
    public void Make_UsesSingularMemberName_WhenFillingCollectionElements()
    {
        var contacts = CreateGenerator().Make<ContactList>();

        contacts.Emails.Should().AllSatisfy(email => new MailAddress(email).Host.Should().BeOneOf(ReservedDomains.All));
    }

    [Fact]
    public void Make_ReturnsRequestedCount_WhenCountIsGiven()
    {
        var customers = CreateGenerator().Make<Customer>(5);

        customers.Should().HaveCount(5);
    }

    [Fact]
    public void Make_ReturnsDifferentObjects_WhenCountIsGiven()
    {
        var orders = CreateGenerator().Make<Order>(2);

        orders[1].Should().NotBeEquivalentTo(orders[0]);
    }
}
