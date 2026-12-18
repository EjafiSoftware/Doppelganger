using System.Collections;
using System.Reflection;

namespace Doppelganger.Internal;

/// <summary>Creates and populates arbitrary objects via reflection.</summary>
internal static class AutoFiller
{
    private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;

    public static object? CreateRoot(Type type, Doppel doppel) => CreateValue(type, memberName: null, doppel, depth: 0);

    public static object? CreateValue(Type type, string? memberName, Doppel doppel, int depth)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying is not null)
        {
            type = underlying;
        }

        var key = Normalize(memberName);
        if (ValueGenerators.TryCreate(type, key, doppel, out var simple))
        {
            return simple;
        }

        if (type.IsEnum)
        {
            var values = Enum.GetValuesAsUnderlyingType(type);
            return Enum.ToObject(type, values.GetValue(doppel.Random.Int(0, values.Length - 1))!);
        }

        if (type == typeof(object))
        {
            return doppel.Lorem.Word();
        }

        if (depth > doppel.MaxDepth)
        {
            return type.IsValueType ? Activator.CreateInstance(type) : null;
        }

        if (TryCreateCollection(type, memberName, doppel, depth, out var collection))
        {
            return collection;
        }

        if (type.IsInterface || type.IsAbstract || type.IsPointer || type.IsByRef || typeof(Delegate).IsAssignableFrom(type))
        {
            return null;
        }

        var instance = Construct(type, doppel, depth);
        Populate(instance, doppel, depth, skip: null);
        return instance;
    }

    /// <summary>
    /// Instantiates <paramref name="type"/>, using a parameterless constructor when one exists
    /// and otherwise the public constructor with the most parameters (filled with fake values).
    /// </summary>
    public static object Construct(Type type, Doppel doppel, int depth)
    {
        if (type.IsValueType || type.GetConstructor(PublicInstance, Type.EmptyTypes) is not null)
        {
            return Activator.CreateInstance(type)!;
        }

        var constructor = type.GetConstructors(PublicInstance)
            .Where(c => !c.GetParameters().Any(p => p.ParameterType == type))
            .OrderByDescending(c => c.GetParameters().Length)
            .FirstOrDefault()
            ?? throw new DoppelgangerException(
                $"Cannot create {type.FullName}: it has no usable public constructor. " +
                "Supply one with Doppel<T>.CreateWith(...).");

        var args = constructor.GetParameters()
            .Select(p => CreateValue(p.ParameterType, p.Name, doppel, depth + 1))
            .ToArray();
        return constructor.Invoke(args);
    }

    /// <summary>Fills every public settable property and field not listed in <paramref name="skip"/>.</summary>
    public static void Populate(object instance, Doppel doppel, int depth, IReadOnlySet<string>? skip)
    {
        var type = instance.GetType();
        foreach (var property in type.GetProperties(PublicInstance))
        {
            if (property.GetIndexParameters().Length > 0 || (skip?.Contains(property.Name) ?? false))
            {
                continue;
            }

            if (property.SetMethod is { IsPublic: true })
            {
                property.SetValue(instance, CreateValue(property.PropertyType, property.Name, doppel, depth + 1));
            }
            else if (property.GetMethod is { IsPublic: true } && depth + 1 <= doppel.MaxDepth)
            {
                // Get-only collection, e.g. `public List<Order> Orders { get; } = new();`
                FillExistingCollection(property.GetValue(instance), property.Name, doppel, depth + 1);
            }
        }

        foreach (var field in type.GetFields(PublicInstance))
        {
            if (field.IsInitOnly || field.IsLiteral || (skip?.Contains(field.Name) ?? false))
            {
                continue;
            }

            field.SetValue(instance, CreateValue(field.FieldType, field.Name, doppel, depth + 1));
        }
    }

    private static bool TryCreateCollection(Type type, string? memberName, Doppel doppel, int depth, out object? result)
    {
        result = null;

        if (type.IsArray)
        {
            var elementType = type.GetElementType()!;
            var count = CollectionCount(doppel);
            var array = Array.CreateInstance(elementType, count);
            for (var i = 0; i < count; i++)
            {
                array.SetValue(CreateValue(elementType, Singular(memberName), doppel, depth + 1), i);
            }

            result = array;
            return true;
        }

        if (type.IsGenericType)
        {
            var definition = type.GetGenericTypeDefinition();
            var args = type.GetGenericArguments();

            if (definition == typeof(IEnumerable<>) || definition == typeof(ICollection<>) ||
                definition == typeof(IList<>) || definition == typeof(IReadOnlyCollection<>) ||
                definition == typeof(IReadOnlyList<>))
            {
                result = CreateAndFill(typeof(List<>).MakeGenericType(args), memberName, doppel, depth);
                return true;
            }

            if (definition == typeof(ISet<>) || definition == typeof(IReadOnlySet<>))
            {
                result = CreateAndFill(typeof(HashSet<>).MakeGenericType(args), memberName, doppel, depth);
                return true;
            }

            if (definition == typeof(IDictionary<,>) || definition == typeof(IReadOnlyDictionary<,>))
            {
                result = CreateAndFill(typeof(Dictionary<,>).MakeGenericType(args), memberName, doppel, depth);
                return true;
            }
        }

        if (!type.IsAbstract && !type.IsInterface && type != typeof(string) &&
            FindCollectionInterface(type) is not null &&
            type.GetConstructor(PublicInstance, Type.EmptyTypes) is not null)
        {
            result = CreateAndFill(type, memberName, doppel, depth);
            return true;
        }

        return false;
    }

    private static object CreateAndFill(Type concreteType, string? memberName, Doppel doppel, int depth)
    {
        var collection = Activator.CreateInstance(concreteType)!;
        FillExistingCollection(collection, memberName, doppel, depth);
        return collection;
    }

    private static void FillExistingCollection(object? collection, string? memberName, Doppel doppel, int depth)
    {
        if (collection is null || FindCollectionInterface(collection.GetType()) is not { } collectionInterface)
        {
            return;
        }

        var countProperty = collectionInterface.GetProperty(nameof(ICollection<int>.Count))!;
        int Count() => (int)countProperty.GetValue(collection)!;
        if ((bool)collectionInterface.GetProperty(nameof(ICollection<int>.IsReadOnly))!.GetValue(collection)! || Count() > 0)
        {
            return;
        }

        var elementType = collectionInterface.GetGenericArguments()[0];
        var add = collectionInterface.GetMethod(nameof(ICollection<int>.Add))!;
        var isDictionary = elementType.IsGenericType && elementType.GetGenericTypeDefinition() == typeof(KeyValuePair<,>);
        var target = doppel.Random.Int(doppel.MinCollectionSize, doppel.MaxCollectionSize);

        // Sets and dictionaries drop duplicate keys, so allow a few extra attempts.
        for (var attempt = 0; attempt < target * 5 && Count() < target; attempt++)
        {
            object? item;
            if (isDictionary)
            {
                var kv = elementType.GetGenericArguments();
                var itemKey = CreateValue(kv[0], null, doppel, depth + 1);
                if (itemKey is null || ContainsKey(collection, itemKey))
                {
                    continue;
                }

                item = Activator.CreateInstance(elementType, itemKey, CreateValue(kv[1], null, doppel, depth + 1));
            }
            else
            {
                item = CreateValue(elementType, Singular(memberName), doppel, depth + 1);
            }

            add.Invoke(collection, [item]);
        }
    }

    private static bool ContainsKey(object dictionary, object key) =>
        dictionary is IDictionary nonGeneric && nonGeneric.Contains(key);

    private static Type? FindCollectionInterface(Type type) =>
        type.GetInterfaces()
            .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>));

    private static int CollectionCount(Doppel doppel) =>
        doppel.Random.Int(doppel.MinCollectionSize, doppel.MaxCollectionSize);

    private static string? Singular(string? name) =>
        name is { Length: > 1 } && name.EndsWith('s') ? name[..^1] : name;

    private static string Normalize(string? memberName) =>
        memberName is null ? string.Empty : memberName.Replace("_", string.Empty, StringComparison.Ordinal).ToLowerInvariant();
}
