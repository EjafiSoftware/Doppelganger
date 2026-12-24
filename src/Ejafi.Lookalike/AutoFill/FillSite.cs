namespace Ejafi.Lookalike.AutoFill;

internal readonly record struct FillSite(ulong StreamSeed, int Depth)
{
    private static readonly ulong _factoryHash = BitMixer.HashIgnoringCase("@create");
    private static readonly ulong _finishHash = BitMixer.HashIgnoringCase("@then");
    private static readonly ulong _pairKeyHash = BitMixer.HashIgnoringCase("@key");
    private static readonly ulong _pairValueHash = BitMixer.HashIgnoringCase("@value");

    public ulong FactoryStreamSeed => BitMixer.Combine(StreamSeed, _factoryHash);

    public ulong FinishStreamSeed => BitMixer.Combine(StreamSeed, _finishHash);

    public static FillSite CreateRoot(ulong streamSeed) => new(streamSeed, 0);

    public FillSite Descend(ulong nameHash) => new(BitMixer.Combine(StreamSeed, nameHash), Depth + 1);

    public FillSite DescendToElement(int index) => Descend((ulong)index);

    public FillSite SelectPairKey() => this with { StreamSeed = BitMixer.Combine(StreamSeed, _pairKeyHash) };

    public FillSite SelectPairValue() => this with { StreamSeed = BitMixer.Combine(StreamSeed, _pairValueHash) };
}
