namespace Ejafi.Lookalike.Tests;

public sealed class NoPublicConstructor
{
    private NoPublicConstructor()
    {
    }

    public string Name { get; set; } = string.Empty;

    public static NoPublicConstructor Create(string name) => new() { Name = name };
}
