// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;
using WindowsDayOfWeek = Windows.Globalization.DayOfWeek;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how the date picker synchronizes its calendar.</summary>
public sealed class CalendarDatePickerTests
{
    /// <summary>Opening creates a calendar that follows date, weekday and today-highlight changes and can be reopened.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OpenCalendar_CopiesPropertiesAndReusesPopup()
    {
        var result = true;
        await WinUiThread.Run(async () =>
        {
            var first = new DateTimeOffset(2024, 5, 10, 12, 0, 0, TimeSpan.Zero);
            var second = new DateTimeOffset(2024, 5, 20, 12, 0, 0, TimeSpan.Zero);
            var picker = new CalendarDatePicker { Date = first, FirstDayOfWeek = DayOfWeek.Monday, IsTodayHighlighted = true };
            await TestWindow.Show(picker, async () =>
            {
                picker.IsCalendarOpen = true;
                Calendar? calendar = null;
                foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(picker.XamlRoot))
                {
                    if (popup.Child is not Calendar child)
                    {
                        continue;
                    }

                    calendar = child;
                    break;
                }

                await Assert.That(calendar).IsNotNull();
                await Assert.That(calendar!.SelectedDate).IsEqualTo(first);
                await Assert.That(calendar.FirstDayOfWeek).IsEqualTo(WindowsDayOfWeek.Monday);
                await Assert.That(calendar.IsTodayHighlighted).IsTrue();

                picker.Date = second;
                picker.FirstDayOfWeek = DayOfWeek.Sunday;
                picker.IsTodayHighlighted = false;
                await Assert.That(calendar.SelectedDate).IsEqualTo(second);
                await Assert.That(calendar.FirstDayOfWeek).IsEqualTo(WindowsDayOfWeek.Sunday);
                await Assert.That(calendar.IsTodayHighlighted).IsFalse();

                picker.IsCalendarOpen = false;
                await Assert.That(picker.IsCalendarOpen).IsFalse();
                picker.IsCalendarOpen = true;
                await Assert.That(picker.IsCalendarOpen).IsTrue();
                await Assert.That(calendar.SelectedDate).IsEqualTo(second);
                picker.IsCalendarOpen = false;
            });
            result = picker.IsCalendarOpen;
        });

        await Assert.That(result).IsFalse();
    }
}
