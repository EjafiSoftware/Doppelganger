namespace Doppelganger;

/// <summary>Reports a type that Doppelganger can't construct, which a recipe can still build with <see cref="Doppel{T}.CreateWith"/>.</summary>
public sealed class NoUsableConstructorException : DoppelgangerException
{
    /// <summary>Reports that Doppelganger can't construct <paramref name="targetType"/>.</summary>
    public NoUsableConstructorException(Type targetType)
        : base($"Cannot create {targetType.FullName} because it doesn't have a public constructor that Doppelganger can call. Build it with Doppel<T>.CreateWith.")
    {
        TargetType = targetType;
    }

    /// <summary>The type that Doppelganger couldn't construct.</summary>
    public Type TargetType { get; }
}
