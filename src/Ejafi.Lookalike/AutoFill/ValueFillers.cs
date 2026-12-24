using System.Reflection;

namespace Ejafi.Lookalike.AutoFill;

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
            return DrawFromOwnStream(generator => generator.Random.Pick(values));
        }

        if (target == typeof(object))
        {
            return DrawFromOwnStream(generator => generator.Text.Word());
        }

        if (target.IsGenericType && target.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
        {
            return CreatePairFiller(target);
        }

        var fill = CreateNestedFiller(target, name);
        return (generator, site) => site.Depth > generator.MaxDepth ? null : fill(generator, site);
    }

    private static ValueFiller DrawFromOwnStream(Func<Generator, object> generate) => (generator, site) =>
    {
        using var stream = generator.Random.EnterStream(site.StreamSeed);
        return generate(generator);
    };

    private static ValueFiller CreatePairFiller(Type pairType)
    {
        var arguments = pairType.GetGenericArguments();
        var fillKey = Create(arguments[0], string.Empty);
        var fillValue = Create(arguments[1], string.Empty);
        return (generator, site) => Activator.CreateInstance(
            pairType,
            fillKey(generator, site.SelectPairKey()),
            fillValue(generator, site.SelectPairValue()));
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
