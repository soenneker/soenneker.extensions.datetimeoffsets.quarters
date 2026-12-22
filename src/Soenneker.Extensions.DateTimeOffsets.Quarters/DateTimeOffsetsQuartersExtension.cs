using System;
using System.Diagnostics.Contracts;

namespace Soenneker.Extensions.DateTimeOffsets.Quarters;

/// <summary>
/// Provides extension methods for <see cref="DateTimeOffset"/> that operate on quarter boundaries,
/// including helpers that compute quarter starts/ends in a specified time zone while returning UTC instants.
/// </summary>
public static class DateTimeOffsetsQuartersExtension
{
    /// <summary>
    /// Returns the start of the quarter containing <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The value to adjust.</param>
    /// <returns>
    /// A <see cref="DateTimeOffset"/> representing the first moment of the quarter containing <paramref name="dateTimeOffset"/>.
    /// </returns>
    /// <remarks>
    /// No time zone conversion is performed and the offset is preserved. Quarter boundaries are Jan/Apr/Jul/Oct 1 at 00:00:00.
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToStartOfQuarter(this DateTimeOffset dateTimeOffset)
    {
        (int year, int month, _) = dateTimeOffset.DateTime;
        return new DateTimeOffset(year, (month - 1) / 3 * 3 + 1, 1, 0, 0, 0, dateTimeOffset.Offset);
    }

    /// <summary>
    /// Returns the end of the quarter containing <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The value to adjust.</param>
    /// <returns>
    /// A <see cref="DateTimeOffset"/> representing the last tick of the quarter containing <paramref name="dateTimeOffset"/>.
    /// </returns>
    /// <remarks>
    /// Computed as one tick before the start of the next quarter. No time zone conversion is performed and the offset is preserved.
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToEndOfQuarter(this DateTimeOffset dateTimeOffset) =>
        ShiftQuarterStart(dateTimeOffset, 1).AddTicks(-1);

    /// <summary>
    /// Returns the start of the next quarter relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The value to adjust.</param>
    /// <returns>A <see cref="DateTimeOffset"/> representing the first moment of the next quarter.</returns>
    /// <remarks>No time zone conversion is performed and the offset is preserved.</remarks>
    [Pure]
    public static DateTimeOffset ToStartOfNextQuarter(this DateTimeOffset dateTimeOffset) =>
        ShiftQuarterStart(dateTimeOffset, 1);

    /// <summary>
    /// Returns the start of the previous quarter relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The value to adjust.</param>
    /// <returns>A <see cref="DateTimeOffset"/> representing the first moment of the previous quarter.</returns>
    /// <remarks>No time zone conversion is performed and the offset is preserved.</remarks>
    [Pure]
    public static DateTimeOffset ToStartOfPreviousQuarter(this DateTimeOffset dateTimeOffset) =>
        ShiftQuarterStart(dateTimeOffset, -1);

    /// <summary>
    /// Returns the end of the next quarter relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The value to adjust.</param>
    /// <returns>A <see cref="DateTimeOffset"/> representing the last tick of the next quarter.</returns>
    /// <remarks>
    /// Computed as one tick before the start of the quarter after next. No time zone conversion is performed and the offset is preserved.
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToEndOfNextQuarter(this DateTimeOffset dateTimeOffset) =>
        ShiftQuarterStart(dateTimeOffset, 2).AddTicks(-1);

    /// <summary>
    /// Returns the end of the previous quarter relative to <paramref name="dateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The value to adjust.</param>
    /// <returns>A <see cref="DateTimeOffset"/> representing the last tick of the previous quarter.</returns>
    /// <remarks>
    /// Computed as one tick before the start of the current quarter. No time zone conversion is performed and the offset is preserved.
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToEndOfPreviousQuarter(this DateTimeOffset dateTimeOffset) =>
        dateTimeOffset.ToStartOfQuarter()
                      .AddTicks(-1);

