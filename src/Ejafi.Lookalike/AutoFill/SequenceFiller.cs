namespace Ejafi.Lookalike.AutoFill;

internal sealed class SequenceFiller<TItem>(Type sequenceType, string name) : ItemFiller<TItem>(sequenceType, name)
{
    public override object Make(Fake fake, FillSite site) =>
        Activator.CreateInstance(CollectionType, MakeItems(fake, site)) ?? throw new NoUsableConstructorException(CollectionType);
}
