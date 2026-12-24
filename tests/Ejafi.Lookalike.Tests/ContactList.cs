namespace Ejafi.Lookalike.Tests;

public sealed class ContactList
{
    public List<string> Emails { get; set; } = [];

    public IReadOnlyList<string> PhoneNumbers { get; set; } = [];
}
