using System.Collections.Immutable;

namespace Doppelganger.Tests;

public sealed class Itinerary
{
    public ImmutableList<string> Stops { get; set; } = [];
}
