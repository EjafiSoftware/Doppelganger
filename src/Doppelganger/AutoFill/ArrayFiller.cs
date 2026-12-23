namespace Doppelganger.AutoFill;

internal sealed class ArrayFiller<TItem>(Type arrayType, string name) : CollectionFiller(arrayType)
{
    private readonly ValueFiller _fillItem = ValueFillers.Create(typeof(TItem), FindSingular(name));

    public override object Make(Doppel doppel, FillSite site)
    {
        using var stream = doppel.Random.EnterStream(site.StreamSeed);
        var array = new TItem[doppel.DrawCollectionSize()];
        FillExisting(array, doppel, site);
        return array;
    }

    public override void FillExisting(object collection, Doppel doppel, FillSite site)
    {
        var array = (TItem[])collection;
        for (var i = 0; i < array.Length; i++)
        {
            if (_fillItem(doppel, site.DescendToElement(i)) is TItem item)
            {
                array[i] = item;
            }
        }
    }
}
