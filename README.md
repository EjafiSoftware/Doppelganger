# Doppelgänger

Doppelgänger fills .NET test objects with realistic values. It reads member names, so `Email` gets an e-mail address, `BillingPhone` gets a phone number, and `DateOfBirth` gets an adult's birthday, without any setup.

```sh
dotnet add package Doppelganger
```

```csharp
var clock = new FakeTimeProvider(new DateTimeOffset(2025, 6, 15, 0, 0, 0, TimeSpan.Zero));
var doppel = new Doppel(clock, seed: 42);
var customer = doppel.Make<Customer>();
var orders = doppel.Make<Order>(10);
```

`Make<T>()` handles classes, records, and structs, including positional records, `init` properties, nested objects, and collections. It throws `NoUsableConstructorException` for an interface, an abstract class, or a type without a public constructor.

Each test creates its own `Doppel`. `FakeTimeProvider` comes from the `Microsoft.Extensions.TimeProvider.Testing` package, and passing the clock your code under test reads keeps generated dates and the code's idea of now in step, including after `clock.Advance`.

## Setting the values a test checks

```csharp
static readonly Doppel<Customer> Customers = new Doppel<Customer>()
    .With(c => c.Id, d => d.Index + 1)
    .With(c => c.Email, (d, c) => d.Internet.Email(c.FirstName, c.LastName))
    .Without(c => c.Phone);

var customers = Customers.Make(doppel, 25);
var closed = Customers.With(c => c.Status, Status.Closed).Make(doppel);
```

A recipe still fills every member that doesn't have a rule, so you only write rules for the members your assertions read. The exception is a recipe with a `CreateWith` factory, which keeps the factory's values for those members. Every `With`, `WithType`, `Without`, `CreateWith`, `Strict`, and `Then` returns a new recipe, so a recipe can live in a static field and one test's extra rule doesn't reach another test. The seed, clock, and settings such as `CollectionSize` and `MaxDepth` come from the `Doppel` you pass to `Make`. `d.Index` is the object's zero-based position among the objects of its type that this `Doppel` has made, which works for sequential IDs.

Pass another recipe's `Make` to build a nested object, and call it with a count to build a collection.

```csharp
var doppel = new Doppel(clock) { CollectionSize = new(5) };
var customer = Customers
    .With(c => c.HomeAddress, Addresses.Make)
    .With(c => c.Orders, d => Orders.Make(d, 4))
    .Make(doppel);
```

`CollectionSize` applies to the collections that don't have a rule. `new(5)` puts exactly five items in each one, and `new(1, 10)` draws a size from that range.

Call `Strict()` when a property added later should fail the test instead of getting a random value. A strict recipe needs a `With` or a `Without` for every member, and `Make` throws `UnruledMembersException` with the names of the members that don't have one.

## Coming from Bogus

| Bogus | Doppelgänger |
| --- | --- |
| `new Faker<T>()` | `new Doppel<T>()` |
| `RuleFor` | `With` |
| `RuleForType` | `WithType` |
| `Ignore` | `Without` |
| `CustomInstantiator` | `CreateWith` |
| `FinishWith` | `Then` |
| `StrictMode(true)` | `Strict()` |
| `Generate()`, `Generate(n)`, `GenerateLazy` | `Make(doppel)`, `Make(doppel, n)`, `Stream(doppel)` |
| `UseSeed(n)` | `new Doppel(clock, n)` |
| `f.Lorem` | `d.Text` |
| `f.Random.Replace` | `d.Random.Pattern` |

A recipe without a `CreateWith` factory fills members that don't have a rule, where Bogus leaves them at their defaults. A recipe also doesn't change after it's built and doesn't hold a seed, so the `Doppel` you pass to `Make` decides the values.

## Snapshot tests

A snapshot test serializes a seeded object and compares it to an approved file, as Verify does. Each member draws from its own random stream, derived from the seed and the member's path, such as `Orders[2].Total`. Adding a property to `Customer` or a rule for `Orders` changes only that member's values, so the snapshot diff shows the new member and the approved values for every other member stay the same.

Relative dates such as `Past()` and `Birthday()` count from the clock's current time. A snapshot test needs a `FakeTimeProvider` fixed to a date, because `TimeProvider.System` changes the snapshot every time it runs.

## Replaying a failed run

A `Doppel` created without a seed draws a new one, so the test covers more data over time. Write `Seed` to the test output, and when the test fails, pass that seed to the constructor to get the same data back.

```csharp
var doppel = new Doppel(clock);
output.WriteLine($"seed: {doppel.Seed}");
```

## Dates and databases

Generated dates are UTC and in whole seconds, so they still compare equal after a round trip through PostgreSQL, which stores microseconds, or a default MySQL `DATETIME`, which stores whole seconds. A `DateTime` you pass in with `DateTimeKind.Unspecified` is read as UTC. A `DateTimeKind.Local` value throws `ArgumentException`, because it would produce different data on a CI runner in another time zone.

## Data that can't reach a real person

E-mail addresses use `example.com`, `example.net`, and `example.org`, which RFC 2606 reserves, so an integration test that sends mail can't reach a customer. Phone numbers use 555-0100 to 555-0199, the range reserved for fiction. Card, routing, and EAN-13 numbers pass their checksums, so they get past validation, and `FinanceModule.IsLuhnValid`, `FinanceModule.IsRoutingNumberValid`, and `CommerceModule.IsEan13Valid` check a value your code produced.

## Working on Doppelgänger

`dotnet test` runs the suite. Each test writes its seed to the output as `DOPPELGANGER_SEED=<n>`, and setting that environment variable replays the run.

`dotnet run -c Release --project benchmarks/Doppelganger.Benchmarks -- --filter "*"` measures time and allocations. It exits with an error when a benchmark fails or allocates more than its `AllocationLimit`.

CI runs the tests and benchmarks on every pull request, and both must pass before a merge to `main`. Timing doesn't fail the build, because shared runners are too noisy to compare.
