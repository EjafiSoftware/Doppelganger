using System.Reflection;

namespace Ejafi.Lookalike.AutoFill;

internal sealed record PublicMember(string Name, Type Type, bool IsReadOnly)
{
    private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;

    public static PublicMember[] FindAll(Type type) =>
    [
        .. type.GetProperties(PublicInstance)
            .Where(property => property.GetIndexParameters().Length == 0)
            .Select(property => new PublicMember(property.Name, property.PropertyType, property.SetMethod is not { IsPublic: true })),
        .. type.GetFields(PublicInstance)
            .Select(field => new PublicMember(field.Name, field.FieldType, field.IsInitOnly)),
    ];

    public bool IsSetBy(ParameterInfo parameter) =>
        parameter.ParameterType == Type && string.Equals(parameter.Name, Name, StringComparison.OrdinalIgnoreCase);
}
