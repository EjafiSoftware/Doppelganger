namespace Doppelganger.AutoFill;

internal sealed class ArrayFiller<TItem>(Type arrayType, string name) : ItemFiller<TItem>(arrayType, name)
{
    public override object Make(Doppel doppel, FillSite site)
    {
        var items = new List<TItem>();
        FillExisting(items, doppel, site);
        return items.ToArray();
    }
}
