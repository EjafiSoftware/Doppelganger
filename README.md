# Lookalike

Lookalike fills .NET test objects with realistic values. It matches whole words at the end of a member name, so `Email` gets an e-mail address and `ClientIpAddress` gets an IP address without any setup.

```sh
dotnet add package Ejafi.Lookalike
```

```csharp
var clock = new FakeTimeProvider(new DateTimeOffset(2025, 6, 15, 0, 0, 0, TimeSpan.Zero));
var fake = new Fake(clock, seed: 42);
var customer = fake.Make<Customer>();
var orders = fake.Make<Order>(10);
```

`Make<T>()` handles classes, records, and structs, including `init` properties, nested objects, and collections. It throws `NoUsableConstructorException` for an interface, an abstract class, or a type without a public constructor.

Create a `Fake` in each test, and pass it the clock your code under test reads so generated dates agree with the code's current time. `FakeTimeProvider` comes from the `Microsoft.Extensions.TimeProvider.Testing` package.

## Setting the values a test checks

```csharp
static readonly Fake<Customer> Customers = new Fake<Customer>()
    .With(c => c.Id, f => f.Index + 1)
    .With(c => c.Email, (f, c) => f.Internet.Email(c.FirstName, c.LastName))
    .Without(c => c.Phone);

var customers = Customers.Make(fake, 25);
var closed = Customers.With(c => c.Status, Status.Closed).Make(fake);
```

- **Members without a rule** still get generated values, unless the recipe has a `CreateWith` factory, which keeps the factory's values.
- **Recipes are immutable.** Every method that changes a recipe returns a new one, so tests can share one in a static field. The seed, clock, `CollectionSize`, and `MaxDepth` come from the `Fake` you pass to `Make`.
- **Rules that read the object**, such as the one for `Email`, run after the rules that don't, so `Email` uses a `FirstName` rule added later.
- **`f.Index`** is the object's zero-based position among the objects of its type that this `Fake` has made. Nested objects that Lookalike fills in on its own don't count.
- **`Strict()`** makes `Make` throw `UnruledMembersException` when a member doesn't have a rule or a `Without`, so a property added later fails the test.

Pass another recipe's `Make` to build a nested object, and call it with a count to build a collection.

```csharp
var fake = new Fake(clock) { CollectionSize = new(5) };
var customer = Customers
    .With(c => c.HomeAddress, Addresses.Make)
    .With(c => c.Orders, f => Orders.Make(f, 4))
    .Make(fake);
```

`CollectionSize` applies to collections without a rule. `new(5)` means exactly five items, and `new(1, 10)` draws a size from that range.

## Coming from Bogus

| Bogus | Lookalike |
| --- | --- |
| `new Faker<T>()` | `new Fake<T>()` |
| `RuleFor` | `With` |
| `RuleForType` | `WithType` |
| `Ignore` | `Without` |
| `CustomInstantiator` | `CreateWith` |
| `FinishWith` | `Then` |
| `StrictMode(true)` | `Strict()` |
| `Generate()`, `Generate(n)`, `GenerateLazy` | `Make(fake)`, `Make(fake, n)`, `Stream(fake)` |
| `UseSeed(n)` | `new Fake(clock, n)` |
| `f.Lorem` | `f.Text` |
| `f.Random.Replace` | `f.Random.Pattern` |

Bogus leaves members without a rule at their defaults, and Lookalike fills them unless the recipe has a `CreateWith` factory.

## Snapshot tests

Each member draws from its own random stream, derived from the seed and the member's path, such as `Orders[2].Total`. Adding a property or a rule changes only that member's values, so the rest of an approved snapshot stays the same.

Use a fixed seed and a `FakeTimeProvider` set to a fixed date. Relative dates such as `Past()` and `Birthday()` count from the clock's current time, so `TimeProvider.System` changes the snapshot on every run.

## Replaying a failed run

A `Fake` created without a seed draws a new one. Write `Seed` to the test output, and pass it to the constructor to get the same data back.

```csharp
var fake = new Fake(clock);
output.WriteLine($"seed: {fake.Seed}");
```

## Dates and databases

Generated dates are UTC and in whole seconds, so they compare equal after a round trip through PostgreSQL or a default MySQL `DATETIME`. A `DateTime` you pass in with `DateTimeKind.Unspecified` is read as UTC. `DateTimeKind.Local` throws `ArgumentException`, because it would produce different data in another time zone.

## Data that can't reach a real person

| Value | Source |
| --- | --- |
| E-mail addresses, URLs, and domain names | `example.com`, `example.net`, and `example.org`, which RFC 2606 reserves |
| Phone numbers | 555-0100 to 555-0199, the range reserved for fiction |
| Card numbers | The nine [test cards that Stripe publishes](https://docs.stripe.com/testing), so set your own when each object needs a different one |

Routing numbers, IBANs, account numbers, and IP addresses are random, so they can match real ones.

Card, routing, IBAN, and EAN-13 numbers pass their checksums. `FinanceModule.IsLuhnValid`, `FinanceModule.IsRoutingNumberValid`, and `CommerceModule.IsEan13Valid` check a value your code produced.

## Working on Lookalike

`dotnet test` runs the suite. Each test writes its seed to the output as `LOOKALIKE_SEED=<n>`, and setting that environment variable replays the run.

`dotnet run -c Release --project benchmarks/Ejafi.Lookalike.Benchmarks -- --filter "*"` measures time and allocations. It exits with an error when a benchmark fails or allocates more than its `AllocationLimit`.

CI runs the tests and benchmarks on every pull request, and both must pass before a merge to `main`. Timing doesn't fail the build, because shared runners are too noisy to compare.
