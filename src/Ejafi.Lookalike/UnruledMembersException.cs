namespace Ejafi.Lookalike;

/// <summary>Reports the members of a strict recipe's type that don't have a rule or a <see cref="Recipe{T}.Without{TProp}"/>.</summary>
public sealed class UnruledMembersException : LookalikeException
{
    /// <summary>Reports that <paramref name="memberNames"/> on <paramref name="targetType"/> don't have rules.</summary>
    public UnruledMembersException(Type targetType, IReadOnlyList<string> memberNames)
        : base($"The strict recipe for {targetType.Name} doesn't have a rule for {string.Join(", ", memberNames)}. Add a With or Without for each one.")
    {
        TargetType = targetType;
        MemberNames = memberNames;
    }

    /// <summary>The type that the recipe builds.</summary>
    public Type TargetType { get; }

    /// <summary>The settable and constructor-set members that don't have a rule.</summary>
    public IReadOnlyList<string> MemberNames { get; }
}
