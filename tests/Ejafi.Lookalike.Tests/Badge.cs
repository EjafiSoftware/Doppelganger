namespace Ejafi.Lookalike.Tests;

public sealed class Badge(string holder, string code)
{
    public string Holder { get; } = holder;

    public string Code { get; } = code;
}
