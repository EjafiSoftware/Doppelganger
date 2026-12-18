namespace Doppelganger.Tests;

public class MakeTests
{
    private static readonly DateTime Reference = new(2025, 6, 15, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Make_fills_members_with_name_aware_values()
    {
        var customer = new Doppel(1, Reference).Make<Customer>();

        Assert.NotEqual(0, customer.Id);
        Assert.Matches("@example\\.(com|net|org)$", customer.Email);
        Assert.False(string.IsNullOrWhiteSpace(customer.FirstName));
        Assert.Matches(@"^\(\d{3}\) 555-01\d{2}$", customer.Phone);
        Assert.InRange(customer.Age, 18, 90);
        Assert.True(customer.CreatedAt <= Reference);
        Assert.True(customer.DateOfBirth <= DateOnly.FromDateTime(Reference).AddYears(-18));
        Assert.NotNull(customer.HomeAddress);
        Assert.Matches(@"^\d{5}$", customer.HomeAddress.ZipCode);
        Assert.Matches("^[A-Z]{2}$", customer.HomeAddress.State);
        Assert.InRange(customer.HomeAddress.Latitude, -90, 90);
        Assert.InRange(customer.Orders.Count, 1, 3);
        Assert.All(customer.Orders, o =>
        {
            Assert.NotEqual(Guid.Empty, o.Id);
            Assert.InRange(o.Total, 1m, 1000m);
            Assert.Matches(@"^[A-Z]{3}-\d{5}$", o.Sku);
            Assert.NotEmpty(o.Tags);
        });
        Assert.NotEmpty(customer.Scores);
    }

    [Fact]
    public void Make_is_reproducible_with_a_seed()
    {
        var a = new Doppel(42, Reference).Make<Customer>();
        var b = new Doppel(42, Reference).Make<Customer>();
        Assert.Equal(a.Email, b.Email);
        Assert.Equal(a.Orders.Select(o => o.Id), b.Orders.Select(o => o.Id));
    }

    [Fact]
    public void Make_uses_the_widest_constructor_for_records()
    {
        var product = new Doppel(3).Make<Product>();
        Assert.False(string.IsNullOrEmpty(product.Name));
        Assert.True(product.Price > 0);
        Assert.True(product.Url.IsAbsoluteUri);
    }

    [Fact]
    public void Make_handles_self_referencing_types_without_overflow()
    {
        var doppel = new Doppel(5) { MaxDepth = 2 };
        var node = doppel.Make<TreeNode>();
        Assert.NotNull(node.Parent);
        Assert.NotEmpty(node.Children); // get-only collection is filled in place

        var depth = 0;
        for (var current = node; current is not null; current = current.Parent)
        {
            depth++;
        }

        Assert.InRange(depth, 1, 4);
    }

    [Fact]
    public void Collection_size_is_configurable()
    {
        var doppel = new Doppel(6) { MaxCollectionSize = 5, MinCollectionSize = 5 };
        Assert.Equal(5, doppel.Make<List<int>>().Count);
        Assert.Equal(5, doppel.Make<int[]>().Length);
        Assert.Equal(5, doppel.Make<HashSet<Guid>>().Count);
        Assert.Equal(5, doppel.Make<IReadOnlyDictionary<Guid, string>>().Count);
    }

    [Fact]
    public void Make_creates_primitives_and_structs()
    {
        var doppel = new Doppel(7);
        Assert.NotEqual(Guid.Empty, doppel.Make<Guid>());
        Assert.False(string.IsNullOrEmpty(doppel.Make<string>()));
        var point = doppel.Make<Point>();
        Assert.True(point.X != 0 || point.Y != 0);
        Assert.Contains(doppel.Make<Status>(), Enum.GetValues<Status>());
        Assert.NotNull(doppel.Make<int?>());
    }

    [Fact]
    public void Make_fills_public_fields_but_not_readonly_ones()
    {
        var item = new Doppel(8).Make<WithFields>();
        Assert.Contains("@", item.Email);
        Assert.NotEqual(0, item.Count);
        Assert.Equal(7, item.Fixed);
    }

    [Fact]
    public void Make_reports_types_it_cannot_construct()
    {
        var ex = Assert.Throws<DoppelgangerException>(() => new Doppel(1).Make<NoPublicConstructor>());
        Assert.Contains("CreateWith", ex.Message);
    }

    [Fact]
    public void Collection_elements_use_the_singular_member_name()
    {
        var holder = new Doppel(11).Make<ContactList>();
        Assert.All(holder.Emails, e => Assert.Matches("@example\\.(com|net|org)$", e));
        Assert.All(holder.PhoneNumbers, p => Assert.Matches(@"555-01\d{2}$", p));
    }

    [Fact]
    public void MakeMany_returns_distinct_objects()
    {
        var customers = new Doppel(9).MakeMany<Customer>(5);
        Assert.Equal(5, customers.Count);
        Assert.Equal(5, customers.Select(c => c.Email).Distinct().Count());
    }
}
