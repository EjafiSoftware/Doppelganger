namespace Ejafi.Lookalike;

internal static class BitMixer
{
    public const ulong Increment = 0x9E3779B97F4A7C15;

    private const ulong ScrambleMultiplier1 = 0xBF58476D1CE4E5B9;
    private const ulong ScrambleMultiplier2 = 0x94D049BB133111EB;
    private const ulong FnvOffsetBasis = 14695981039346656037;
    private const ulong FnvPrime = 1099511628211;

    public static ulong Scramble(ulong value)
    {
        value = (value ^ (value >> 30)) * ScrambleMultiplier1;
        value = (value ^ (value >> 27)) * ScrambleMultiplier2;
        return value ^ (value >> 31);
    }

    public static ulong Combine(ulong seed, ulong value) => Scramble(seed ^ Scramble(value + Increment));

    public static ulong HashIgnoringCase(string text)
    {
        var hash = FnvOffsetBasis;
        foreach (var character in text)
        {
            hash = (hash ^ char.ToLowerInvariant(character)) * FnvPrime;
        }

        return hash;
    }
}
