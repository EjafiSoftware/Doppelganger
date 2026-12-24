namespace Ejafi.Lookalike.Tests;

public sealed class Coupon(string code)
{
    public string Code { get; init; } = code.ToLowerInvariant();
}
