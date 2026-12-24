using System.Diagnostics;
using System.Globalization;

namespace Ejafi.Lookalike.Generators;

/// <summary>Fills date and time fields with UTC values in whole seconds, relative to <see cref="Generator.UtcNow"/>, which a test fixes with a fake clock to get the same dates on every run.</summary>
public readonly struct DateModule(Generator generator)
{
    private const double DaysPerYear = 365.25;

    private RandomSource Random => generator.Random;

    /// <summary>Supplies a moment up to <paramref name="years"/> years before <paramref name="from"/> or <see cref="Generator.UtcNow"/>.</summary>
    /// <exception cref="ArgumentException"><paramref name="from"/> is a local time.</exception>
    public DateTime Past(double years = 1, DateTime? from = null) =>
        DrawBefore(ReadReference(from, nameof(from)), TimeSpan.FromDays(DaysPerYear * years));

    /// <summary>Supplies a moment up to <paramref name="years"/> years after <paramref name="from"/> or <see cref="Generator.UtcNow"/>.</summary>
    /// <exception cref="ArgumentException"><paramref name="from"/> is a local time.</exception>
    public DateTime Future(double years = 1, DateTime? from = null) =>
        DrawAfter(ReadReference(from, nameof(from)), TimeSpan.FromDays(DaysPerYear * years));

    /// <summary>Supplies a moment up to <paramref name="days"/> days before <see cref="Generator.UtcNow"/>.</summary>
    public DateTime Recent(double days = 1) => DrawBefore(generator.UtcNow, TimeSpan.FromDays(days));

    /// <summary>Supplies a moment up to <paramref name="days"/> days after <see cref="Generator.UtcNow"/>.</summary>
    public DateTime Soon(double days = 1) => DrawAfter(generator.UtcNow, TimeSpan.FromDays(days));

    /// <summary>Supplies a moment in an inclusive range, reading unspecified bounds as UTC.</summary>
    /// <exception cref="ArgumentException"><paramref name="start"/> or <paramref name="end"/> is a local time.</exception>
    public DateTime Between(DateTime start, DateTime end)
    {
        var earliest = ReadAsUtc(start, nameof(start));
        var latest = ReadAsUtc(end, nameof(end));
        if (earliest > latest)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "start must not be after end.");
        }

        return DrawMoment(earliest, latest);
    }

    /// <summary>Supplies a date in an inclusive range.</summary>
    public DateOnly Between(DateOnly start, DateOnly end)
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "start must not be after end.");
        }

        return DateOnly.FromDayNumber(Random.Int(start.DayNumber, end.DayNumber));
    }

    /// <summary>Supplies a date of birth for someone whose age on the day of <see cref="Generator.UtcNow"/> is in an inclusive range, where a February 29 birthday counts on February 28 in common years.</summary>
    public DateOnly Birthday(int minAge = 18, int maxAge = 80)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minAge);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAge, minAge);
        var today = DateOnly.FromDateTime(generator.UtcNow);
        var latest = today.AddYears(-minAge);
        var earliest = today.AddYears(-(maxAge + 1)).AddDays(1);
        if (HasReachedAge(earliest, maxAge + 1, today))
        {
            earliest = earliest.AddDays(1);
        }

        return Between(earliest, latest);
    }

    /// <summary>Supplies a time of day for a schedule or appointment field.</summary>
    public TimeOnly TimeOfDay() => new(DrawTicks(0, TimeSpan.TicksPerDay - 1));

    /// <summary>Supplies an elapsed time up to <paramref name="max"/>, or up to one day when it isn't passed, in whole seconds unless <paramref name="max"/> is under one second.</summary>
    public TimeSpan Duration(TimeSpan? max = null)
    {
        var limit = max ?? TimeSpan.FromDays(1);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, TimeSpan.Zero, nameof(max));
        var ticks = limit < TimeSpan.FromSeconds(1) ? Random.Long(0, limit.Ticks) : DrawTicks(0, limit.Ticks);
        return TimeSpan.FromTicks(ticks);
    }

    /// <summary>Supplies an English month name such as "March".</summary>
    public string Month() => CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(Random.Int(1, 12));

    /// <summary>Supplies an English weekday name such as "Tuesday".</summary>
    public string Weekday() => Random.Enum<DayOfWeek>().ToString();

    private static DateTime ReadAsUtc(DateTime value, string parameterName) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        DateTimeKind.Local => throw new ArgumentException(
            "Pass a UTC or unspecified time, because a local time is a different moment in each machine's time zone.",
            parameterName),
        _ => throw new UnreachableException(),
    };

    internal static int CalculateAge(DateOnly dateOfBirth, DateOnly day)
    {
        var age = day.Year - dateOfBirth.Year;
        return HasReachedAge(dateOfBirth, age, day) ? age : age - 1;
    }

    private static bool HasReachedAge(DateOnly dateOfBirth, int age, DateOnly day) => dateOfBirth.AddYears(age) <= day;

    private DateTime ReadReference(DateTime? from, string parameterName) =>
        from is { } value ? ReadAsUtc(value, parameterName) : generator.UtcNow;

    private DateTime DrawBefore(DateTime reference, TimeSpan span)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(span, TimeSpan.Zero);
        return DrawMoment(reference - span, reference);
    }

    private DateTime DrawAfter(DateTime reference, TimeSpan span)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(span, TimeSpan.Zero);
        return DrawMoment(reference, reference + span);
    }

    private DateTime DrawMoment(DateTime earliest, DateTime latest) =>
        new(DrawTicks(earliest.Ticks, latest.Ticks), DateTimeKind.Utc);

    private long DrawTicks(long min, long max)
    {
        var firstWholeSecond = (min + TimeSpan.TicksPerSecond - 1) / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond;
        var lastWholeSecond = max / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond;
        if (firstWholeSecond > lastWholeSecond)
        {
            return Random.Long(min, max);
        }

        return firstWholeSecond + (Random.Long(0, (lastWholeSecond - firstWholeSecond) / TimeSpan.TicksPerSecond) * TimeSpan.TicksPerSecond);
    }
}
