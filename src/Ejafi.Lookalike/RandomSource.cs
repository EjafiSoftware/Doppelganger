using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Ejafi.Lookalike.AutoFill;

namespace Ejafi.Lookalike;

/// <summary>Supplies the numbers, picks, and strings behind every generated value, repeating them for the same seed; use one per thread.</summary>
public sealed class RandomSource
{
    internal const string LowercaseLetterCharacters = "abcdefghijklmnopqrstuvwxyz";
    internal const string UppercaseLetterCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    internal const string DigitCharacters = "0123456789";
    internal const string HexCharacters = "0123456789abcdef";

    private const string AlphaNumericCharacters = UppercaseLetterCharacters + DigitCharacters;
    private const int MaxStackCharacters = 128;
    private const int UnusedDoubleBits = 11;
    private const double DoubleUnit = 1.0 / (1UL << 53);
    private const int GuidByteCount = 16;
    private const byte VersionNibbleMask = 0x0F;
    private const byte Version4Bits = 0x40;
    private const byte VariantMask = 0x3F;
    private const byte Rfc4122VariantBits = 0x80;
    private const int GuidVersionByte = 7;
    private const int GuidVariantByte = 8;

    private ulong _state;

    /// <summary>Starts a sequence that repeats for the same <paramref name="seed"/>, or differs on each run when the seed is omitted.</summary>
    public RandomSource(int? seed = null)
    {
        _state = BitMixer.Scramble((ulong)(seed ?? System.Random.Shared.Next()));
    }

    /// <summary>Supplies an integer in an inclusive range.</summary>
    public int Int(int min = 0, int max = int.MaxValue) => (int)Long(min, max);

    /// <summary>Supplies a 64-bit integer in an inclusive range.</summary>
    public long Long(long min = 0, long max = long.MaxValue)
    {
        EnsureRange(min, max);
        var valueCount = (ulong)max - (ulong)min + 1;
        return valueCount == 0 ? (long)NextBits() : (long)((ulong)min + NextBelow(valueCount));
    }

    /// <summary>Supplies a double from <paramref name="min"/> up to but not including <paramref name="max"/>.</summary>
    public double Double(double min = 0, double max = 1)
    {
        EnsureRange(min, max);
        return min + (NextFraction() * (max - min));
    }

    /// <summary>Supplies a decimal in an inclusive range, rounded to <paramref name="decimals"/> places.</summary>
    public decimal Decimal(decimal min = 0, decimal max = 1, int decimals = 2)
    {
        EnsureRange(min, max);
        var value = min + ((decimal)NextFraction() * (max - min));
        return Math.Clamp(Math.Round(value, decimals, MidpointRounding.AwayFromZero), min, max);
    }

    /// <summary>Supplies true or false with even odds.</summary>
    public bool Bool() => NextBelow(2) == 1;

    /// <summary>Decides whether an event with the given probability, from 0 to 1, happens.</summary>
    public bool Chance(double probability)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(probability, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(probability, 1);
        return NextFraction() < probability;
    }

    /// <summary>Supplies one item from a list.</summary>
    public T Pick<T>(IReadOnlyList<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            throw new ArgumentException("Cannot pick from an empty list.", nameof(items));
        }

