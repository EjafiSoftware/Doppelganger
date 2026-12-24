namespace Ejafi.Lookalike.Tests;

public sealed class Upload
{
    public string FileName { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string AdminUserName { get; set; } = string.Empty;

    public string ClientIPAddress { get; set; } = string.Empty;

    public string AvatarUrl { get; set; } = string.Empty;

    public string[] Cities { get; set; } = [];

    public string[] Addresses { get; set; } = [];

    public DateTime SuspendedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public byte Age { get; set; }

    public short Year { get; set; }

    public byte BuildYear { get; set; }

    public int QuantityInStock { get; set; }

    public int AccountNumber { get; set; }
}