    /// <summary>
    /// Computes the start of the quarter in <paramref name="tz"/> that contains the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="utcInstant">
    /// An instant in time. It is normalized to UTC before conversion and treated as an instant (not a local wall time).
    /// </param>
    /// <param name="tz">The time zone whose local calendar rules determine quarter boundaries.</param>
    /// <returns>
    /// A UTC <see cref="DateTimeOffset"/> representing the start of the quarter in <paramref name="tz"/> that contains <paramref name="utcInstant"/>.
    /// </returns>
    /// <remarks>
    /// This computes the boundary as a local wall time (00:00 on the quarter start date) and maps it to UTC using the time zone's
    /// rules at that wall time (DST-safe).
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToStartOfTzQuarter(this DateTimeOffset utcInstant, TimeZoneInfo tz) =>
        ToStartOfTzQuarterAtOffset(utcInstant, tz, 0);

    /// <summary>
    /// Computes the end of the quarter in <paramref name="tz"/> that contains the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="utcInstant">
    /// An instant in time. It is normalized to UTC before conversion and treated as an instant (not a local wall time).
    /// </param>
    /// <param name="tz">The time zone whose local calendar rules determine quarter boundaries.</param>
    /// <returns>A UTC <see cref="DateTimeOffset"/> representing the last tick of the quarter in <paramref name="tz"/>.</returns>
    /// <remarks>
    /// Computed as one tick before the start of the next quarter in <paramref name="tz"/> (DST-safe).
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToEndOfTzQuarter(this DateTimeOffset utcInstant, TimeZoneInfo tz) =>
        ToStartOfTzQuarterAtOffset(utcInstant, tz, 1).AddTicks(-1);

    /// <summary>
    /// Computes the start of the next quarter in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="utcInstant">
    /// An instant in time. It is normalized to UTC before conversion and treated as an instant (not a local wall time).
    /// </param>
    /// <param name="tz">The time zone whose local calendar rules determine quarter boundaries.</param>
    /// <returns>A UTC <see cref="DateTimeOffset"/> representing the start of the next quarter in <paramref name="tz"/>.</returns>
    [Pure]
    public static DateTimeOffset ToStartOfNextTzQuarter(this DateTimeOffset utcInstant, TimeZoneInfo tz) =>
        ToStartOfTzQuarterAtOffset(utcInstant, tz, 1);

    /// <summary>
    /// Computes the start of the previous quarter in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="utcInstant">
    /// An instant in time. It is normalized to UTC before conversion and treated as an instant (not a local wall time).
    /// </param>
    /// <param name="tz">The time zone whose local calendar rules determine quarter boundaries.</param>
    /// <returns>A UTC <see cref="DateTimeOffset"/> representing the start of the previous quarter in <paramref name="tz"/>.</returns>
    [Pure]
    public static DateTimeOffset ToStartOfPreviousTzQuarter(this DateTimeOffset utcInstant, TimeZoneInfo tz) =>
        ToStartOfTzQuarterAtOffset(utcInstant, tz, -1);

    /// <summary>
    /// Computes the end of the next quarter in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="utcInstant">
    /// An instant in time. It is normalized to UTC before conversion and treated as an instant (not a local wall time).
    /// </param>
    /// <param name="tz">The time zone whose local calendar rules determine quarter boundaries.</param>
    /// <returns>A UTC <see cref="DateTimeOffset"/> representing the last tick of the next quarter in <paramref name="tz"/>.</returns>
    /// <remarks>
    /// Computed as one tick before the start of the quarter after next in <paramref name="tz"/> (DST-safe).
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToEndOfNextTzQuarter(this DateTimeOffset utcInstant, TimeZoneInfo tz) =>
        ToStartOfTzQuarterAtOffset(utcInstant, tz, 2).AddTicks(-1);

