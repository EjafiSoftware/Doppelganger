using System.Collections.Immutable;

namespace Ejafi.Lookalike.Tests;

public sealed class Itinerary
{
    public ImmutableList<string> Stops { get; set; } = [];
}
