using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace Ejafi.Lookalike;

internal static class MemberAccessor
{
    private const BindingFlags AnyInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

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

    public static Action<object, object?> CreateSetter(Type targetType, MemberInfo member)
    {
        Action<object, object?> set = member switch
        {
            PropertyInfo { SetMethod: not null } property => property.SetValue,
            PropertyInfo property => FindBackingField(targetType, property).SetValue,
            FieldInfo field => field.SetValue,
            _ => throw new UnreachableException(),
        };
        var memberType = member is PropertyInfo { PropertyType: var type } ? type : ((FieldInfo)member).FieldType;
        var storedType = Nullable.GetUnderlyingType(memberType) ?? memberType;
        return (target, value) =>
        {
            try
            {
                set(target, NarrowNumber(value, storedType));
            }
            catch (Exception exception) when (exception is ArgumentException or OverflowException)
            {
                throw new LookalikeException(
                    $"Cannot assign a value of type {value?.GetType().Name ?? "null"} to {member.DeclaringType?.Name}.{member.Name}.", exception);
            }
            catch (TargetInvocationException exception)
            {
                throw CreateAccessorFailure("setter", member, exception);
            }
        };
    }

    public static object? ReadValue(PropertyInfo property, object instance)
    {
        try
        {
            return property.GetValue(instance);
        }
        catch (TargetInvocationException exception)
        {
            throw CreateAccessorFailure("getter", property, exception);
        }
    }

    private static LookalikeException CreateAccessorFailure(string accessor, MemberInfo member, TargetInvocationException exception)
    {
        var cause = exception.InnerException ?? exception;
        return new LookalikeException(
            $"The {accessor} of {member.DeclaringType?.Name}.{member.Name} threw {cause.GetType().Name}: {cause.Message}", cause);
    }

    private static object? NarrowNumber(object? value, Type storedType) =>
        storedType.IsPrimitive && value is not null && value.GetType() != storedType && value.GetType().IsPrimitive
            ? Convert.ChangeType(value, storedType, CultureInfo.InvariantCulture)
            : value;

    private static FieldInfo FindBackingField(Type targetType, PropertyInfo property)
    {
        var name = $"<{property.Name}>k__BackingField";
        for (var type = targetType; type is not null; type = type.BaseType)
        {
            if (type.GetField(name, AnyInstance) is { } field)
            {
                return field;
            }
        }

        throw new ArgumentException(
            $"Cannot set {property.DeclaringType?.Name}.{property.Name} because it doesn't have a setter or a backing field.",
            nameof(property));
    }
}
