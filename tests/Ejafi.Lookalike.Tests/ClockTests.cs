namespace Ejafi.Lookalike.Tests;

public sealed class ClockTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    [Fact]
    public void UtcNow_ReturnsClockTime_WhenClockIsGiven()
    {
        var fake = new Fake(Reference.CreateClock(), _seed);

        fake.UtcNow.Should().Be(Reference.Date);
    }

    [Fact]
    public void UtcNow_FollowsClock_WhenClockAdvances()
    {
        var clock = Reference.CreateClock();
        var fake = new Fake(clock, _seed);

        clock.Advance(TimeSpan.FromDays(10));

        fake.UtcNow.Should().Be(new DateTime(2025, 6, 25, 0, 0, 0, DateTimeKind.Utc));
    }
}
