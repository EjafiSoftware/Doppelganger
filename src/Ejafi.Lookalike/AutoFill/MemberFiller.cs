using System.Collections;
using System.Reflection;

namespace Ejafi.Lookalike.AutoFill;

internal sealed class MemberFiller
{
    private readonly ulong _nameHash;
    private readonly Action<object, Fake, FillSite> _fill;

    private MemberFiller(MemberInfo member, Type type, Action<object, object?>? set, Action<object, Fake, FillSite> fill)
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
            return ForSettable(property, property.PropertyType);
        }

        return property.GetMethod is { IsPublic: true } && CanHoldItems(property.PropertyType)
            ? new MemberFiller(property, property.PropertyType, null, CreateExistingCollectionFill(property))
            : null;
    }

    public static MemberFiller For(FieldInfo field) => ForSettable(field, field.FieldType);

    public void Fill(object instance, Fake fake, FillSite parent)
    {
        try
        {
            _fill(instance, fake, parent.Descend(_nameHash));
        }
        catch (LookalikeException exception)
        {
            exception.AddOuterStep($".{Name}");
            throw;
        }
    }

    private static MemberFiller ForSettable(MemberInfo member, Type type)
    {
        var set = MemberAccessor.CreateSetter(type, member);
        var makeValue = ValueFillers.Create(type, member.Name);
        return new MemberFiller(
            member,
            type,
            set,
            (instance, fake, site) =>
            {
                if (makeValue(fake, site) is { } value)
                {
                    set(instance, value);
                }
            });
    }

    private static bool CanHoldItems(Type type) =>
        type == typeof(object) || (type != typeof(string) && type.IsAssignableTo(typeof(IEnumerable)));

    private static Action<object, Fake, FillSite> CreateExistingCollectionFill(PropertyInfo property)
    {
        CollectionFiller? filler = null;
        return (instance, fake, site) =>
        {
            if (site.Depth > fake.MaxDepth || MemberAccessor.ReadValue(property, instance) is not { } collection)
            {
                return;
            }

            var current = filler;
            if (current?.CollectionType != collection.GetType())
            {
                current = CollectionFiller.FindForExisting(collection.GetType(), property.Name);
                filler = current;
            }

            current?.FillExisting(collection, fake, site);
        };
    }
}
