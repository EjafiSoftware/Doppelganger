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
            return values.Length == 0
                ? (_, _) => throw new LookalikeException($"Cannot pick a {target.Name} because the enum doesn't have any values.")
                : DrawFromOwnStream(fake => fake.Random.Pick(values));
        }

        if (target == typeof(object))
        {
            return DrawFromOwnStream(fake => fake.Text.Word());
        }

        if (target.IsGenericType && target.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
        {
            return CreatePairFiller(target);
        }

        if (target.IsVariableBoundArray)
        {
            return (_, _) => throw new LookalikeException($"Cannot fill {target.Name} because Lookalike only fills arrays with one dimension.");
        }

        var fill = CreateNestedFiller(target, name);
        return (fake, site) => site.Depth > fake.MaxDepth ? null : fill(fake, site);
    }

    private static ValueFiller DrawFromOwnStream(Func<Fake, object> generate) => (fake, site) =>
    {
        using var stream = fake.Random.EnterStream(site.StreamSeed);
        return generate(fake);
    };

    private static ValueFiller CreatePairFiller(Type pairType)
    {
        var arguments = pairType.GetGenericArguments();
        var fillKey = Create(arguments[0], string.Empty);
        var fillValue = Create(arguments[1], string.Empty);
        return (fake, site) => Activator.CreateInstance(
            pairType,
            fillKey(fake, site.SelectPairKey()),
            fillValue(fake, site.SelectPairValue()));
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
