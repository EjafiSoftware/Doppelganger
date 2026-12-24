using Microsoft.Extensions.Time.Testing;

namespace Ejafi.Lookalike.Tests;

internal static class Reference
{
    public static readonly DateTime Date = new(2025, 6, 15, 0, 0, 0, DateTimeKind.Utc);

    public static readonly DateOnly Day = new(2025, 6, 15);

    public static FakeTimeProvider CreateClock() => new(new DateTimeOffset(Date));
}
