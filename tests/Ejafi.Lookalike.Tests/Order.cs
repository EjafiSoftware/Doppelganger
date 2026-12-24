namespace Ejafi.Lookalike.Tests;

public sealed class Order
{
    public Guid Id { get; set; }

    public decimal Total { get; set; }

    public int Quantity { get; set; }

    public string Sku { get; set; } = string.Empty;

    public IReadOnlyList<string> Tags { get; set; } = [];
}
