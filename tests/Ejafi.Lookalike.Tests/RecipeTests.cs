using System.Collections.Immutable;

namespace Ejafi.Lookalike.Tests;

public sealed class RecipeTests(ITestOutputHelper output)
{
    private const int TextLength = 12;

    private static readonly Recipe<Customer> _customerRecipe = new Recipe<Customer>()
        .With(customer => customer.Id, generator => generator.Index + 1)
        .With(customer => customer.Status, Status.Active);

    private readonly TestInputs _inputs = new(output);

    private Generator CreateGenerator() => new(Reference.CreateClock(), _inputs.SubjectSeed);

    [Fact]
    public void Make_ReturnsEquivalentObject_WhenGeneratorSeedIsRepeated()
    {
        var first = _customerRecipe.Make(CreateGenerator());

        var second = _customerRecipe.Make(CreateGenerator());

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void Make_ReturnsEquivalentSequence_WhenGeneratorSeedIsRepeated()
    {
        var first = _customerRecipe.Make(CreateGenerator(), 3);

        var second = _customerRecipe.Make(CreateGenerator(), 3);

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public void Make_ReturnsRequestedCount_WhenCountIsGiven()
    {
        var count = _inputs.DrawInt(1, 10);

        var customers = new Recipe<Customer>().Make(CreateGenerator(), count);

        customers.Should().HaveCount(count);
    }

    [Fact]
    public void Make_ContinuesSequence_WhenGeneratorIsReused()
    {
        var generator = CreateGenerator();
        var recipe = new Recipe<Customer>();
        var first = recipe.Make(generator);

        var next = recipe.Make(generator);

        next.Should().NotBeEquivalentTo(first);
    }

    [Fact]
    public void Make_NumbersObjectsFromOne_WhenRuleUsesIndex()
    {
        var customers = _customerRecipe.Make(CreateGenerator(), 3);

        customers.Select(customer => customer.Id).Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Make_ContinuesNumbering_WhenGeneratorIsReused()
    {
        var generator = CreateGenerator();
        _customerRecipe.Make(generator);

        var next = _customerRecipe.Make(generator);

        next.Id.Should().Be(2);
    }

    [Fact]
    public void Make_KeepsOuterNumbering_WhenEarlierRuleMakesNestedObjects()
    {
        var orders = new Recipe<Order>();
        var recipe = new Recipe<Customer>()
            .With(customer => customer.Orders, generator => orders.Make(generator, 4))
            .With(customer => customer.Id, generator => generator.Index + 1);

        var customers = recipe.Make(CreateGenerator(), 2);

        customers.Select(customer => customer.Id).Should().Equal(1, 2);
    }

    [Fact]
    public void Make_FillsCollectionsWithGeneratorSize_WhenGeneratorSetsCollectionSize()
    {
        var size = _inputs.DrawInt(4, 10);
        var generator = new Generator(Reference.CreateClock(), _inputs.SubjectSeed)
        {
            CollectionSize = new(size),
        };

        var customer = _customerRecipe.Make(generator);

        customer.Orders.Should().HaveCount(size);
    }

    [Fact]
    public void Stream_ContinuesSequence_WhenEnumerated()
    {
        var customers = _customerRecipe.Stream(CreateGenerator()).Take(3);

        customers.Select(customer => customer.Id).Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Without_LeavesOriginalRecipeUnchanged_WhenMemberIsExcluded()
    {
        var recipe = new Recipe<Customer>();
        recipe.Without(customer => customer.Orders);

        var customer = recipe.Make(CreateGenerator());

        customer.Orders.Should().NotBeEmpty();
    }

    [Fact]
    public void With_LeavesOriginalRecipeUnchanged_WhenRuleIsAdded()
    {
        var recipe = new Recipe<Customer>().With(customer => customer.Status, Status.Active);
        recipe.With(customer => customer.Status, Status.Closed);

        var customer = recipe.Make(CreateGenerator());

        customer.Status.Should().Be(Status.Active);
    }

    [Fact]
    public void WithType_LeavesOriginalRecipeUnchanged_WhenTypeRuleIsAdded()
    {
        var original = _inputs.DrawDouble(-90, 0);
        var replacement = _inputs.DrawDouble(1, 90);
        var recipe = new Recipe<Address>().WithType(_ => original);
        recipe.WithType(_ => replacement);

        var address = recipe.Make(CreateGenerator());

        address.Latitude.Should().Be(original);
    }

    [Fact]
    public void WithType_SetsMember_WhenAutoFillCannotConstructType()
    {
        var stop = _inputs.DrawText(TextLength);

        var itinerary = new Recipe<Itinerary>()
            .WithType<ImmutableList<string>>(_ => [stop])
            .Make(CreateGenerator());

        itinerary.Stops.Should().Equal(stop);
    }

    [Fact]
    public void CreateWith_LeavesOriginalRecipeUnchanged_WhenFactoryIsReplaced()
    {
        var original = _inputs.DrawText(TextLength);
        var replacement = _inputs.DrawText(TextLength);
        var recipe = new Recipe<NoPublicConstructor>()
            .CreateWith(_ => NoPublicConstructor.Create(original));
        recipe.CreateWith(_ => NoPublicConstructor.Create(replacement));

        var item = recipe.Make(CreateGenerator());

        item.Name.Should().Be(original);
    }

    [Fact]
    public void Strict_LeavesOriginalRecipeUnchanged_WhenCalled()
    {
        var recipe = new Recipe<Customer>();
        recipe.Strict();

        var act = () => recipe.Make(CreateGenerator());

        act.Should().NotThrow();
    }

    [Fact]
    public void Then_LeavesOriginalRecipeUnchanged_WhenFinishIsAdded()
    {
        var recipe = new Recipe<Customer>().With(customer => customer.Status, Status.Active);
        recipe.Then((_, built) => built.Status = Status.Closed);

        var customer = recipe.Make(CreateGenerator());

        customer.Status.Should().Be(Status.Active);
    }

    [Fact]
    public void With_PassesObjectBuiltSoFar_WhenRuleReadsEarlierMember()
    {
        var customer = _customerRecipe
            .With(customer => customer.FirstName, generator => generator.Name.First())
            .With(customer => customer.LastName, (_, built) => built.FirstName)
            .Make(CreateGenerator());

        customer.LastName.Should().Be(customer.FirstName);
    }

    [Fact]
    public void With_AssignsFixedValue_WhenValueIsGiven()
    {
        var customer = _customerRecipe.Make(CreateGenerator());

        customer.Status.Should().Be(Status.Active);
    }

    [Fact]
    public void Make_FillsMembersWithoutRules_ByDefault()
    {
        var customer = _customerRecipe.Make(CreateGenerator());

        customer.Phone.Should().MatchRegex(Patterns.FictionalPhone);
    }

    [Fact]
    public void Make_ThrowsListingUnruledMembers_WhenStrict()
    {
        var recipe = _customerRecipe.Strict();

        var act = () => recipe.Make(CreateGenerator());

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
        var recipe = new Recipe<Badge>().Strict().With(badge => badge.Code, _inputs.DrawText(TextLength));

        var act = () => recipe.Make(CreateGenerator());

        act.Should().Throw<UnruledMembersException>().Which.MemberNames.Should().Equal(nameof(Badge.Holder));
    }

    [Fact]
    public void Make_AppliesTypeRule_WhenStrictAndEveryOtherMemberIsCovered()
    {
        var coordinate = _inputs.DrawDouble(-90, 90);

        var address = new Recipe<Address>()
            .Strict()
            .With(address => address.Street, generator => generator.Address.StreetAddress())
            .With(address => address.City, generator => generator.Address.City())
            .With(address => address.State, generator => generator.Address.StateAbbreviation())
            .With(address => address.ZipCode, generator => generator.Address.ZipCode())
            .WithType(_ => coordinate)
            .Make(CreateGenerator());

        address.Longitude.Should().Be(coordinate);
    }

    [Fact]
    public void Make_LeavesGetOnlyCollectionEmpty_WhenStrict()
    {
        var name = _inputs.DrawText(TextLength);

        var node = new Recipe<TreeNode>()
            .Strict()
            .With(node => node.Name, name)
            .Without(node => node.Parent)
            .Make(CreateGenerator());

        node.Children.Should().BeEmpty();
    }

    [Fact]
    public void Without_KeepsConstructorValue_WhenAutoFillWouldFillMember()
    {
        var customer = _customerRecipe.Without(customer => customer.Orders).Make(CreateGenerator());

        customer.Orders.Should().BeEmpty();
    }

    [Fact]
    public void With_ReplacesEarlierRule_WhenMemberRepeats()
    {
        var id = _inputs.DrawInt(1000, 9999);

        var customer = _customerRecipe.With(customer => customer.Id, id).Make(CreateGenerator());

        customer.Id.Should().Be(id);
    }

    [Fact]
    public void With_SetsMember_WhenSetterIsPrivate()
    {
        var userName = _inputs.DrawText(TextLength);

        var account = new Recipe<Account>().With(account => account.UserName, userName).Make(CreateGenerator());

        account.UserName.Should().Be(userName);
    }

    [Fact]
    public void With_SetsMember_WhenPropertyIsGetOnly()
    {
        var email = _inputs.DrawText(TextLength);

        var account = new Recipe<Account>().With(account => account.Email, email).Make(CreateGenerator());

        account.Email.Should().Be(email);
    }

    [Fact]
    public void With_SetsMember_WhenPropertyIsInitOnly()
    {
        var notes = _inputs.DrawText(TextLength);

        var account = new Recipe<Account>().With(account => account.Notes, notes).Make(CreateGenerator());

        account.Notes.Should().Be(notes);
    }

    [Fact]
    public void CreateWith_UsesFactory_WhenTypeHasNoPublicConstructor()
    {
        var name = _inputs.DrawText(TextLength);

        var item = new Recipe<NoPublicConstructor>()
            .CreateWith(_ => NoPublicConstructor.Create(name))
            .Make(CreateGenerator());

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

        var product = new Recipe<Product>().CreateWith(_ => expected with { }).Make(CreateGenerator());

        product.Should().Be(expected);
    }

    [Fact]
    public void With_OverridesConstructorValue_WhenTypeIsPositionalRecord()
    {
        var price = _inputs.DrawDecimal(1, 1000);

        var product = new Recipe<Product>().With(product => product.Price, price).Make(CreateGenerator());

        product.Price.Should().Be(price);
    }

    [Fact]
    public void Make_AppliesNestedRecipe_WhenRuleCallsAnotherRecipe()
    {
        var quantity = _inputs.DrawInt(1, 100);
        var orders = new Recipe<Order>().With(order => order.Quantity, quantity);

        var customer = _customerRecipe
            .With(customer => customer.Orders, generator => orders.Make(generator, 4))
            .Make(CreateGenerator());

        customer.Orders.Should().AllSatisfy(order => order.Quantity.Should().Be(quantity));
    }

    [Fact]
    public void Then_RunsAfterRules_ByDefault()
    {
        var customer = _customerRecipe
            .Then((_, built) => built.FirstName = built.LastName)
            .With(customer => customer.FirstName, generator => generator.Name.First())
            .Make(CreateGenerator());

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

        var act = () => new Recipe<Shelf>().With(shelf => shelf.Label, label);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void With_SetsMember_WhenLiteralIsWiderThanMemberType()
    {
        var shelf = new Recipe<Shelf>().With(shelf => shelf.Level, 5).Make(CreateGenerator());

        shelf.Level.Should().Be(5);
    }

    [Fact]
    public void With_SetsMembers_WhenTypeIsStruct()
    {
        var coordinate = _inputs.DrawInt(int.MinValue, int.MaxValue);

        var point = new Recipe<Point>()
            .With(point => point.X, coordinate)
            .With(point => point.Y, (_, built) => built.X)
            .Make(CreateGenerator());

        point.Y.Should().Be(coordinate);
    }
}
