namespace Ejafi.Lookalike.Tests;

public sealed class Account
{
    public string UserName { get; private set; } = string.Empty;

    public string Email { get; } = string.Empty;

    public string? Notes { get; init; }
}
