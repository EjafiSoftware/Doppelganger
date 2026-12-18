# Doppelgänger

Realistic, reproducible fake data for .NET unit tests.

```csharp
var customer = new Doppel(seed: 42).Make<Customer>();
// Customer { Id = 16452, FirstName = "Lucas", Email = "willow.sanchez@example.com",
//            BillingPhone = "(525) 555-0108", Address = { City = "Silverton", State = "CO", ... }, ... }
```

- **Reproducible.** Seed a `Doppel` and you get the same data on every run and every machine.
- **Zero setup.** `Make<T>()` fills any class, record or struct, including nested objects and collections, choosing values from member names: `Email` gets an e-mail address, `Age` gets an age, `ZipCode` gets a ZIP code.
- **Precise when you need it.** `Doppel<T>` recipes let you control each member, with strict mode to catch properties you forgot.
- **Safe by default.** E-mails use the reserved `example.com/.net/.org` domains, and phone numbers use the fictional 555-0100–0199 range.
- **No dependencies.** Targets .NET 10.

## Install

```sh
dotnet add package Doppelganger
```

## Quick start: `Make<T>()`

```csharp
using Doppelganger;

var doppel = new Doppel(seed: 1234);

Customer customer = doppel.Make<Customer>();
List<Order> orders = doppel.MakeMany<Order>(10);
```

`Make<T>()`:

- uses the parameterless constructor, or else the public constructor with the most parameters (so positional records work);
- sets every public settable property and field, including `init` setters;
- fills get-only collections in place (`public List<Order> Orders { get; } = new();`);
- handles arrays, `List<T>`, `IEnumerable<T>`, `IReadOnlyList<T>`, `HashSet<T>`, dictionaries, enums, nullables, `Guid`, `DateOnly`, `TimeOnly`, `DateTimeOffset`, `Uri` and `byte[]`;
- stops at `MaxDepth` (default 3), so self-referencing types don't recurse forever.

```csharp
var doppel = new Doppel(seed: 1) { MaxDepth = 2, MinCollectionSize = 0, MaxCollectionSize = 5 };
```

## Recipes: `Doppel<T>`

When a test depends on specific values, describe them with a recipe:

```csharp
var customers = new Doppel<Customer>(seed: 7)
    .RuleFor(c => c.Id, d => d.Index + 1)                          // 1, 2, 3, ...
    .RuleFor(c => c.FirstName, d => d.Name.First())
    .RuleFor(c => c.LastName, d => d.Name.Last())
    .RuleFor(c => c.Email, (d, c) => d.Internet.Email(c.FirstName, c.LastName))
    .RuleFor(c => c.Status, Status.Active)                         // a fixed value
    .Generate(25);
```

Rules run in the order you add them, so a rule can read members set by earlier ones. Adding a rule for the same member again replaces the earlier one, which makes it easy to adjust a shared recipe in one test.

