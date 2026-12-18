namespace Doppelganger;

/// <summary>
/// Seedable source of randomness. Every value produced by Doppelganger flows through
/// a <see cref="Randomizer"/>, so the same seed always yields the same data.
/// </summary>
/// <remarks>Instances are not thread-safe. Use one per thread or per test.</remarks>
public sealed class Randomizer
{
    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string DigitChars = "0123456789";
    private const string AlphaNumericChars = Uppercase + DigitChars;

    private readonly Random _random;

    /// <summary>Creates a randomizer. Pass a seed for reproducible output.</summary>
    public Randomizer(int? seed = null)
    {
        Seed = seed;
        _random = seed is int s ? new Random(s) : new Random();
    }

    /// <summary>The seed this randomizer was created with, or <c>null</c> if unseeded.</summary>
    public int? Seed { get; }

    /// <summary>Returns an integer between <paramref name="min"/> and <paramref name="max"/>, both inclusive.</summary>
    public int Int(int min = 0, int max = int.MaxValue) => (int)Long(min, max);

    /// <summary>Returns a long between <paramref name="min"/> and <paramref name="max"/>, both inclusive.</summary>
    public long Long(long min = 0, long max = long.MaxValue)
    {
        EnsureRange(min, max);
        if (max < long.MaxValue)
        {
            return _random.NextInt64(min, max + 1);
        }

        if (min > long.MinValue)
        {
            return _random.NextInt64(min - 1, max) + 1;
        }

        Span<byte> bytes = stackalloc byte[8];
        _random.NextBytes(bytes);
        return BitConverter.ToInt64(bytes);
    }

    /// <summary>Returns a double in the range [<paramref name="min"/>, <paramref name="max"/>).</summary>
    public double Double(double min = 0, double max = 1)
    {
        EnsureRange(min, max);
        return min + (_random.NextDouble() * (max - min));
    }

    /// <summary>Returns a decimal in [<paramref name="min"/>, <paramref name="max"/>] rounded to <paramref name="decimals"/> places.</summary>
    public decimal Decimal(decimal min = 0, decimal max = 1, int decimals = 2)
    {
        EnsureRange(min, max);
        var value = min + ((decimal)_random.NextDouble() * (max - min));
        return Math.Clamp(Math.Round(value, decimals, MidpointRounding.AwayFromZero), min, max);
    }

    /// <summary>Returns <c>true</c> or <c>false</c> with equal probability.</summary>
    public bool Bool() => _random.Next(2) == 1;

    /// <summary>Returns <c>true</c> with the given probability (0 to 1).</summary>
    public bool Chance(double probability)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(probability, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(probability, 1);
        return _random.NextDouble() < probability;
    }

    /// <summary>Picks one item at random.</summary>
    public T Pick<T>(IReadOnlyList<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            throw new ArgumentException("Cannot pick from an empty list.", nameof(items));
        }

        return items[_random.Next(items.Count)];
    }

    /// <summary>Picks one of the given values at random.</summary>
    public T Pick<T>(T first, T second, params T[] rest) =>
        Pick((IReadOnlyList<T>)[first, second, .. rest]);

    /// <summary>Picks <paramref name="count"/> distinct items (by position) in random order.</summary>
    public IReadOnlyList<T> PickMany<T>(IReadOnlyList<T> items, int count)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, items.Count);
        return Shuffle(items).Take(count).ToList();
    }

    /// <summary>Picks an item using relative weights.</summary>
    public T Weighted<T>(IReadOnlyList<T> items, IReadOnlyList<double> weights)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(weights);
        if (items.Count == 0 || items.Count != weights.Count)
        {
            throw new ArgumentException("Items and weights must be non-empty and the same length.");
        }

        if (weights.Any(w => w < 0 || double.IsNaN(w)))
        {
            throw new ArgumentException("Weights must be non-negative numbers.", nameof(weights));
        }

        var total = weights.Sum();
        if (total <= 0)
        {
            throw new ArgumentException("At least one weight must be positive.", nameof(weights));
        }

        var roll = _random.NextDouble() * total;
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

    /// <summary>Picks a random value of an enum type.</summary>
    public TEnum Enum<TEnum>() where TEnum : struct, Enum => Pick(System.Enum.GetValues<TEnum>());

    /// <summary>Returns a shuffled copy of <paramref name="items"/>.</summary>
    public List<T> Shuffle<T>(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var list = items.ToList();
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = _random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        return list;
    }

    /// <summary>Returns a string of random digits.</summary>
    public string Digits(int count) => FromChars(DigitChars, count);

    /// <summary>Returns a string of random uppercase letters.</summary>
    public string Letters(int count, bool lowercase = false) => FromChars(lowercase ? Lowercase : Uppercase, count);

    /// <summary>Returns a string of random uppercase letters and digits.</summary>
    public string AlphaNumeric(int count) => FromChars(AlphaNumericChars, count);

    /// <summary>Returns a random hexadecimal string.</summary>
    public string Hex(int count, bool uppercase = false) =>
        FromChars(uppercase ? "0123456789ABCDEF" : "0123456789abcdef", count);

    /// <summary>
    /// Fills a pattern: <c>#</c> becomes a digit, <c>?</c> an uppercase letter,
    /// <c>*</c> a letter or digit. Prefix a character with <c>\</c> to keep it literal.
    /// </summary>
    /// <example><c>Replace("??-####")</c> might return <c>"KX-4821"</c>.</example>
    public string Replace(string pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        var chars = new char[pattern.Length];
        var length = 0;
        for (var i = 0; i < pattern.Length; i++)
        {
            var c = pattern[i];
            if (c == '\\' && i + 1 < pattern.Length)
            {
                chars[length++] = pattern[++i];
                continue;
            }

            chars[length++] = c switch
            {
                '#' => DigitChars[_random.Next(10)],
                '?' => Uppercase[_random.Next(26)],
                '*' => AlphaNumericChars[_random.Next(AlphaNumericChars.Length)],
                _ => c,
            };
        }

        return new string(chars, 0, length);
    }

    /// <summary>Returns a version 4 GUID generated from this randomizer, so it is reproducible.</summary>
    public Guid Guid()
    {
        Span<byte> bytes = stackalloc byte[16];
        _random.NextBytes(bytes);
        bytes[7] = (byte)((bytes[7] & 0x0F) | 0x40); // version 4
        bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80); // RFC 4122 variant
        return new Guid(bytes);
    }

    /// <summary>Returns random bytes.</summary>
    public byte[] Bytes(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var bytes = new byte[count];
        _random.NextBytes(bytes);
        return bytes;
    }

    private string FromChars(string source, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        return string.Create(count, (source, _random), static (span, state) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                span[i] = state.source[state._random.Next(state.source.Length)];
            }
        });
    }

    private static void EnsureRange<T>(T min, T max) where T : IComparable<T>
    {
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentOutOfRangeException(nameof(min), min, $"min ({min}) must not be greater than max ({max}).");
        }
    }
}
