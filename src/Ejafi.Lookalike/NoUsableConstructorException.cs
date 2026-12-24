namespace Ejafi.Lookalike;

/// <summary>Reports a type that Lookalike can't construct, which a recipe can still build with <see cref="Recipe{T}.CreateWith"/>.</summary>
public sealed class NoUsableConstructorException : LookalikeException
{
    /// <summary>Reports that Lookalike can't construct <paramref name="targetType"/>.</summary>
    public NoUsableConstructorException(Type targetType)
        : base($"Cannot create {targetType.FullName} because it doesn't have a public constructor that Lookalike can call. Build it with Recipe<T>.CreateWith.")
    {
        TargetType = targetType;
    }

    /// <summary>The type that Lookalike couldn't construct.</summary>
    public Type TargetType { get; }
}
