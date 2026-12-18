namespace Doppelganger.Tests;

public class RecipeTests
{
    private static readonly DateTime Reference = new(2025, 6, 15, 0, 0, 0, DateTimeKind.Utc);

    private static Doppel<Customer> CustomerRecipe(int seed = 10) =>
        new Doppel<Customer>(seed, Reference)
            .RuleFor(c => c.Id, d => d.Index + 1)
            .RuleFor(c => c.FirstName, d => d.Name.First())
            .RuleFor(c => c.LastName, d => d.Name.Last())
            .RuleFor(c => c.Email, (d, c) => d.Internet.Email(c.FirstName, c.LastName))
            .RuleFor(c => c.Status, Status.Active);

    [Fact]
    public void Rules_are_applied_in_order_and_can_read_earlier_members()
    {
        var customers = CustomerRecipe().Generate(20);

        Assert.Equal(Enumerable.Range(1, 20), customers.Select(c => c.Id));
        Assert.All(customers, c =>
        {
            Assert.Equal(Status.Active, c.Status);
            Assert.EndsWith(c.Email[c.Email.IndexOf('@')..], c.Email);
        });
    }

    [Fact]
    public void Without_autofill_unruled_members_keep_their_defaults()
    {
        var customer = CustomerRecipe().Generate();
        Assert.Null(customer.Phone);
        Assert.Null(customer.HomeAddress);
        Assert.Empty(customer.Orders);
    }

    [Fact]
    public void AutoFill_fills_the_rest_while_rules_win()
    {
        var customer = CustomerRecipe().AutoFill().Generate();
        Assert.Equal(1, customer.Id);
        Assert.Equal(Status.Active, customer.Status);
        Assert.NotNull(customer.Phone);
        Assert.NotNull(customer.HomeAddress);
        Assert.NotEmpty(customer.Orders);
    }

    [Fact]
    public void Same_seed_gives_same_sequence_and_reset_restarts_it()
    {
        var recipe = CustomerRecipe(seed: 99);
        var first = recipe.Generate(3).Select(c => c.Email).ToList();
        var next = recipe.Generate(3).Select(c => c.Email).ToList();
        recipe.Reset();
        var again = recipe.Generate(3).Select(c => c.Email).ToList();

        Assert.NotEqual(first, next);
        Assert.Equal(first, again);
        Assert.Equal(first, CustomerRecipe(seed: 99).Generate(3).Select(c => c.Email));
    }

    [Fact]
    public void Strict_mode_names_members_without_rules()
    {
        var ex = Assert.Throws<DoppelgangerException>(() => CustomerRecipe().Strict().Generate());
        Assert.Contains("Phone", ex.Message);
        Assert.Contains("HomeAddress", ex.Message);
        Assert.DoesNotContain("Email", ex.Message);
    }

    [Fact]
    public void Strict_mode_passes_when_everything_is_ruled_or_ignored()
    {
        var address = new Doppel<Address>(1)
            .Strict()
            .RuleFor(a => a.Street, d => d.Address.StreetAddress())
            .RuleFor(a => a.City, d => d.Address.City())
            .RuleFor(a => a.State, d => d.Address.StateAbbreviation())
            .RuleFor(a => a.ZipCode, d => d.Address.ZipCode())
            .RuleForType(d => d.Address.Latitude())
            .Generate();

        Assert.NotEqual(0, address.Latitude);
        Assert.NotEqual(0, address.Longitude);
    }

    [Fact]
    public void Ignore_keeps_the_constructor_value_even_with_autofill()
    {
        var customer = new Doppel<Customer>(1).AutoFill().Ignore(c => c.Orders).Generate();
        Assert.Empty(customer.Orders);
    }

    [Fact]
    public void Later_rule_for_same_member_replaces_earlier_one()
    {
        var customer = CustomerRecipe().RuleFor(c => c.Id, 500).Generate();
        Assert.Equal(500, customer.Id);
    }

    [Fact]
    public void Rules_can_set_private_init_and_get_only_members()
    {
        var account = new Doppel<Account>(1)
            .RuleFor(a => a.UserName, "neo")
            .RuleFor(a => a.Email, "neo@example.com")
            .RuleFor(a => a.Notes, "follow the white rabbit")
            .Generate();

        Assert.Equal("neo", account.UserName);
        Assert.Equal("neo@example.com", account.Email);
        Assert.Equal("follow the white rabbit", account.Notes);
    }

    [Fact]
    public void CreateWith_supports_types_without_public_constructors()
    {
        var item = new Doppel<NoPublicConstructor>(1)
            .CreateWith(d => NoPublicConstructor.Create(d.Lorem.Word()))
            .Generate();
        Assert.False(string.IsNullOrEmpty(item.Name));
    }

    [Fact]
    public void Records_can_be_generated_and_overridden()
    {
        var product = new Doppel<Product>(1)
            .RuleFor(p => p.Price, d => d.Commerce.Price(5, 10))
            .Generate();
        Assert.InRange(product.Price, 5m, 10m);
        Assert.False(string.IsNullOrEmpty(product.Category));
    }

    [Fact]
    public void Recipes_compose()
    {
        var orders = new Doppel<Order>(2).AutoFill().RuleFor(o => o.Quantity, d => d.Random.Int(1, 3));
        var customer = CustomerRecipe().RuleFor(c => c.Orders, _ => orders.Generate(4)).Generate();
        Assert.Equal(4, customer.Orders.Count);
        Assert.All(customer.Orders, o => Assert.InRange(o.Quantity, 1, 3));
    }

    [Fact]
    public void FinishWith_runs_after_rules()
    {
        var customer = CustomerRecipe()
            .FinishWith((_, c) => c.Email = c.Email.ToUpperInvariant())
            .Generate();
        Assert.Equal(customer.Email.ToUpperInvariant(), customer.Email);
    }

    [Fact]
    public void Stream_and_implicit_conversion_generate_on_demand()
    {
        var recipe = CustomerRecipe();
        Assert.Equal([1, 2, 3], recipe.Stream().Take(3).Select(c => c.Id));
        Customer next = recipe;
        Assert.Equal(4, next.Id);
    }

    [Fact]
    public void Configure_controls_autofill_collection_size()
    {
        var customer = new Doppel<Customer>(3)
            .Configure(d => { d.MaxCollectionSize = 6; d.MinCollectionSize = 6; })
            .AutoFill()
            .Generate();
        Assert.Equal(6, customer.Orders.Count);
    }

    [Fact]
    public void Rule_with_non_member_expression_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new Doppel<Customer>().RuleFor(c => c.Email.Length, 3));
    }

    [Fact]
    public void Structs_can_be_generated()
    {
        var point = new Doppel<Point>(1).RuleFor(p => p.X, 3).RuleFor(p => p.Y, (_, p) => p.X * 2).Generate();
        Assert.Equal(3, point.X);
        Assert.Equal(6, point.Y);
    }
}
