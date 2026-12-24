namespace Ejafi.Lookalike.AutoFill;

internal class ItemFiller<TItem>(Type collectionType, string name) : CollectionFiller(collectionType)
{
    private const int AttemptsPerItem = 5;

    private ValueFiller? _fillItem;

    public override void FillExisting(object collection, Generator generator, FillSite site)
    {
        var items = (ICollection<TItem>)collection;
        if (items.IsReadOnly || items.Count > 0)
        {
            return;
        }

        _fillItem ??= ValueFillers.Create(typeof(TItem), FindSingular(name));
        using var stream = generator.Random.EnterStream(site.StreamSeed);
        var size = generator.DrawCollectionSize();
        if (items is List<TItem> list)
        {
            list.EnsureCapacity(size);
        }

        for (var attempt = 0; attempt < size * AttemptsPerItem && items.Count < size; attempt++)
        {
            if (_fillItem(generator, site.DescendToElement(attempt)) is TItem item && CanAdd(items, item))
            {
                items.Add(item);
            }
        }
    }

    protected virtual bool CanAdd(ICollection<TItem> items, TItem item) => true;
}
