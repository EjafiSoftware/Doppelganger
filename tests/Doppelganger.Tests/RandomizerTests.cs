namespace Doppelganger.Tests;

public class RandomizerTests
{
    [Fact]
    public void Same_seed_produces_same_sequence()
    {
        var a = new Randomizer(123);
        var b = new Randomizer(123);
        Assert.Equal(Enumerable.Range(0, 50).Select(_ => a.Int(0, 1000)), Enumerable.Range(0, 50).Select(_ => b.Int(0, 1000)));
        Assert.Equal(a.Guid(), b.Guid());
        Assert.Equal(a.Replace("??-####"), b.Replace("??-####"));
    }

    [Fact]
    public void Int_respects_inclusive_bounds()
    {
        var r = new Randomizer(1);
        var values = Enumerable.Range(0, 2000).Select(_ => r.Int(3, 5)).ToHashSet();
        Assert.Equal([3, 4, 5], values.Order());
    }

    [Fact]
    public void Long_handles_full_range_and_single_value()
    {
        var r = new Randomizer(1);
        _ = r.Long(long.MinValue, long.MaxValue);
        Assert.Equal(long.MaxValue, r.Long(long.MaxValue, long.MaxValue));
        Assert.Equal(42, r.Long(42, 42));
        Assert.InRange(r.Long(long.MaxValue - 1, long.MaxValue), long.MaxValue - 1, long.MaxValue);
    }

    [Fact]
    public void Invalid_range_throws()
    {
        var r = new Randomizer(1);
        Assert.Throws<ArgumentOutOfRangeException>(() => r.Int(5, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => r.Decimal(2, 1));
    }

    [Fact]
    public void Decimal_stays_in_range_with_requested_precision()
    {
        var r = new Randomizer(9);
        for (var i = 0; i < 500; i++)
        {
            var value = r.Decimal(10m, 20m, 2);
            Assert.InRange(value, 10m, 20m);
            Assert.Equal(value, Math.Round(value, 2));
        }
    }

    [Fact]
    public void Replace_fills_placeholders_and_honors_escapes()
    {
        var value = new Randomizer(5).Replace(@"??-###-**-\#");
        Assert.Matches(@"^[A-Z]{2}-\d{3}-[A-Z0-9]{2}-#$", value);
    }

    [Fact]
    public void Guid_is_version_4()
    {
        var guid = new Randomizer(3).Guid();
        Assert.Equal(4, guid.Version);
        Assert.Equal('4', guid.ToString()[14]);
    }

    [Fact]
    public void PickMany_returns_distinct_items()
    {
        var picked = new Randomizer(2).PickMany([1, 2, 3, 4, 5], 5);
        Assert.Equal([1, 2, 3, 4, 5], picked.Order());
    }

    [Fact]
    public void Weighted_never_picks_zero_weight_items()
    {
        var r = new Randomizer(4);
        for (var i = 0; i < 500; i++)
        {
            Assert.NotEqual("never", r.Weighted(["never", "always"], [0, 1]));
        }
    }

    [Fact]
    public void Shuffle_keeps_all_items()
    {
        var shuffled = new Randomizer(8).Shuffle(Enumerable.Range(1, 20));
        Assert.Equal(Enumerable.Range(1, 20), shuffled.Order());
    }

    [Fact]
    public void Pick_from_empty_list_throws()
    {
        Assert.Throws<ArgumentException>(() => new Randomizer(1).Pick(Array.Empty<int>()));
    }
}
