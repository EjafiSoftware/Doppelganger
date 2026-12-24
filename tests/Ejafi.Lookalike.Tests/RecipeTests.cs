namespace Ejafi.Lookalike.Tests;

public sealed class RecipeTests(ITestOutputHelper output)
{
    private const int TextLength = 12;

    private static readonly Fake<Customer> _customerRecipe = new Fake<Customer>()
        .With(customer => customer.Id, fake => fake.Index + 1)
        .With(customer => customer.Status, Status.Active);

    private readonly TestInputs _inputs = new(output);

    private Fake CreateFake() => new(Reference.CreateClock(), _inputs.SubjectSeed);

    [Fact]
    public void Make_ReturnsEquivalentObject_WhenFakeSeedIsRepeated()
    {
        var first = _customerRecipe.Make(CreateFake());

        var second = _customerRecipe.Make(CreateFake());

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void Make_ReturnsEquivalentSequence_WhenFakeSeedIsRepeated()
    {
        var first = _customerRecipe.Make(CreateFake(), 3);

        var second = _customerRecipe.Make(CreateFake(), 3);

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void Make_ReturnsRequestedCount_WhenCountIsGiven()
    {
        var count = _inputs.DrawInt(1, 10);

        var customers = new Fake<Customer>().Make(CreateFake(), count);

        customers.Should().HaveCount(count);
    }

    [Fact]
    public void Make_ContinuesSequence_WhenFakeIsReused()
    {
        var fake = CreateFake();
        var recipe = new Fake<Customer>();
        var first = recipe.Make(fake);

        var next = recipe.Make(fake);

        next.Should().NotBeEquivalentTo(first);
    }

    [Fact]
    public void Make_NumbersObjectsFromOne_WhenRuleUsesIndex()
    {
        var customers = _customerRecipe.Make(CreateFake(), 3);

        customers.Select(customer => customer.Id).Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Make_ContinuesNumbering_WhenFakeIsReused()
    {
        var fake = CreateFake();
        _customerRecipe.Make(fake);

        var next = _customerRecipe.Make(fake);

        next.Id.Should().Be(2);
    }

    [Fact]
    public void Make_ContinuesNumbering_WhenFakeMadeObjectWithoutRecipe()
    {
        var fake = CreateFake();
        fake.Make<Customer>();

        var next = _customerRecipe.Make(fake);

        next.Id.Should().Be(2);
    }

    [Fact]
    public void Make_KeepsOuterNumbering_WhenEarlierRuleMakesNestedObjects()
    {
        var orders = new Fake<Order>();
        var recipe = new Fake<Customer>()
            .With(customer => customer.Orders, fake => orders.Make(fake, 4))
            .With(customer => customer.Id, fake => fake.Index + 1);

        var customers = recipe.Make(CreateFake(), 2);

        customers.Select(customer => customer.Id).Should().Equal(1, 2);
    }

    [Fact]
    public void Make_FillsCollectionsWithFakeSize_WhenFakeSetsCollectionSize()
    {
        var size = _inputs.DrawInt(4, 10);
        var fake = new Fake(Reference.CreateClock(), _inputs.SubjectSeed)
        {
            CollectionSize = new(size),
        };

        var customer = _customerRecipe.Make(fake);

        customer.Orders.Should().HaveCount(size);
    }

    [Fact]
    public void Stream_ContinuesSequence_WhenEnumerated()
    {
        var customers = _customerRecipe.Stream(CreateFake()).Take(3);

        customers.Select(customer => customer.Id).Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Without_LeavesOriginalRecipeUnchanged_WhenMemberIsExcluded()
    {
        var recipe = new Fake<Customer>();
        recipe.Without(customer => customer.Orders);

        var customer = recipe.Make(CreateFake());

        customer.Orders.Should().NotBeEmpty();
    }

    [Fact]
    public void With_LeavesOriginalRecipeUnchanged_WhenRuleIsAdded()
    {
        var recipe = new Fake<Customer>().With(customer => customer.Status, Status.Active);
        recipe.With(customer => customer.Status, Status.Closed);

        var customer = recipe.Make(CreateFake());

        customer.Status.Should().Be(Status.Active);
    }

    [Fact]
    public void WithType_LeavesOriginalRecipeUnchanged_WhenTypeRuleIsAdded()
    {
        var original = _inputs.DrawDouble(-90, 0);
        var replacement = _inputs.DrawDouble(1, 90);
        var recipe = new Fake<Address>().WithType(_ => original);
        recipe.WithType(_ => replacement);

        var address = recipe.Make(CreateFake());

        address.Latitude.Should().Be(original);
    }

    [Fact]
    public void WithType_SetsMember_WhenAutoFillCannotConstructType()
    {
        var sponsor = NoPublicConstructor.Create(_inputs.DrawText(TextLength));

        var membership = new Fake<Membership>()
            .WithType<NoPublicConstructor?>(_ => sponsor)
            .Make(CreateFake());

        membership.Sponsor.Should().BeSameAs(sponsor);
    }

    [Fact]
    public void CreateWith_LeavesOriginalRecipeUnchanged_WhenFactoryIsReplaced()
    {
        var original = _inputs.DrawText(TextLength);
        var replacement = _inputs.DrawText(TextLength);
        var recipe = new Fake<NoPublicConstructor>()
            .CreateWith(_ => NoPublicConstructor.Create(original));
        recipe.CreateWith(_ => NoPublicConstructor.Create(replacement));

        var item = recipe.Make(CreateFake());

        item.Name.Should().Be(original);
    }

    [Fact]
    public void Strict_LeavesOriginalRecipeUnchanged_WhenCalled()
    {
        var recipe = new Fake<Customer>();
        recipe.Strict();

        var act = () => recipe.Make(CreateFake());

        act.Should().NotThrow();
    }

    [Fact]
    public void Then_LeavesOriginalRecipeUnchanged_WhenFinishIsAdded()
    {
        var recipe = new Fake<Customer>().With(customer => customer.Status, Status.Active);
        recipe.Then((_, built) => built.Status = Status.Closed);

        var customer = recipe.Make(CreateFake());

        customer.Status.Should().Be(Status.Active);
    }

    [Fact]
    public void With_PassesObjectBuiltSoFar_WhenRuleReadsEarlierMember()
    {
        var customer = _customerRecipe
            .With(customer => customer.FirstName, fake => fake.Name.First())
            .With(customer => customer.LastName, (_, built) => built.FirstName)
            .Make(CreateFake());

        customer.LastName.Should().Be(customer.FirstName);
    }

    [Fact]
    public void With_AssignsFixedValue_WhenValueIsGiven()
    {
        var customer = _customerRecipe.Make(CreateFake());

        customer.Status.Should().Be(Status.Active);
    }

    [Fact]
    public void Make_FillsMembersWithoutRules_ByDefault()
    {
        var customer = _customerRecipe.Make(CreateFake());

        customer.Phone.Should().MatchRegex(Patterns.FictionalPhone);
    }

    [Fact]
    public void Make_ThrowsListingUnruledMembers_WhenStrict()
    {
        var recipe = _customerRecipe.Strict();

        var act = () => recipe.Make(CreateFake());

        act.Should().Throw<UnruledMembersException>()
            .Which.MemberNames.Should().BeEquivalentTo(
                nameof(Customer.FirstName),
                nameof(Customer.LastName),
                nameof(Customer.Email),
                nameof(Customer.Phone),
                nameof(Customer.Age),
                nameof(Customer.CreatedAt),
                nameof(Customer.DateOfBirth),
                nameof(Customer.HomeAddress),
                nameof(Customer.Orders),
                nameof(Customer.Scores));
    }

    [Fact]
    public void Make_ThrowsListingGetOnlyMembers_WhenStrictAndConstructorSetsThem()
    {
        var recipe = new Fake<Badge>()
            .Strict()
            .With(badge => badge.Code, _inputs.DrawText(TextLength));

        var act = () => recipe.Make(CreateFake());

        act.Should().Throw<UnruledMembersException>().Which.MemberNames.Should().Equal(nameof(Badge.Holder));
    }

    [Fact]
    public void Make_AppliesTypeRule_WhenStrictAndEveryOtherMemberIsCovered()
    {
        var coordinate = _inputs.DrawDouble(-90, 90);

        var address = new Fake<Address>()
            .Strict()
            .With(address => address.Street, fake => fake.Address.StreetAddress())
            .With(address => address.City, fake => fake.Address.City())
            .With(address => address.State, fake => fake.Address.StateAbbreviation())
            .With(address => address.ZipCode, fake => fake.Address.ZipCode())
            .WithType(_ => coordinate)
            .Make(CreateFake());

        address.Longitude.Should().Be(coordinate);
    }

    [Fact]
    public void Make_LeavesGetOnlyCollectionEmpty_WhenStrict()
    {
        var name = _inputs.DrawText(TextLength);

        var node = new Fake<TreeNode>()
            .Strict()
            .With(node => node.Name, name)
            .Without(node => node.Parent)
            .Make(CreateFake());

        node.Children.Should().BeEmpty();
    }

    [Fact]
    public void Without_KeepsConstructorValue_WhenAutoFillWouldFillMember()
    {
        var customer = _customerRecipe.Without(customer => customer.Orders).Make(CreateFake());

        customer.Orders.Should().BeEmpty();
    }

    [Fact]
    public void With_ReplacesEarlierRule_WhenMemberRepeats()
    {
        var id = _inputs.DrawInt(1000, 9999);

        var customer = _customerRecipe.With(customer => customer.Id, id).Make(CreateFake());

        customer.Id.Should().Be(id);
    }

    [Fact]
    public void With_ReadsLaterMember_WhenFixedValueIsReplaced()
    {
        var recipe = _customerRecipe
            .With(customer => customer.LastName, _inputs.DrawText(TextLength))
            .With(customer => customer.FirstName, _inputs.DrawText(TextLength));

        var customer = recipe
            .With(customer => customer.LastName, (_, built) => built.FirstName)
            .Make(CreateFake());

        customer.LastName.Should().Be(customer.FirstName);
    }

    [Fact]
    public void With_UpdatesDependentMember_WhenMemberItReadsIsSetLater()
    {
        var firstName = _inputs.DrawText(TextLength);
        var recipe = _customerRecipe.With(customer => customer.LastName, (_, built) => built.FirstName);

        var customer = recipe
            .With(customer => customer.FirstName, firstName)
            .Make(CreateFake());

        customer.LastName.Should().Be(firstName);
    }

    [Fact]
    public void With_KeepsOrder_WhenDependentRuleIsReplacedByAnother()
    {
        var recipe = _customerRecipe
            .With(customer => customer.LastName, (_, built) => built.FirstName)
            .With(customer => customer.Email, (_, built) => built.LastName);

        var customer = recipe
            .With(customer => customer.LastName, (_, built) => built.FirstName + built.Age)
            .Make(CreateFake());

        customer.Email.Should().Be(customer.LastName);
    }

    [Fact]
    public void With_SetsNull_WhenValueIsNullLiteral()
    {
        var customer = _customerRecipe
            .With(customer => customer.Phone, null)
            .Make(CreateFake());

        customer.Phone.Should().BeNull();
    }

    [Fact]
    public void With_CallsGenerator_WhenMemberIsObjectAndGeneratorIsVariable()
    {
        var payload = _inputs.DrawText(TextLength);
        Func<Fake, string> generate = _ => payload;

        var envelope = new Fake<Envelope>()
            .With(envelope => envelope.Payload, generate)
            .Make(CreateFake());

        envelope.Payload.Should().Be(payload);
    }

    [Fact]
    public void With_CallsGenerator_WhenMemberIsObjectAndGeneratorReadsObject()
    {
        var payload = _inputs.DrawText(TextLength);
        Func<Fake, Envelope, string> generate = (_, _) => payload;

        var envelope = new Fake<Envelope>()
            .With(envelope => envelope.Payload, generate)
            .Make(CreateFake());

        envelope.Payload.Should().Be(payload);
    }

    [Fact]
    public void With_SetsMember_WhenSetterIsPrivate()
    {
        var userName = _inputs.DrawText(TextLength);

        var account = new Fake<Account>().With(account => account.UserName, userName).Make(CreateFake());

        account.UserName.Should().Be(userName);
    }

    [Fact]
    public void With_SetsMember_WhenPropertyIsGetOnly()
    {
        var email = _inputs.DrawText(TextLength);

        var account = new Fake<Account>().With(account => account.Email, email).Make(CreateFake());

        account.Email.Should().Be(email);
    }

    [Fact]
    public void With_SetsMember_WhenPropertyIsInitOnly()
    {
        var notes = _inputs.DrawText(TextLength);

        var account = new Fake<Account>().With(account => account.Notes, notes).Make(CreateFake());

        account.Notes.Should().Be(notes);
    }

    [Fact]
    public void CreateWith_UsesFactory_WhenTypeHasNoPublicConstructor()
    {
        var name = _inputs.DrawText(TextLength);

        var item = new Fake<NoPublicConstructor>()
            .CreateWith(_ => NoPublicConstructor.Create(name))
            .Make(CreateFake());

        item.Name.Should().Be(name);
    }

    [Fact]
    public void CreateWith_KeepsFactoryValues_WhenMembersHaveNoRules()
    {
        var expected = new Product(
            _inputs.DrawText(TextLength),
            _inputs.DrawDecimal(1, 1000),
            _inputs.DrawText(TextLength),
            new Uri("https://example.com"));

        var product = new Fake<Product>().CreateWith(_ => expected with { }).Make(CreateFake());

        product.Should().Be(expected);
    }

    [Fact]
    public void With_OverridesConstructorValue_WhenTypeIsPositionalRecord()
    {
        var price = _inputs.DrawDecimal(1, 1000);

        var product = new Fake<Product>().With(product => product.Price, price).Make(CreateFake());

        product.Price.Should().Be(price);
    }

    [Fact]
    public void Make_AppliesNestedRecipe_WhenRuleCallsAnotherRecipe()
    {
        var quantity = _inputs.DrawInt(1, 100);
        var orders = new Fake<Order>().With(order => order.Quantity, quantity);

        var customer = _customerRecipe
            .With(customer => customer.Orders, fake => orders.Make(fake, 4))
            .Make(CreateFake());

        customer.Orders.Should().AllSatisfy(order => order.Quantity.Should().Be(quantity));
    }

    [Fact]
    public void Then_RunsAfterRules_ByDefault()
    {
        var customer = _customerRecipe
            .Then((_, built) => built.FirstName = built.LastName)
            .With(customer => customer.FirstName, fake => fake.Name.First())
            .Make(CreateFake());

        customer.FirstName.Should().Be(customer.LastName);
    }

    [Fact]
    public void With_Throws_WhenExpressionIsNotDirectMember()
    {
        var act = () => _customerRecipe.With(customer => customer.Email.Length, 3);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void With_Throws_WhenPropertyIsComputed()
    {
        var label = _inputs.DrawText(TextLength);

        var act = () => new Fake<Shelf>().With(shelf => shelf.Label, label);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void With_SetsMember_WhenLiteralIsWiderThanMemberType()
    {
        var shelf = new Fake<Shelf>().With(shelf => shelf.Level, 5).Make(CreateFake());

        shelf.Level.Should().Be(5);
    }

    [Fact]
    public void With_SetsMembers_WhenTypeIsStruct()
    {
        var coordinate = _inputs.DrawInt(int.MinValue, int.MaxValue);

        var point = new Fake<Point>()
            .With(point => point.X, coordinate)
            .With(point => point.Y, (_, built) => built.X)
            .Make(CreateFake());

        point.Y.Should().Be(coordinate);
    }
}
