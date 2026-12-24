namespace Ejafi.Lookalike.Tests;

public sealed class Customer
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public int Age { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public Status Status { get; set; }

    public Address? HomeAddress { get; set; }

    public List<Order> Orders { get; set; } = [];

    public Dictionary<string, int> Scores { get; set; } = [];
}
