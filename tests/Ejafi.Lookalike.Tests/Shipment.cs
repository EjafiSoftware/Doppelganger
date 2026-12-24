namespace Ejafi.Lookalike.Tests;

public sealed class Shipment
{
    public List<string> Tags { get; set; } = [];

    public Order[] Orders { get; set; } = [];
}