    /// <summary>
    /// Computes the end of the previous quarter in <paramref name="tz"/> relative to the instant <paramref name="utcInstant"/>,
    /// returning the result as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="utcInstant">
    /// An instant in time. It is normalized to UTC before conversion and treated as an instant (not a local wall time).
    /// </param>
    /// <param name="tz">The time zone whose local calendar rules determine quarter boundaries.</param>
    /// <returns>A UTC <see cref="DateTimeOffset"/> representing the last tick of the previous quarter in <paramref name="tz"/>.</returns>
    /// <remarks>
    /// Computed as one tick before the start of the current quarter in <paramref name="tz"/> (DST-safe).
    /// </remarks>
    [Pure]
    public static DateTimeOffset ToEndOfPreviousTzQuarter(this DateTimeOffset utcInstant, TimeZoneInfo tz) =>
        ToStartOfTzQuarterAtOffset(utcInstant, tz, 0).AddTicks(-1);

    [Pure]
    private static DateTimeOffset ToStartOfTzQuarterAtOffset(DateTimeOffset utcInstant, TimeZoneInfo tz, int quarterOffset)
    {
        if (ReferenceEquals(tz, TimeZoneInfo.Utc))
        {
            DateTimeOffset utc = utcInstant.ToUniversalTime();
            return quarterOffset == 0 ? utc.ToStartOfQuarter() : ShiftQuarterStart(utc, quarterOffset);
        }

        DateTime local = TimeZoneInfo.ConvertTimeFromUtc(utcInstant.UtcDateTime, tz);
        (int year, int month, _) = local;
        int startMonth = (month - 1) / 3 * 3 + 1;
        var localStart = new DateTime(year, startMonth, 1);
        if (quarterOffset != 0)
            localStart = localStart.AddMonths(quarterOffset * 3);

        ref var cache = ref _lastBoundary;
        bool sameZone = ReferenceEquals(cache.Zone, tz);
        if (sameZone)
        {
            if (cache.Local == localStart)
                return cache.Utc;
            if (cache.PreviousLocal == localStart)
                return cache.PreviousUtc;
        }

        DateTimeOffset resolved = ResolveUncached(localStart, tz);
        if (sameZone)
        {
            cache.PreviousLocal = cache.Local;
            cache.PreviousUtc = cache.Utc;
        }
        else
        {
            cache.Zone = tz;
            cache.PreviousLocal = localStart;
            cache.PreviousUtc = resolved;
        }

        cache.Local = localStart;
        cache.Utc = resolved;
        return resolved;
    }

    // Keep both ends of a range on this thread. Changing zones replaces both entries.
    [System.ThreadStatic]
    private static (TimeZoneInfo? Zone, DateTime Local, DateTimeOffset Utc, DateTime PreviousLocal, DateTimeOffset PreviousUtc) _lastBoundary;

    private static DateTimeOffset ResolveUncached(DateTime localStart, TimeZoneInfo tz)
    {
        while (tz.IsInvalidTime(localStart))
            localStart = localStart.AddMinutes(1);

        DateTime utcStart;

        if (tz.IsAmbiguousTime(localStart))
        {
            TimeSpan[] offsets = tz.GetAmbiguousTimeOffsets(localStart);
            TimeSpan earlierOffset = offsets[0] >= offsets[1] ? offsets[0] : offsets[1];
            utcStart = DateTime.SpecifyKind(localStart - earlierOffset, DateTimeKind.Utc);
        }
        else
        {
            utcStart = TimeZoneInfo.ConvertTimeToUtc(localStart, tz);
        }

        return new DateTimeOffset(utcStart, TimeSpan.Zero);
    }

    private static DateTimeOffset ShiftQuarterStart(DateTimeOffset dateTimeOffset, int quarterOffset)
    {
        (int year, int month, _) = dateTimeOffset.DateTime;

        // Preserve the original validation order near the representable limits.
        if (year is 1 or 9999)
            return dateTimeOffset.ToStartOfQuarter().AddMonths(quarterOffset * 3);

        int target = ((month - 1) / 3 + quarterOffset) * 3 + 1;
        if (target > 12)
        {
            target -= 12;
            year++;
        }
        else if (target < 1)
        {
            target += 12;
            year--;
        }

        return new DateTimeOffset(year, target, 1, 0, 0, 0, dateTimeOffset.Offset);
    }
}
