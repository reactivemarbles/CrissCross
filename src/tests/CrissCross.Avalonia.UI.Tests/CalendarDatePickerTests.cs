// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Calendar = Avalonia.Controls.Calendar;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the date picker and its calendar stay in step.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class CalendarDatePickerTests
{
    /// <summary>A moment with a time and an offset that no day in the calendar has.</summary>
    private static readonly DateTimeOffset Moment = new(2026, 3, 14, 15, 9, 26, TimeSpan.FromMinutes(345));

    /// <summary>Checks clicking opens the calendar, clicking again closes it, and it is only created when needed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_OpensAndClosesTheCalendar()
    {
        var picker = new CalendarDatePicker { Content = "Date" };
        using var host = new ControlHost(picker);
        await Assert.That(FindPopup(picker)).IsNull();

        host.Click(picker);
        var popup = FindPopup(picker)!;
        await Assert.That(picker.IsCalendarOpen).IsTrue();
        await Assert.That(popup.IsOpen).IsTrue();

        popup.IsOpen = false;
        await Assert.That(picker.IsCalendarOpen).IsFalse();

        picker.IsCalendarOpen = true;
        await Assert.That(FindPopup(picker)).IsSameReferenceAs(popup);
        await Assert.That(popup.IsOpen).IsTrue();
    }

    /// <summary>Checks a date set from code keeps its time and offset, and shows in the calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateFromCode_KeepsItsTimeAndOffset()
    {
        var picker = new CalendarDatePicker();
        using var host = new ControlHost(picker);
        picker.IsCalendarOpen = true;
        var calendar = GetCalendar(picker);

        picker.Date = Moment;

        await Assert.That(picker.Date!.Value.EqualsExact(Moment)).IsTrue();
        await Assert.That(DateOnly.FromDateTime(calendar.SelectedDate!.Value)).IsEqualTo(DateOnly.FromDateTime(Moment.DateTime));

        picker.Date = null;
        await Assert.That(calendar.SelectedDate).IsNull();
        await Assert.That(picker.Date).IsNull();
    }

    /// <summary>Checks picking a day sets the date in the local time zone and closes the calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickingADay_SetsTheDateAndCloses()
    {
        var day = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var picker = new CalendarDatePicker { Date = Moment };
        using var host = new ControlHost(picker);
        picker.IsCalendarOpen = true;

        GetCalendar(picker).SelectedDate = day;

        await Assert.That(picker.Date!.Value.EqualsExact(new(day, TimeZoneInfo.Local.GetUtcOffset(day)))).IsTrue();
        await Assert.That(picker.IsCalendarOpen).IsFalse();
    }

    /// <summary>Checks the display options reach the calendar, whether set before or after it opens.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayOptions_ReachTheCalendar()
    {
        var picker = new CalendarDatePicker { FirstDayOfWeek = DayOfWeek.Monday, IsTodayHighlighted = false };
        using var host = new ControlHost(picker);
        picker.IsCalendarOpen = true;
        var calendar = GetCalendar(picker);
        await Assert.That(calendar.FirstDayOfWeek).IsEqualTo(DayOfWeek.Monday);
        await Assert.That(calendar.IsTodayHighlighted).IsFalse();

        picker.FirstDayOfWeek = DayOfWeek.Friday;
        picker.IsTodayHighlighted = true;
        await Assert.That(calendar.FirstDayOfWeek).IsEqualTo(DayOfWeek.Friday);
        await Assert.That(calendar.IsTodayHighlighted).IsTrue();
    }

    /// <summary>Finds the picker's popup.</summary>
    /// <param name="picker">The picker.</param>
    /// <returns>The popup, or <see langword="null"/> before the calendar was first opened.</returns>
    private static Popup? FindPopup(CalendarDatePicker picker)
    {
        foreach (var child in picker.GetLogicalChildren())
        {
            if (child is Popup popup)
            {
                return popup;
            }
        }

        return null;
    }

    /// <summary>Gets the picker's calendar.</summary>
    /// <param name="picker">The picker, which must have been opened.</param>
    /// <returns>The calendar.</returns>
    private static Calendar GetCalendar(CalendarDatePicker picker) => (Calendar)FindPopup(picker)!.Child!;
}
