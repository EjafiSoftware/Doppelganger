namespace Ejafi.Lookalike.AutoFill;

internal sealed record IntegerRule(string[] Keys, Func<Fake, IntegerRange> FindRange)
{
    public IntegerRule(string[] keys, int min, int max)
        : this(keys, _ => new IntegerRange(min, max))
    {
    }
}
