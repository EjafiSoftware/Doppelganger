using System.Linq.Expressions;
using System.Reflection;

namespace Doppelganger.Internal;

internal static class MemberAccessor
{
    private const BindingFlags AnyInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    /// <summary>Resolves <c>x =&gt; x.Member</c> to the member it names.</summary>
    public static MemberInfo GetMember(LambdaExpression expression)
    {
        var body = expression.Body;
        if (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } convert)
        {
            body = convert.Operand;
        }

        if (body is MemberExpression { Expression: ParameterExpression, Member: PropertyInfo or FieldInfo } member)
        {
            return member.Member;
        }

        throw new ArgumentException(
            $"Expected a direct property or field access such as 'x => x.Name', but got '{expression}'.",
            nameof(expression));
    }

    /// <summary>
    /// Sets a property or field, including init-only, private-set and get-only auto-properties.
    /// </summary>
    public static void SetValue(object target, MemberInfo member, object? value)
    {
        try
        {
            switch (member)
            {
                case PropertyInfo { SetMethod: not null } property:
                    property.SetValue(target, value);
                    break;
                case PropertyInfo property:
                    var backingField = FindBackingField(target.GetType(), property)
                        ?? throw new DoppelgangerException(
                            $"Cannot set {property.DeclaringType?.Name}.{property.Name}: it has no setter or backing field.");
                    backingField.SetValue(target, value);
                    break;
                case FieldInfo field:
                    field.SetValue(target, value);
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            throw new DoppelgangerException(
                $"Cannot assign a value of type {value?.GetType().Name ?? "null"} to {member.DeclaringType?.Name}.{member.Name}.", ex);
        }
    }

    private static FieldInfo? FindBackingField(Type? type, PropertyInfo property)
    {
        var name = $"<{property.Name}>k__BackingField";
        for (; type is not null; type = type.BaseType)
        {
            if (type.GetField(name, AnyInstance) is { } field)
            {
                return field;
            }
        }

        return null;
    }
}
