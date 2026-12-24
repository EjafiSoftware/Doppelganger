using System.Reflection;

namespace Ejafi.Lookalike;

/// <summary>Reports that Lookalike can't build an object the way the test configured it.</summary>
public class LookalikeException : Exception
{
    private string _pathFromRoot = string.Empty;

    /// <summary>Reports a failure that <paramref name="message"/> describes.</summary>
    public LookalikeException(string message)
        : base(message)
    {
    }

    /// <summary>Reports a failure that <paramref name="innerException"/> caused.</summary>
    public LookalikeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>The member that Lookalike was filling, such as <c>Customer.Orders[2].Total</c>, or null when the failure wasn't in a filled member.</summary>
    public string? MemberPath { get; private set; }

    /// <summary>What went wrong, followed by <see cref="MemberPath"/> when there is one.</summary>
    public override string Message => MemberPath is null ? base.Message : $"{base.Message} The failure was at {MemberPath}.";

    internal static LookalikeException CreateForConstructor(Type type, TargetInvocationException exception) =>
        CreateForInvocation($"constructor of {type.Name}", exception);

    internal static LookalikeException CreateForSetter(MemberInfo member, TargetInvocationException exception) =>
        CreateForInvocation($"setter of {member.DeclaringType?.Name}.{member.Name}", exception);

    internal static LookalikeException CreateForGetter(MemberInfo member, TargetInvocationException exception) =>
        CreateForInvocation($"getter of {member.DeclaringType?.Name}.{member.Name}", exception);

    internal void AddOuterStep(string step)
    {
        if (MemberPath is null)
        {
            _pathFromRoot = step + _pathFromRoot;
        }
    }

    internal void CompletePath(Type root)
    {
        if (MemberPath is null && _pathFromRoot.Length > 0)
        {
            MemberPath = root.Name + _pathFromRoot;
        }
    }

    private static LookalikeException CreateForInvocation(string invokedMember, TargetInvocationException exception)
    {
        var cause = exception.InnerException ?? exception;
        return new LookalikeException($"The {invokedMember} threw {cause.GetType().Name}: {cause.Message}", cause);
    }
}
