namespace Ejafi.Lookalike.Tests;

public sealed class Shelf
{
    public short Level { get; set; }

    public string Label => $"Level {Level}";
}
