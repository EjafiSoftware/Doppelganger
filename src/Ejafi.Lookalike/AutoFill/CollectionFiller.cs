using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Ejafi.Lookalike.AutoFill;

internal abstract class CollectionFiller
{
    private static readonly Type[] _listInterfaces =
        [typeof(IEnumerable<>), typeof(ICollection<>), typeof(IList<>), typeof(IReadOnlyCollection<>), typeof(IReadOnlyList<>)];

    private static readonly Type[] _setInterfaces = [typeof(ISet<>), typeof(IReadOnlySet<>)];

    private static readonly Type[] _dictionaryInterfaces = [typeof(IDictionary<,>), typeof(IReadOnlyDictionary<,>)];

    private static readonly Type[] _sequenceTypes =
        [typeof(Queue<>), typeof(Stack<>), typeof(ConcurrentQueue<>), typeof(ConcurrentStack<>), typeof(ConcurrentBag<>)];

    protected CollectionFiller(Type collectionType)
    {
        CollectionType = collectionType;
    }

    public Type CollectionType { get; }

    public static CollectionFiller? FindFor(Type type, string name)
    {
        if (type.IsArray)
        {
            return type.GetElementType() is { } elementType
                ? Create(typeof(ArrayFiller<>).MakeGenericType(elementType), type, name)
                : null;
        }

        if (type.IsGenericType && _sequenceTypes.Contains(type.GetGenericTypeDefinition()))
        {
            return Create(typeof(SequenceFiller<>).MakeGenericType(type.GetGenericArguments()), type, name);
        }

        if (IsImmutable(type))
        {
            return Create(typeof(ImmutableFiller<,>).MakeGenericType(type.GetGenericArguments()[0], type), type, name);
        }

        var concreteType = FindConcreteType(type);
        return concreteType.IsAbstract || concreteType.GetConstructor(Type.EmptyTypes) is null
            ? null
            : FindForExisting(concreteType, name);
    }

    public static CollectionFiller? FindForExisting(Type collectionType, string name)
    {
        if (FindGenericInterface(collectionType, typeof(IDictionary<,>)) is { } dictionary)
        {
            return Create(typeof(DictionaryFiller<,>).MakeGenericType(dictionary.GetGenericArguments()), collectionType, name);
        }

        return FindGenericInterface(collectionType, typeof(ICollection<>)) is { } collection
            ? Create(typeof(ItemFiller<>).MakeGenericType(collection.GetGenericArguments()), collectionType, name)
            : null;
    }

    public virtual object Make(Fake fake, FillSite site)
    {
        var collection = CreateCollection();
        FillExisting(collection, fake, site);
        return collection;
    }

    public abstract void FillExisting(object collection, Fake fake, FillSite site);

    protected static string FindSingular(string name) => name switch
    {
        [.. var stem, 'i', 'e', 's'] => $"{stem}y",
        [.. var stem, 's', 's', 'e', 's'] => $"{stem}ss",
        [.., 's', 's'] => name,
        [_, .., 's'] => name[..^1],
        _ => name,
    };

    private object CreateCollection()
    {
        try
        {
            return Activator.CreateInstance(CollectionType) ?? throw new NoUsableConstructorException(CollectionType);
        }
        catch (TargetInvocationException exception)
        {
            throw LookalikeException.CreateForConstructor(CollectionType, exception);
        }
    }

    private static CollectionFiller Create(Type fillerType, Type collectionType, string name) =>
        Activator.CreateInstance(fillerType, collectionType, name) as CollectionFiller
            ?? throw new NoUsableConstructorException(fillerType);

    private static bool IsImmutable(Type type) =>
        type is { Namespace: "System.Collections.Immutable", IsGenericType: true, GenericTypeArguments.Length: 1 } &&
        type.IsDefined(typeof(CollectionBuilderAttribute));

    private static Type FindConcreteType(Type type)
    {
        if (!type.IsGenericType || !type.IsInterface)
        {
            return type;
        }

        var definition = type.GetGenericTypeDefinition();
        var concreteDefinition =
            _listInterfaces.Contains(definition) ? typeof(List<>)
            : _setInterfaces.Contains(definition) ? typeof(HashSet<>)
            : _dictionaryInterfaces.Contains(definition) ? typeof(Dictionary<,>)
            : null;
        return concreteDefinition?.MakeGenericType(type.GetGenericArguments()) ?? type;
    }

    private static Type? FindGenericInterface(Type type, Type definition) =>
        Array.Find(type.GetInterfaces(), candidate => candidate.IsGenericType && candidate.GetGenericTypeDefinition() == definition);
}
