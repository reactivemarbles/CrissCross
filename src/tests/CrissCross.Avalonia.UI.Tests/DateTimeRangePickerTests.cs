// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using ReactiveUI;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the range picker fills in presets and reports each range.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class DateTimeRangePickerTests
{
    /// <summary>The moment that presets count from.</summary>
    private static readonly DateTimeOffset Now = new(2026, 3, 14, 15, 9, 26, TimeSpan.FromHours(10));

    /// <summary>Checks a preset, given as a value or as text, sets the dates and runs the command once.</summary>
    /// <param name="preset">The preset.</param>
    /// <param name="expected">The preset the control should report.</param>
    /// <param name="start">The expected start.</param>
    /// <param name="end">The expected end.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(DateTimeRangePreset.Today, DateTimeRangePreset.Today, "2026-03-14T00:00:00+10:00", "2026-03-14T15:09:26+10:00")]
    [Arguments("yesterday", DateTimeRangePreset.Yesterday, "2026-03-13T00:00:00+10:00", "2026-03-13T23:59:59.9999999+10:00")]
    [Arguments("LastSevenDays", DateTimeRangePreset.LastSevenDays, "2026-03-07T15:09:26+10:00", "2026-03-14T15:09:26+10:00")]
    [Arguments(DateTimeRangePreset.ThisMonth, DateTimeRangePreset.ThisMonth, "2026-03-01T00:00:00+10:00", "2026-03-14T15:09:26+10:00")]
    [Arguments("not a preset", DateTimeRangePreset.Custom, null, null)]
    [Arguments(null, DateTimeRangePreset.Custom, null, null)]
    public async Task Preset_SetsTheRange(object? preset, DateTimeRangePreset expected, string? start, string? end)
    {
        List<DateTimeRange> reported = [];
        var picker = new DateTimeRangePicker { ReferenceTime = Now, RangeChangedCommand = ReactiveCommand.Create<DateTimeRange>(reported.Add) };

        picker.ApplyPresetCommand.Execute(preset);

        await Assert.That(picker.SelectedPreset).IsEqualTo(expected);
        await Assert.That(picker.Start).IsEqualTo(Parse(start));
        await Assert.That(picker.End).IsEqualTo(Parse(end));
        await Assert.That(reported.Count).IsEqualTo(1);
        await Assert.That(picker.CurrentRange).IsSameReferenceAs(reported[0]);
    }

    /// <summary>Checks presets count from the clock when no moment is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PresetWithoutAMoment_UsesTheClock()
    {
        var picker = new DateTimeRangePicker { TimeProvider = new FixedTimeProvider() };

        picker.ApplyPreset(DateTimeRangePreset.Today);

        await Assert.That(picker.End).IsEqualTo(Now);
        await Assert.That(() => picker.TimeProvider = null!).Throws<ArgumentNullException>();
    }

    /// <summary>Checks dates set by hand update the range at once, and applying them reports it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DatesSetByHand_AreReportedWhenApplied()
    {
        List<DateTimeRange> reported = [];
        var picker = new DateTimeRangePicker { Start = Now, End = Now.AddDays(1) };
        await Assert.That(picker.CurrentRange!.Duration).IsEqualTo(TimeSpan.FromDays(1));

        picker.ApplyRangeCommand.Execute(null);
        picker.RangeChangedCommand = ReactiveCommand.Create<DateTimeRange>(reported.Add);
        picker.ApplyRangeCommand.Execute(null);

        await Assert.That(reported.Count).IsEqualTo(1);
        await Assert.That(reported[0].IsValid).IsTrue();
    }

    /// <summary>Reads a moment.</summary>
    /// <param name="text">The text, or <see langword="null"/>.</param>
    /// <returns>The moment, or <see langword="null"/>.</returns>
    private static DateTimeOffset? Parse(string? text) =>
        text is null ? null : DateTimeOffset.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>A clock that always shows the same moment.</summary>
    private sealed class FixedTimeProvider : TimeProvider
    {
        /// <inheritdoc/>
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        /// <inheritdoc/>
        public override DateTimeOffset GetUtcNow() => Now.ToUniversalTime();
    }
}
