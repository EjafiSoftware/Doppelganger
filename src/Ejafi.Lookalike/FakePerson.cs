namespace Ejafi.Lookalike;

/// <summary>Holds a fake identity for a test that needs an e-mail, user name, and age that agree with the name and date of birth.</summary>
public sealed record FakePerson(
    string FirstName,
    string LastName,
    Gender Gender,
    string Email,
    string UserName,
    DateOnly DateOfBirth,
    int Age,
    string Phone,
    string StreetAddress,
    string City,
    string State,
    string ZipCode,
    string Company,
    string JobTitle)
{
    /// <summary>The first and last name separated by a space, for a display-name field.</summary>
    public string FullName => $"{FirstName} {LastName}";
}
