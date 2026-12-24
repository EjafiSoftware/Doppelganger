namespace Ejafi.Lookalike.Tests;

public sealed class Voucher
{
    public Voucher(string code)
    {
        throw new ArgumentException("Every code is rejected.", nameof(code));
    }
}
