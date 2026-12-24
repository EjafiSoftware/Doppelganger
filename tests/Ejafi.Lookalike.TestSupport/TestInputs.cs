using Xunit;

namespace Ejafi.Lookalike.TestSupport;

/// <summary>Draws a test's inputs from System.Random so that no test builds its inputs with the library it tests.</summary>
public sealed class TestInputs
{
    private const char FirstLetter = 'a';
    private const int LetterCount = 26;

    private readonly Random _random;

    public TestInputs(ITestOutputHelper output)
    {
        _random = new Random(new TestSeed(output).Value);
        SubjectSeed = _random.Next();
    }

    public int SubjectSeed { get; }

    public int DrawInt(int min, int max) => (int)_random.NextInt64(min, (long)max + 1);

    public long DrawLong() => _random.NextInt64(long.MinValue, long.MaxValue);

    public double DrawDouble(double min, double max) => min + (_random.NextDouble() * (max - min));

    public decimal DrawDecimal(decimal min, decimal max) =>
        Math.Round(min + ((decimal)_random.NextDouble() * (max - min)), 2);

    public string DrawText(int length) =>
        string.Create(length, _random, static (span, random) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                span[i] = (char)(FirstLetter + random.Next(LetterCount));
            }
        });

    public DateOnly DrawDay(DateOnly start, DateOnly end) =>
        DateOnly.FromDayNumber(DrawInt(start.DayNumber, end.DayNumber));
}
