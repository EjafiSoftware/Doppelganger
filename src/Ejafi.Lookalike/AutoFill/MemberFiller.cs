using System.Collections;
using System.Reflection;

namespace Ejafi.Lookalike.AutoFill;

internal sealed class MemberFiller
{
    private readonly ulong _nameHash;
    private readonly Action<object, Generator, FillSite> _fill;

    private MemberFiller(MemberInfo member, Type type, Action<object, object?>? set, Action<object, Generator, FillSite> fill)
    {
        Name = member.Name;
        Type = type;
        Set = set;
        _nameHash = BitMixer.HashIgnoringCase(member.Name);
        _fill = fill;
    }

    public string Name { get; }

    public Type Type { get; }

    public Action<object, object?>? Set { get; }

    public static MemberFiller? FindFor(PropertyInfo property)
    {
        if (property.SetMethod is { IsPublic: true })
        {
            return ForSettable(property, property.PropertyType, property.SetValue);
        }

        return property.GetMethod is { IsPublic: true } && CanHoldItems(property.PropertyType)
            ? new MemberFiller(property, property.PropertyType, null, CreateExistingCollectionFill(property))
            : null;
    }

    public static MemberFiller For(FieldInfo field) => ForSettable(field, field.FieldType, field.SetValue);

    public void Fill(object instance, Generator generator, FillSite parent) => _fill(instance, generator, parent.Descend(_nameHash));

    private static MemberFiller ForSettable(MemberInfo member, Type type, Action<object, object?> set)
    {
        var makeValue = ValueFillers.Create(type, member.Name);
        return new MemberFiller(
            member,
            type,
            set,
            (instance, generator, site) =>
            {
                if (makeValue(generator, site) is { } value)
                {
                    set(instance, value);
                }
            });
    }

    private static bool CanHoldItems(Type type) =>
        type == typeof(object) || (type != typeof(string) && type.IsAssignableTo(typeof(IEnumerable)));

    private static Action<object, Generator, FillSite> CreateExistingCollectionFill(PropertyInfo property)
    {
        CollectionFiller? filler = null;
        return (instance, generator, site) =>
        {
            if (site.Depth > generator.MaxDepth || property.GetValue(instance) is not { } collection)
            {
                return;
            }

            var current = filler;
            if (current?.CollectionType != collection.GetType())
            {
                current = CollectionFiller.FindForExisting(collection.GetType(), property.Name);
                filler = current;
            }

            current?.FillExisting(collection, generator, site);
        };
    }
}
