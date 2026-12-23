using System.Reflection;

namespace Doppelganger.AutoFill;

internal static class ValueFillers
{
    public static ValueFiller Create(Type type, string name)
    {
        var target = Nullable.GetUnderlyingType(type) ?? type;
        if (NameAwareValues.Find(target, name) is { } generate)
        {
            return DrawFromOwnStream(generate);
        }

        if (target.IsEnum)
        {
            object[] values = [.. Enum.GetValues(target).Cast<object>()];
            return DrawFromOwnStream(doppel => doppel.Random.Pick(values));
        }

        if (target == typeof(object))
        {
            return DrawFromOwnStream(doppel => doppel.Text.Word());
        }

        if (target.IsGenericType && target.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
        {
            return CreatePairFiller(target);
        }

        var fill = CreateNestedFiller(target, name);
        var valueBeyondMaxDepth = target.IsValueType ? Activator.CreateInstance(target) : null;
        return (doppel, site) => site.Depth > doppel.MaxDepth ? valueBeyondMaxDepth : fill(doppel, site);
    }

    private static ValueFiller DrawFromOwnStream(Func<Doppel, object> generate) => (doppel, site) =>
    {
        using var stream = doppel.Random.EnterStream(site.StreamSeed);
        return generate(doppel);
    };

    private static ValueFiller CreatePairFiller(Type pairType)
    {
        var arguments = pairType.GetGenericArguments();
        var fillKey = Create(arguments[0], string.Empty);
        var fillValue = Create(arguments[1], string.Empty);
        return (doppel, site) => Activator.CreateInstance(
            pairType,
            fillKey(doppel, site.SelectPairKey()),
            fillValue(doppel, site.SelectPairValue()));
    }

    private static ValueFiller CreateNestedFiller(Type type, string name)
    {
        if (CollectionFiller.FindFor(type, name) is { } collection)
        {
            return collection.Make;
        }

        if (type.IsInterface || type.IsAbstract || type.IsPointer || type.IsByRef || type.IsAssignableTo(typeof(Delegate)))
        {
            return (_, _) => null;
        }

        return ObjectFiller.For(type).Make;
    }
}
