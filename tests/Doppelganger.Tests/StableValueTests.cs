namespace Doppelganger.Tests;

public sealed class StableValueTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    private Doppel CreateDoppel() => new(Reference.CreateClock(), _seed);

    [Fact]
    public void Make_KeepsOtherMemberValues_WhenTypeGainsMember()
    {
        var before = CreateDoppel().Make<ContactCard>();

        var after = CreateDoppel().Make<ContactCardWithPhone>();

        after.City.Should().Be(before.City);
    }

    [Fact]
    public void Make_KeepsOtherMemberValues_WhenRuleIsAdded()
    {
        var before = new Doppel<Customer>().Make(CreateDoppel());

        var after = new Doppel<Customer>()
            .With(customer => customer.Phone, doppel => doppel.Text.Paragraph())
            .Make(CreateDoppel());

        after.HomeAddress.Should().BeEquivalentTo(before.HomeAddress);
    }

    [Fact]
    public void Make_KeepsLaterObjects_WhenRuleIsAdded()
    {
        var before = new Doppel<Customer>().Make(CreateDoppel(), 2);

        var after = new Doppel<Customer>()
            .With(customer => customer.Phone, doppel => doppel.Text.Paragraph())
            .Make(CreateDoppel(), 2);

        after[1].Orders.Should().BeEquivalentTo(before[1].Orders);
    }

    [Fact]
    public void Make_KeepsLaterObjects_WhenGetOnlyCollectionIsExcluded()
    {
        var before = new Doppel<TreeNode>().Make(CreateDoppel(), 2);

        var after = new Doppel<TreeNode>()
            .Without(node => node.Children)
            .Make(CreateDoppel(), 2);

        after[1].Parent.Should().BeEquivalentTo(before[1].Parent);
    }

    [Fact]
    public void Make_KeepsLaterMemberValues_WhenCollectionRuleIsAdded()
    {
        var before = new Doppel<Customer>().Make(CreateDoppel());

        var after = new Doppel<Customer>()
            .With(customer => customer.Orders, doppel => [.. doppel.Make<Order>(5)])
            .Make(CreateDoppel());

        after.Scores.Should().BeEquivalentTo(before.Scores);
    }
}
