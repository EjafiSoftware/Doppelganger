namespace Ejafi.Lookalike.AutoFill;

internal class ItemFiller<TItem>(Type collectionType, string name) : CollectionFiller(collectionType)
{
    private const int AttemptsPerItem = 5;

    private ValueFiller? _fillItem;

    public override void FillExisting(object collection, Fake fake, FillSite site)
    {
        var items = (ICollection<TItem>)collection;
        if (items.IsReadOnly || items.Count > 0)
        {
            return;
        }

        _fillItem ??= ValueFillers.Create(typeof(TItem), FindSingular(name));
        using var stream = fake.Random.EnterStream(site.StreamSeed);
        var size = fake.DrawCollectionSize();
        if (items is List<TItem> list)
        {
            list.EnsureCapacity(size);
        }

        for (var attempt = 0; attempt < size * AttemptsPerItem && items.Count < size; attempt++)
        {
            try
            {
                if (_fillItem(fake, site.DescendToElement(attempt)) is TItem item && CanAdd(items, item))
                {
                    items.Add(item);
                }
            }
            catch (LookalikeException exception)
            {
                exception.AddOuterStep($"[{items.Count}]");
                throw;
            }
        }
    }

    protected List<TItem> MakeItems(Fake fake, FillSite site)
    {
        var items = new List<TItem>();
        FillExisting(items, fake, site);
        return items;
    }

    protected virtual bool CanAdd(ICollection<TItem> items, TItem item) => true;
}
