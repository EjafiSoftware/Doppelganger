using System.Reflection;
using System.Runtime.CompilerServices;

namespace Ejafi.Lookalike.AutoFill;

internal sealed class ImmutableFiller<TItem, TCollection>(Type collectionType, string name)
    : ItemFiller<TItem>(collectionType, name)
    where TCollection : IEnumerable<TItem>
{
    private readonly Func<ReadOnlySpan<TItem>, TCollection> _create = FindCreateMethod();

    public override object Make(Fake fake, FillSite site) => _create(MakeItems(fake, site).ToArray());

    private static Func<ReadOnlySpan<TItem>, TCollection> FindCreateMethod()
    {
        var builder = typeof(TCollection).GetCustomAttribute<CollectionBuilderAttribute>()
            ?? throw new NoUsableConstructorException(typeof(TCollection));
        var span = typeof(ReadOnlySpan<>).MakeGenericType(Type.MakeGenericMethodParameter(0));
        var method = builder.BuilderType.GetMethod(builder.MethodName, 1, [span])
            ?? throw new NoUsableConstructorException(typeof(TCollection));
        return method
            .MakeGenericMethod(typeof(TItem))
            .CreateDelegate<Func<ReadOnlySpan<TItem>, TCollection>>();
    }
}