| Method | What it does |
| --- | --- |
| `RuleFor(x => x.Member, d => ...)` | Generates a value. |
| `RuleFor(x => x.Member, (d, x) => ...)` | Generates a value using the object built so far. |
| `RuleFor(x => x.Member, value)` | Assigns a fixed value. |
| `RuleForType<TProp>(d => ...)` | Applies to every member of type `TProp` without its own rule. |
| `AutoFill()` | Fills members that have no rule using `Make<T>()` logic. |
| `Ignore(x => x.Member)` | Leaves a member at its constructor value. |
| `Strict()` | Throws if a settable member has no rule (and isn't ignored). |
| `CreateWith(d => ...)` | Supplies the instance, for types without a usable constructor. |
| `FinishWith((d, x) => ...)` | Runs after all rules. |
| `Configure(d => ...)` | Adjusts the underlying `Doppel` (depth, collection sizes). |
| `UseSeed(n)` / `UseReferenceDate(dt)` / `Reset()` | Controls the sequence. |
| `Generate()` / `Generate(n)` / `Stream()` | Produces instances. A recipe also converts implicitly to `T`. |

Rules can set `private set`, `init` and get-only auto-properties, so you can generate immutable types too.

### Combining recipes

```csharp
var lines = new Doppel<OrderLine>().AutoFill()
    .RuleFor(l => l.Quantity, d => d.Random.Int(1, 5));

var orders = new Doppel<Order>()
    .AutoFill()
    .RuleFor(o => o.Lines, _ => lines.Generate(3));
```

### Strict mode

Strict mode catches a property someone adds later that your tests never set:

```csharp
new Doppel<Address>().Strict()
    .RuleFor(a => a.Street, d => d.Address.StreetAddress())
    .Generate();
// DoppelgangerException: Strict mode: Address has members without a rule: City, State, ZipCode.
```

## Generators

Every generator is available on a `Doppel` instance:

| Module | Examples |
| --- | --- |
| `Name` | `First(Gender?)`, `Last()`, `Full()`, `Prefix()`, `Suffix()`, `JobTitle()` |
| `Internet` | `Email()`, `EmailAt(domain)`, `UserName()`, `DomainName()`, `Url()`, `UrlWithPath()`, `Slug()`, `Ipv4()`, `Ipv6()`, `MacAddress()`, `Port()`, `Password(length)`, `UserAgent()` |
| `Address` | `StreetAddress()`, `SecondaryAddress()`, `City()`, `State()`, `StateAbbreviation()`, `ZipCode()`, `Country()`, `CountryCode()`, `Latitude()`, `Longitude()`, `FullAddress()` |
| `Phone` | `Number()`, `Number(pattern)`, `E164()`, `AreaCode()` |
| `Company` | `Name()`, `Suffix()`, `CatchPhrase()`, `Department()`, `Ein()` |
| `Commerce` | `ProductName()`, `Category()`, `Price()`, `Sku()`, `Color()`, `HexColor()`, `Ean13()` |
| `Finance` | `Amount()`, `CurrencyCode()`, `AccountNumber()`, `RoutingNumber()`, `CreditCardNumber()`, `Cvv()`, `CardExpiry()`, `IsLuhnValid()` |
| `Lorem` | `Word()`, `Words(n)`, `Sentence()`, `Sentences(n)`, `Paragraph()`, `Paragraphs(n)`, `Text(maxLength)` |
| `Date` | `Past()`, `Future()`, `Recent()`, `Soon()`, `Between()`, `PastOffset()`, `FutureOffset()`, `Birthday(minAge, maxAge)`, `TimeOfDay()`, `Duration()`, `Month()`, `Weekday()` |
| `Random` | `Int()`, `Long()`, `Double()`, `Decimal()`, `Bool()`, `Chance(p)`, `Pick()`, `PickMany()`, `Weighted()`, `Enum<T>()`, `Shuffle()`, `Digits()`, `Letters()`, `AlphaNumeric()`, `Hex()`, `Replace(pattern)`, `Guid()`, `Bytes()` |

Also on `Doppel`:

- `Person()` returns a `FakePerson` whose fields agree with each other: the e-mail and user name are built from the name, and the age matches the date of birth.
- `OrNull(value, probability)` sometimes returns `null` instead of the value, for testing null handling.

`Random.Replace` fills a pattern: `#` becomes a digit, `?` an uppercase letter, `*` a letter or digit, and `\` keeps the next character literal.

```csharp
d.Random.Replace("INV-####-??");   // "INV-4821-KX"
```

Card numbers pass the Luhn check, routing numbers pass the ABA checksum and EAN-13 barcodes have valid check digits, so they get past validators. None of them are real accounts.

## Reproducibility

Values come from a seeded `System.Random`, so a given seed always gives the same sequence.

Relative dates (`Past`, `Future`, `Birthday`) are measured from `ReferenceDate`, which defaults to the start of the current UTC day. To get identical dates on every day, set it too:

```csharp
var doppel = new Doppel(seed: 42, referenceDate: new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc));
```

A handy pattern when a randomized test fails: generate a seed, include it in the failure message, then hard-code it to reproduce the failure.

`Doppel` and `Doppel<T>` are not thread-safe. Create one per test, which is also what keeps tests independent.

## Name-aware defaults

`Make<T>()` and `AutoFill()` match member names without regard to case or underscores. When there's no exact match they fall back to the end of the name, so `BillingEmail` and `HomePhone` are recognized too.

| Member name | Value |
| --- | --- |
| `Email`, `EmailAddress` | `amelia.okafor@example.org` |
| `FirstName`, `LastName`, `Name`, `FullName` | People's names |
| `UserName`, `Login`, `Password` | User names, strong passwords |
| `Phone`, `Mobile`, `Fax` | `(415) 555-0142` |
| `Street`, `Address`, `City`, `State`, `ZipCode`, `Country` | US postal data |
| `Company`, `JobTitle`, `Department` | Corporate data |
| `Url`, `Website`, `Ip`, `Ipv6`, `Slug`, `Domain` | Internet data |
| `Title`, `Description`, `Notes`, `Bio`, `Comment` | Placeholder text |
| `Sku`, `Product`, `Category`, `Color`, `Currency` | Commerce data |
| `…Id` (string) | A GUID string |
| `Age` (int) | 18–90 |
| `Year`, `Month`, `Day`, `Rating`, `Quantity`, `…Count` | Values in sensible ranges |
| `Price`, `Amount`, `Total` (decimal) | Money with 2 decimal places |
| `Latitude`, `Longitude` | Valid coordinates |
| `DateOfBirth`, `BirthDate` | A birthday for an adult |
| `ExpiresAt`, `DueDate`, `EndDate` | A future date |
| Other dates | A past date |

## Building

```sh
dotnet build
dotnet test
```

## License

MIT
