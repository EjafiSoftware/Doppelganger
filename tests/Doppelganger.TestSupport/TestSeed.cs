using System.Globalization;
using Xunit;

namespace Doppelganger.TestSupport;

/// <summary>Gives each test a fresh seed, or the one in <c>DOPPELGANGER_SEED</c>, and writes it to the test output so a failing run can be replayed.</summary>
public sealed class TestSeed
{
    private const string VariableName = "DOPPELGANGER_SEED";

    public TestSeed(ITestOutputHelper output)
    {
        Value = ReadOverride() ?? System.Random.Shared.Next();
        output.WriteLine($"{VariableName}={Value.ToString(CultureInfo.InvariantCulture)}");
    }

    public int Value { get; }

    private static int? ReadOverride()
    {
        var text = Environment.GetEnvironmentVariable(VariableName);
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed)
            ? seed
            : throw new InvalidOperationException($"{VariableName} must be an integer, but was '{text}'.");
    }
}
