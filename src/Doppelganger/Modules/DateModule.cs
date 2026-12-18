namespace Doppelganger.Modules;

/// <summary>
/// Dates and times relative to <see cref="Doppel.ReferenceDate"/>. Set a fixed reference date
/// (along with a seed) when you need generated dates to be identical across runs.
/// </summary>
public sealed class DateModule(Doppel doppel)
{
    private Randomizer Random => doppel.Random;

    /// <summary>A moment within the past <paramref name="years"/> years.</summary>
    public DateTime Past(double years = 1, DateTime? from = null)
    {
        var reference = from ?? doppel.ReferenceDate;
        return reference - RandomSpan(TimeSpan.FromDays(365.25 * years));
    }

    /// <summary>A moment within the next <paramref name="years"/> years.</summary>
    public DateTime Future(double years = 1, DateTime? from = null)
    {
        var reference = from ?? doppel.ReferenceDate;
        return reference + RandomSpan(TimeSpan.FromDays(365.25 * years));
    }

    /// <summary>A moment within the past <paramref name="days"/> days.</summary>
    public DateTime Recent(double days = 1) => doppel.ReferenceDate - RandomSpan(TimeSpan.FromDays(days));

    /// <summary>A moment within the next <paramref name="days"/> days.</summary>
    public DateTime Soon(double days = 1) => doppel.ReferenceDate + RandomSpan(TimeSpan.FromDays(days));

    /// <summary>A moment between <paramref name="start"/> and <paramref name="end"/>, inclusive.</summary>
    public DateTime Between(DateTime start, DateTime end)
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "start must not be after end.");
        }

        return new DateTime(Random.Long(start.Ticks, end.Ticks), start.Kind);
    }

    /// <summary>A date between <paramref name="start"/> and <paramref name="end"/>, inclusive.</summary>
    public DateOnly Between(DateOnly start, DateOnly end)
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "start must not be after end.");
        }

        return DateOnly.FromDayNumber(Random.Int(start.DayNumber, end.DayNumber));
    }

    /// <summary>A <see cref="DateTimeOffset"/> (UTC) within the past <paramref name="years"/> years.</summary>
    public DateTimeOffset PastOffset(double years = 1) => new(DateTime.SpecifyKind(Past(years), DateTimeKind.Utc));

    /// <summary>A <see cref="DateTimeOffset"/> (UTC) within the next <paramref name="years"/> years.</summary>
    public DateTimeOffset FutureOffset(double years = 1) => new(DateTime.SpecifyKind(Future(years), DateTimeKind.Utc));

    /// <summary>A date of birth for someone aged between <paramref name="minAge"/> and <paramref name="maxAge"/>.</summary>
    public DateOnly Birthday(int minAge = 18, int maxAge = 80)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minAge);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAge, minAge);
        var today = DateOnly.FromDateTime(doppel.ReferenceDate);
        var latest = today.AddYears(-minAge);
        var earliest = today.AddYears(-(maxAge + 1)).AddDays(1);
        return Between(earliest, latest);
    }

    /// <summary>A time of day.</summary>
    public TimeOnly TimeOfDay() => new(Random.Long(0, TimeSpan.TicksPerDay - 1));

    /// <summary>A duration up to <paramref name="max"/> (defaults to one day).</summary>
    public TimeSpan Duration(TimeSpan? max = null) => RandomSpan(max ?? TimeSpan.FromDays(1));

    /// <summary>The name of a month, e.g. "March".</summary>
    public string Month() =>
        System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(Random.Int(1, 12));

    /// <summary>The name of a weekday, e.g. "Tuesday".</summary>
    public string Weekday() => Random.Enum<DayOfWeek>().ToString();

    private TimeSpan RandomSpan(TimeSpan max)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(max, TimeSpan.Zero);
        return TimeSpan.FromTicks(Random.Long(0, max.Ticks));
    }
}
