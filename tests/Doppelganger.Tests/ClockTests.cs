namespace Doppelganger.Tests;

public sealed class ClockTests(ITestOutputHelper output)
{
    private readonly int _seed = new TestInputs(output).SubjectSeed;

    [Fact]
    public void UtcNow_ReturnsClockTime_WhenClockIsGiven()
    {
        var doppel = new Doppel(Reference.CreateClock(), _seed);

        doppel.UtcNow.Should().Be(Reference.Date);
    }

    [Fact]
    public void UtcNow_FollowsClock_WhenClockAdvances()
    {
        var clock = Reference.CreateClock();
        var doppel = new Doppel(clock, _seed);

        clock.Advance(TimeSpan.FromDays(10));

        doppel.UtcNow.Should().Be(new DateTime(2025, 6, 25, 0, 0, 0, DateTimeKind.Utc));
    }
}
