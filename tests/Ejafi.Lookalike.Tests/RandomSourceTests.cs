namespace Ejafi.Lookalike.Tests;

public sealed class RandomSourceTests(ITestOutputHelper output)
{
    private const int SampleSize = 500;
    private const int ItemCount = 20;

    private readonly TestInputs _inputs = new(output);

    [Fact]
    public void Int_ReturnsSameSequence_WhenSeedIsRepeated()
    {
        var first = new RandomSource(_inputs.SubjectSeed);
        var second = new RandomSource(_inputs.SubjectSeed);

        var expected = Samples.Draw(SampleSize, () => first.Int());
        var actual = Samples.Draw(SampleSize, () => second.Int());

        actual.Should().Equal(expected);
    }

    [Fact]
    public void Guid_ReturnsSameValue_WhenSeedIsRepeated()
    {
        var expected = new RandomSource(_inputs.SubjectSeed).Guid();

        var actual = new RandomSource(_inputs.SubjectSeed).Guid();

        actual.Should().Be(expected);
    }

    [Fact]
    public void Int_ReturnsEveryValueInInclusiveRange_WhenDrawnRepeatedly()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var values = Samples.Draw(SampleSize, () => source.Int(3, 5));

        values.Should().BeSubsetOf([3, 4, 5]).And.Contain([3, 4, 5]);
    }

    [Fact]
    public void Long_ReturnsMaxValue_WhenRangeIsOnlyMaxValue()
    {
        var value = new RandomSource(_inputs.SubjectSeed).Long(long.MaxValue, long.MaxValue);

        value.Should().Be(long.MaxValue);
    }

    [Fact]
    public void Long_ReturnsBound_WhenRangeIsSingleValue()
    {
        var bound = _inputs.DrawLong();

        var value = new RandomSource(_inputs.SubjectSeed).Long(bound, bound);

        value.Should().Be(bound);
    }

    [Fact]
    public void Long_DoesNotThrow_WhenRangeIsAllOfInt64()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var act = () => source.Long(long.MinValue, long.MaxValue);

        act.Should().NotThrow();
    }

    [Fact]
    public void Long_StaysInRange_WhenMaxIsInt64MaxValue()
    {
        var value = new RandomSource(_inputs.SubjectSeed).Long(long.MaxValue - 1, long.MaxValue);

        value.Should().BeInRange(long.MaxValue - 1, long.MaxValue);
    }

    [Fact]
    public void Int_Throws_WhenMinExceedsMax()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var act = () => source.Int(5, 1);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Decimal_Throws_WhenMinExceedsMax()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var act = () => source.Decimal(2, 1);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Decimal_StaysInRange_WhenRangeIsGiven()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var values = Samples.Draw(SampleSize, () => source.Decimal(10m, 20m, 2));

        values.Should().AllSatisfy(value => value.Should().BeInRange(10m, 20m));
    }

    [Fact]
    public void Decimal_HasRequestedPlaces_WhenDecimalsAreGiven()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var values = Samples.Draw(SampleSize, () => source.Decimal(10m, 20m, 2));

        values.Should().AllSatisfy(value => value.Scale.Should().BeLessThanOrEqualTo(2));
    }

    [Fact]
    public void Pattern_ReplacesPlaceholders_WhenPatternHasPlaceholders()
    {
        var value = new RandomSource(_inputs.SubjectSeed).Pattern("??-###-**");

        value.Should().MatchRegex("^[A-Z]{2}-[0-9]{3}-[A-Z0-9]{2}$");
    }

    [Fact]
    public void Pattern_KeepsCharacterLiteral_WhenCharacterIsEscaped()
    {
        var value = new RandomSource(_inputs.SubjectSeed).Pattern(@"\#\?\*");

        value.Should().Be("#?*");
    }

    [Fact]
    public void Guid_IsVersion4_ByDefault()
    {
        var guid = new RandomSource(_inputs.SubjectSeed).Guid();

        guid.Version.Should().Be(4);
    }

    [Fact]
    public void PickMany_ReturnsEveryItem_WhenCountEqualsLength()
    {
        var items = Samples.Draw(ItemCount, () => _inputs.DrawInt(int.MinValue, int.MaxValue));

        var picked = new RandomSource(_inputs.SubjectSeed).PickMany(items, items.Count);

        picked.Should().BeEquivalentTo(items);
    }

    [Fact]
    public void Weighted_NeverPicksItem_WhenItsWeightIsZero()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var picks = Samples.Draw(SampleSize, () => source.Weighted([0, 1], [0, 1]));

        picks.Should().AllBeEquivalentTo(1);
    }

    [Fact]
    public void Shuffle_KeepsEveryItem_ByDefault()
    {
        var items = Samples.Draw(ItemCount, () => _inputs.DrawInt(int.MinValue, int.MaxValue));

        var shuffled = new RandomSource(_inputs.SubjectSeed).Shuffle(items);

        shuffled.Should().BeEquivalentTo(items);
    }

    [Fact]
    public void Pick_Throws_WhenListIsEmpty()
    {
        var source = new RandomSource(_inputs.SubjectSeed);

        var act = () => source.Pick(Array.Empty<int>());

        act.Should().Throw<ArgumentException>();
    }
}
