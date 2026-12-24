namespace Ejafi.Lookalike.AutoFill;

internal sealed class ArrayFiller<TItem>(Type arrayType, string name) : ItemFiller<TItem>(arrayType, name)
{
    public override object Make(Generator generator, FillSite site)
    {
        var items = new List<TItem>();
        FillExisting(items, generator, site);
        return items.ToArray();
    }
}
