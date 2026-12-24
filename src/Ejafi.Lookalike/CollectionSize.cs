namespace Ejafi.Lookalike;

/// <summary>Limits how many items <see cref="Generator.Make{T}()"/> puts in each collection.</summary>
public readonly record struct CollectionSize
{
    /// <summary>Puts exactly <paramref name="size"/> items in each collection.</summary>
    public CollectionSize(int size)
        : this(size, size)
    {
    }

    /// <summary>Draws each collection's size from an inclusive range.</summary>
    public CollectionSize(int min, int max)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(min);
        ArgumentOutOfRangeException.ThrowIfLessThan(max, min);
        Min = min;
        Max = max;
    }

    /// <summary>The fewest items in a collection.</summary>
    public int Min { get; }

    /// <summary>The most items in a collection.</summary>
    public int Max { get; }
}
