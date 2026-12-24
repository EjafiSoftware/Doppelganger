using System.Collections.Immutable;

namespace Ejafi.Lookalike.Tests;

public sealed class FailureTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    private Fake CreateFake() => new(Reference.CreateClock(), _seed);

    [Fact]
    public void Make_ReportsMemberPath_WhenNestedConstructorThrows()
    {
        var act = () => CreateFake().Make<Wallet>();

        act.Should().Throw<LookalikeException>().Which.MemberPath.Should().Be("Wallet.Vouchers[0]");
    }

    [Fact]
    public void Make_KeepsOriginalException_WhenConstructorThrows()
    {
        var act = () => CreateFake().Make<Voucher>();

        act.Should().Throw<LookalikeException>().Which.InnerException.Should().BeOfType<ArgumentException>();
    }

    [Fact]
    public void Make_ReportsMemberPath_WhenSetterThrows()
    {
        var act = () => CreateFake().Make<Thermostat>();

        act.Should().Throw<LookalikeException>().Which.MemberPath.Should().Be("Thermostat.Target");
    }

    [Fact]
    public void Make_KeepsOriginalException_WhenRuleSetterThrows()
    {
        var recipe = new Fake<Thermostat>().With(thermostat => thermostat.Target, fake => fake.Random.Int());

        var act = () => recipe.Make(CreateFake());

        act.Should().Throw<LookalikeException>().Which.InnerException.Should().BeOfType<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Make_ReportsMemberPath_WhenGetterThrows()
    {
        var act = () => CreateFake().Make<Ledger>();

        act.Should().Throw<LookalikeException>().Which.MemberPath.Should().Be("Ledger.Entries");
    }

    [Fact]
    public void Make_ReportsMemberPath_WhenArrayHasTwoDimensions()
    {
        var act = () => CreateFake().Make<Board>();

        act.Should().Throw<LookalikeException>().Which.MemberPath.Should().Be("Board.Cells");
    }

    [Fact]
    public void Make_ReportsMemberPath_WhenEnumHasNoValues()
    {
        var act = () => CreateFake().Make<Placeholder>();

        act.Should().Throw<LookalikeException>().Which.MemberPath.Should().Be("Placeholder.Kind");
    }

    [Fact]
    public void Make_ReportsMemberPath_WhenMemberHasNoUsableConstructor()
    {
        var act = () => CreateFake().Make<Membership>();

        act.Should().Throw<NoUsableConstructorException>().Which.MemberPath.Should().Be("Membership.Sponsor");
    }

    [Fact]
    public void Make_ThrowsNoUsableConstructor_WhenTypeIsImmutableDictionary()
    {
        var act = () => CreateFake().Make<ImmutableDictionary<string, int>>();

        act.Should().Throw<NoUsableConstructorException>();
    }

    [Fact]
    public void Make_ReportsRecipeType_WhenAutoFilledMemberFails()
    {
        var act = () => new Fake<Membership>().Make(CreateFake());

        act.Should().Throw<NoUsableConstructorException>().Which.MemberPath.Should().Be("Membership.Sponsor");
    }

    [Fact]
    public void Make_ReportsNoMemberPath_WhenRootTypeFailsAfterMemberFailed()
    {
        var nested = () => CreateFake().Make<Membership>();
        nested.Should().Throw<NoUsableConstructorException>();

        var act = () => new Fake<NoPublicConstructor>().Make(CreateFake());

        act.Should().Throw<NoUsableConstructorException>().Which.MemberPath.Should().BeNull();
    }
}
