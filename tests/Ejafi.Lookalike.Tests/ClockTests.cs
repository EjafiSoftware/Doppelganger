namespace Ejafi.Lookalike.Tests;

public sealed class ClockTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    [Fact]
    public void UtcNow_ReturnsClockTime_WhenClockIsGiven()
    {
        var generator = new Generator(Reference.CreateClock(), _seed);

        generator.UtcNow.Should().Be(Reference.Date);
    }

    [Fact]
    public void UtcNow_FollowsClock_WhenClockAdvances()
    {
        var clock = Reference.CreateClock();
        var generator = new Generator(clock, _seed);

        clock.Advance(TimeSpan.FromDays(10));

        generator.UtcNow.Should().Be(new DateTime(2025, 6, 25, 0, 0, 0, DateTimeKind.Utc));
    }
}
