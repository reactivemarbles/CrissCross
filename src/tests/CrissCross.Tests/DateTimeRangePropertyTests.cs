// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks date range validation and membership over instants, offsets and ties.</summary>
public sealed class DateTimeRangePropertyTests
{
    /// <summary>The largest distance from the origin, in minutes.</summary>
    private const int MaximumMinutes = 200;

    /// <summary>The largest time zone offset, in hours.</summary>
    private const int MaximumOffsetHours = 14;

    /// <summary>Generates nearby instants in different offsets, so that equal instants are common.</summary>
    private static readonly Gen<DateTimeOffset> Instant = Gen.Select(
        Gen.Int[0, MaximumMinutes],
        Gen.Int[-MaximumOffsetHours, MaximumOffsetHours],
        static (minutes, offset) => new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero).AddMinutes(minutes).ToOffset(TimeSpan.FromHours(offset)));

    /// <summary>Checks validity, duration, message and membership together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_MatchesInstantArithmetic()
    {
        var limit = Gen.Int[0, MaximumMinutes].Select(static m => TimeSpan.FromMinutes(m)).Nullable();
        var inputs = Gen.Select(Instant.Nullable(), Instant.Nullable(), Gen.Bool, limit, Instant);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (start, end, inclusive, maximum, probe) = input;
            var range = new DateTimeRange(start, end, DateTimeRangePreset.Custom, null, inclusive, maximum);
            var ticks = end?.UtcTicks - start?.UtcTicks;
            var tooLong = ticks >= 0 && ticks > maximum?.Ticks;
            var valid = ticks >= 0 && !tooLong;
            var inside = valid
                && probe.UtcTicks >= start!.Value.UtcTicks
                && (probe.UtcTicks < end!.Value.UtcTicks || (inclusive && probe.UtcTicks == end.Value.UtcTicks));
            return range.HasValue == ticks.HasValue
                && range.IsReversed == ticks < 0
                && range.ExceedsMaximumDuration == tooLong
                && range.IsValid == valid
                && range.Duration.Ticks == Math.Max(0, ticks ?? 0)
                && range.ValidationMessage is null == valid
                && range.Contains(probe) == inside;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
