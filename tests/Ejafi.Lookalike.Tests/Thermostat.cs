namespace Ejafi.Lookalike.Tests;

public sealed class Thermostat
{
    public int Target
    {
        get;
        set => throw new ArgumentOutOfRangeException(nameof(value), field, "Every target is rejected.");
    }
}
