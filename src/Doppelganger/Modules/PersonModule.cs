namespace Doppelganger;

/// <summary>
/// A coherent fake identity: the e-mail and user name are derived from the name,
/// and the date of birth matches the age.
/// </summary>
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
    /// <summary>First and last name.</summary>
    public string FullName => $"{FirstName} {LastName}";
}
