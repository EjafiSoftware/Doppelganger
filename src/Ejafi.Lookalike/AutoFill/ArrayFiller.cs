namespace Ejafi.Lookalike.AutoFill;

internal sealed class ArrayFiller<TItem>(Type arrayType, string name) : ItemFiller<TItem>(arrayType, name)
{
    public override object Make(Fake fake, FillSite site)
    {
        var items = new List<TItem>();
        FillExisting(items, fake, site);
        return items.ToArray();
    }
}
