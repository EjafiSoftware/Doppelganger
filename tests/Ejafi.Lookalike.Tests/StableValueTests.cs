namespace Ejafi.Lookalike.Tests;

public sealed class StableValueTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    private Generator CreateGenerator() => new(Reference.CreateClock(), _seed);

    [Fact]
    public void Make_KeepsOtherMemberValues_WhenTypeGainsMember()
    {
        var before = CreateGenerator().Make<ContactCard>();

        var after = CreateGenerator().Make<ContactCardWithPhone>();

        after.City.Should().Be(before.City);
    }

    [Fact]
    public void Make_KeepsOtherMemberValues_WhenRuleIsAdded()
    {
        var before = new Recipe<Customer>().Make(CreateGenerator());

        var after = new Recipe<Customer>()
            .With(customer => customer.Phone, generator => generator.Text.Paragraph())
            .Make(CreateGenerator());

        after.HomeAddress.Should().BeEquivalentTo(before.HomeAddress);
    }

    [Fact]
    public void Make_KeepsLaterObjects_WhenRuleIsAdded()
    {
        var before = new Recipe<Customer>().Make(CreateGenerator(), 2);

        var after = new Recipe<Customer>()
            .With(customer => customer.Phone, generator => generator.Text.Paragraph())
            .Make(CreateGenerator(), 2);

        after[1].Orders.Should().BeEquivalentTo(before[1].Orders);
    }

    [Fact]
    public void Make_KeepsLaterObjects_WhenGetOnlyCollectionIsExcluded()
    {
        var before = new Recipe<TreeNode>().Make(CreateGenerator(), 2);

        var after = new Recipe<TreeNode>()
            .Without(node => node.Children)
            .Make(CreateGenerator(), 2);

        after[1].Parent.Should().BeEquivalentTo(before[1].Parent);
    }

    [Fact]
    public void Make_KeepsLaterMemberValues_WhenCollectionRuleIsAdded()
    {
        var before = new Recipe<Customer>().Make(CreateGenerator());

        var after = new Recipe<Customer>()
            .With(customer => customer.Orders, generator => [.. generator.Make<Order>(5)])
            .Make(CreateGenerator());

        after.Scores.Should().BeEquivalentTo(before.Scores);
    }
}
