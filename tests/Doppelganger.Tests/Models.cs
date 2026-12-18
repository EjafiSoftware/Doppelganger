namespace Doppelganger.Tests;

public enum Status { Active, Suspended, Closed }

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public int Age { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Status Status { get; set; }
    public Address? HomeAddress { get; set; }
    public List<Order> Orders { get; set; } = [];
    public Dictionary<string, int> Scores { get; set; } = [];
}

public class Address
{
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string ZipCode { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

public class Order
{
    public Guid Id { get; set; }
    public decimal Total { get; set; }
    public int Quantity { get; set; }
    public string Sku { get; set; } = "";
    public string[] Tags { get; set; } = [];
}

public record Product(string Name, decimal Price, string Category, Uri Url);

public class Account
{
    public string UserName { get; private set; } = "";
    public string Email { get; } = "";
    public string? Notes { get; init; }
}

public class TreeNode
{
    public string Name { get; set; } = "";
    public TreeNode? Parent { get; set; }
    public List<TreeNode> Children { get; } = [];
}

public class NoPublicConstructor
{
    private NoPublicConstructor() { }
    public string Name { get; set; } = "";
    public static NoPublicConstructor Create(string name) => new() { Name = name };
}

public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class WithFields
{
    public string Email = "";
    public int Count;
    public readonly int Fixed = 7;
}

public class ContactList
{
    public List<string> Emails { get; set; } = [];
    public string[] PhoneNumbers { get; set; } = [];
}