        return items[NextIndex(items.Count)];
    }

    /// <summary>Supplies one of the values passed.</summary>
    public T Pick<T>(T first, T second, params ReadOnlySpan<T> rest) => NextIndex(rest.Length + 2) switch
    {
        0 => first,
        1 => second,
        var index => rest[index - 2],
    };

    /// <summary>Supplies <paramref name="count"/> items from different positions in a list, in random order.</summary>
    public List<T> PickMany<T>(IReadOnlyList<T> items, int count)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, items.Count);
        return Shuffle(items).GetRange(0, count);
    }

    /// <summary>Supplies one item, with each item's odds proportional to its weight.</summary>
    public T Weighted<T>(IReadOnlyList<T> items, IReadOnlyList<double> weights)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(weights);
        if (items.Count == 0 || items.Count != weights.Count)
        {
            throw new ArgumentException("Items and weights must be non-empty and the same length.");
        }

        var total = 0.0;
        for (var i = 0; i < weights.Count; i++)
        {
            if (weights[i] < 0 || double.IsNaN(weights[i]))
            {
                throw new ArgumentException("Weights must be non-negative numbers.", nameof(weights));
            }

            total += weights[i];
        }

        if (total <= 0)
        {
            throw new ArgumentException("At least one weight must be positive.", nameof(weights));
        }

        var roll = NextFraction() * total;
        for (var i = 0; i < items.Count; i++)
        {
            roll -= weights[i];
            if (roll < 0)
            {
                return items[i];
            }
        }

        return items[^1];
    }

    /// <summary>Supplies one declared value of an enum.</summary>
    public TEnum Enum<TEnum>()
        where TEnum : struct, Enum =>
        Pick(EnumValues<TEnum>.All);

    /// <summary>Supplies a copy of <paramref name="items"/> in random order.</summary>
    public List<T> Shuffle<T>(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var list = items.ToList();
        ShuffleInPlace(CollectionsMarshal.AsSpan(list));
        return list;
    }

    /// <summary>Supplies a string of <paramref name="count"/> digits, which may start with zero.</summary>
    public string Digits(int count) => FromCharacters(DigitCharacters, count);

    /// <summary>Supplies a string of <paramref name="count"/> uppercase letters.</summary>
    public string Letters(int count) => FromCharacters(UppercaseLetterCharacters, count);

    /// <summary>Supplies a string of <paramref name="count"/> lowercase letters.</summary>
    public string LowercaseLetters(int count) => FromCharacters(LowercaseLetterCharacters, count);

    /// <summary>Supplies a string of <paramref name="count"/> uppercase letters and digits.</summary>
    public string AlphaNumeric(int count) => FromCharacters(AlphaNumericCharacters, count);

    /// <summary>Supplies a string of <paramref name="count"/> lowercase hexadecimal digits.</summary>
    public string Hex(int count) => FromCharacters(HexCharacters, count);

    /// <summary>Supplies a code in a fixed format, where <c>#</c> becomes a digit, <c>?</c> an uppercase letter, <c>*</c> either one, and <c>\</c> keeps the next character literal.</summary>
    public string Pattern(string pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        var characters = pattern.Length <= MaxStackCharacters ? stackalloc char[MaxStackCharacters] : new char[pattern.Length];
        var length = 0;
        for (var i = 0; i < pattern.Length; i++)
        {
            var character = pattern[i];
            if (character == '\\' && i + 1 < pattern.Length)
            {
                characters[length++] = pattern[++i];
                continue;
            }

            characters[length++] = character switch
            {
                '#' => Character(DigitCharacters),
                '?' => Character(UppercaseLetterCharacters),
                '*' => Character(AlphaNumericCharacters),
                _ => character,
            };
        }

        return new string(characters[..length]);
    }

    /// <summary>Supplies a version 4 GUID that repeats for the same seed, unlike <see cref="System.Guid.NewGuid"/>.</summary>
    public Guid Guid()
    {
        Span<byte> bytes = stackalloc byte[GuidByteCount];
        FillBytes(bytes);
        bytes[GuidVersionByte] = (byte)((bytes[GuidVersionByte] & VersionNibbleMask) | Version4Bits);
        bytes[GuidVariantByte] = (byte)((bytes[GuidVariantByte] & VariantMask) | Rfc4122VariantBits);
        return new Guid(bytes);
    }

    /// <summary>Supplies <paramref name="count"/> bytes for a binary field.</summary>
    public byte[] Bytes(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var bytes = new byte[count];
        FillBytes(bytes);
        return bytes;
    }

    internal ulong NextStreamSeed() => NextBits();

    internal RandomStreamScope EnterStream(ulong seed)
    {
        var scope = new RandomStreamScope(this, _state);
        _state = seed;
        return scope;
    }

    internal void LeaveStream(ulong outerState) => _state = outerState;

    internal char Character(string source) => source[NextIndex(source.Length)];

    internal void FillCharacters(Span<char> characters, string source)
    {
        foreach (ref var character in characters)
        {
            character = Character(source);
        }
    }

    internal void ShuffleInPlace<T>(Span<T> items)
    {
        for (var i = items.Length - 1; i > 0; i--)
        {
            var j = NextIndex(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    private string FromCharacters(string source, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        return string.Create(
            count,
            (Random: this, Source: source),
            static (characters, state) => state.Random.FillCharacters(characters, state.Source));
    }

    private void FillBytes(Span<byte> bytes)
    {
        while (bytes.Length >= sizeof(ulong))
        {
            BinaryPrimitives.WriteUInt64LittleEndian(bytes, NextBits());
            bytes = bytes[sizeof(ulong)..];
        }

        Span<byte> lastBytes = stackalloc byte[sizeof(ulong)];
        BinaryPrimitives.WriteUInt64LittleEndian(lastBytes, NextBits());
        lastBytes[..bytes.Length].CopyTo(bytes);
    }

    private ulong NextBits()
    {
        _state += BitMixer.Increment;
        return BitMixer.Scramble(_state);
    }

    private double NextFraction() => (NextBits() >> UnusedDoubleBits) * DoubleUnit;

    private int NextIndex(int count) => (int)NextBelow((ulong)count);

    private ulong NextBelow(ulong bound)
    {
        var product = Math.BigMul(NextBits(), bound, out var remainder);
        if (remainder < bound)
        {
            var biasedRemainders = (0 - bound) % bound;
            while (remainder < biasedRemainders)
            {
                product = Math.BigMul(NextBits(), bound, out remainder);
            }
        }

        return product;
    }

    private static void EnsureRange<T>(T min, T max)
        where T : IComparable<T>
    {
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentOutOfRangeException(nameof(min), min, $"min ({min}) must not be greater than max ({max}).");
        }
    }
}
