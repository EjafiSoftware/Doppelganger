using System.Collections.Immutable;

namespace Ejafi.Lookalike.Tests;

public sealed class Playlist
{
    public ImmutableArray<string> Songs { get; set; }

    public Queue<string> Upcoming { get; set; } = new();
}
