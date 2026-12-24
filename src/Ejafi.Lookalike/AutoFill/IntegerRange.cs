namespace Ejafi.Lookalike.AutoFill;

internal readonly record struct IntegerRange(int Min, int Max)
{
    public bool FitsIn(IntegerRange other) => Min >= other.Min && Max <= other.Max;
}
