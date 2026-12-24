namespace Ejafi.Lookalike.Tests;

public sealed class StableValueTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    private Fake CreateFake() => new(Reference.CreateClock(), _seed);

    [Fact]
    public void Make_KeepsOtherMemberValues_WhenTypeGainsMember()
    {
        var before = CreateFake().Make<ContactCard>();

        var after = CreateFake().Make<ContactCardWithPhone>();

        after.City.Should().Be(before.City);
    }

    [Fact]
    public void Make_KeepsOtherMemberValues_WhenRuleIsAdded()
    {
        var before = new Fake<Customer>().Make(CreateFake());

        var after = new Fake<Customer>()
            .With(customer => customer.Phone, fake => fake.Text.Paragraph())
            .Make(CreateFake());

        after.HomeAddress.Should().BeEquivalentTo(before.HomeAddress);
    }

    [Fact]
    public void Make_KeepsLaterObjects_WhenRuleIsAdded()
    {
        var before = new Fake<Customer>().Make(CreateFake(), 2);

        var after = new Fake<Customer>()
            .With(customer => customer.Phone, fake => fake.Text.Paragraph())
            .Make(CreateFake(), 2);

        after[1].Orders.Should().BeEquivalentTo(before[1].Orders);
    }

    [Fact]
    public void Make_KeepsLaterObjects_WhenGetOnlyCollectionIsExcluded()
    {
        var before = new Fake<TreeNode>().Make(CreateFake(), 2);

        var after = new Fake<TreeNode>()
            .Without(node => node.Children)
            .Make(CreateFake(), 2);

        after[1].Parent.Should().BeEquivalentTo(before[1].Parent);
    }

    [Fact]
    public void Make_KeepsLaterMemberValues_WhenCollectionRuleIsAdded()
    {
        var before = new Fake<Customer>().Make(CreateFake());

        var after = new Fake<Customer>()
            .With(customer => customer.Orders, fake => [.. fake.Make<Order>(5)])
            .Make(CreateFake());

        after.Scores.Should().BeEquivalentTo(before.Scores);
    }
}
