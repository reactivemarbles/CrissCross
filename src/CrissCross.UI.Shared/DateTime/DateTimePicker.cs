// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SystemTimeProvider = System.TimeProvider;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Provides shared date and time picker state.</summary>
public partial class DateTimePicker
{
    /// <summary>The display format for the date and the 24-hour time.</summary>
    private const string DateTimeFormat = "dd.MM.yyyy HH:mm";

    /// <summary>Gets or sets the clock used to check whether a selected time has passed.</summary>
    /// <value>The clock. The default is the system clock.</value>
    public SystemTimeProvider TimeProvider { get; set; } = SystemTimeProvider.System;

    /// <summary>Gets or sets the selected date and time.</summary>
    /// <value>The selection with its time offset.</value>
    public DateTimeOffset SelectedDate
    {
        get => (DateTimeOffset)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>Gets or sets the start of the selectable date range.</summary>
    /// <value>The earliest allowed date and time. The default is the minimum date-time offset.</value>
    public DateTimeOffset DisplayDateStart
    {
        get => (DateTimeOffset)GetValue(DisplayDateStartProperty);
        set => SetValue(DisplayDateStartProperty, value);
    }

    /// <summary>Gets or sets the end of the selectable date range.</summary>
    /// <value>The latest allowed date and time.</value>
    public DateTimeOffset DisplayDateEnd
    {
        get => (DateTimeOffset)GetValue(DisplayDateEndProperty);
        set => SetValue(DisplayDateEndProperty, value);
    }
}
