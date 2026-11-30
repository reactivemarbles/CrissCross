// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Layout;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control that lets the user select a date and a time. It shows a date picker and a time picker side by side.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimePicker: {SelectedDate}")]
public class DateTimePicker : StackPanel
{
    /// <summary>Identifies the <see cref="SelectedDate"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeOffset?> SelectedDateProperty =
        AvaloniaProperty.Register<DateTimePicker, DateTimeOffset?>(nameof(SelectedDate));

    /// <summary>The child picker for the date.</summary>
    private readonly global::Avalonia.Controls.DatePicker _datePicker;

    /// <summary>The child picker for the time.</summary>
    private readonly global::Avalonia.Controls.TimePicker _timePicker;

    /// <summary>Initializes a new instance of the <see cref="DateTimePicker"/> class.</summary>
    public DateTimePicker()
    {
        const double defaultSpacing = 4.0;

        Orientation = Orientation.Horizontal;
        Spacing = defaultSpacing;

        _datePicker = new();
        _timePicker = new();

        Children.Add(_datePicker);
        Children.Add(_timePicker);

        _datePicker.PropertyChanged += (s, e) =>
        {
            if (e.Property != global::Avalonia.Controls.DatePicker.SelectedDateProperty)
            {
                return;
            }

            UpdateSelectedDate();
        };

        _timePicker.PropertyChanged += (s, e) =>
        {
            if (e.Property != global::Avalonia.Controls.TimePicker.SelectedTimeProperty)
            {
                return;
            }

            UpdateSelectedDate();
        };
    }

    /// <summary>
    /// Gets or sets the selected date and time. When the user changes a picker, the value is rebuilt from both pickers, using the offset of the picked date.
    /// It becomes null if either picker has no selection. Setting this property does not update the pickers.
    /// </summary>
    public DateTimeOffset? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>Rebuilds <see cref="SelectedDate"/> from the two child pickers.</summary>
    private void UpdateSelectedDate()
    {
        if (_datePicker.SelectedDate.HasValue && _timePicker.SelectedTime.HasValue)
        {
            var date = _datePicker.SelectedDate.Value;
            var time = _timePicker.SelectedTime.Value;
            SelectedDate = new DateTimeOffset(
                date.Year,
                date.Month,
                date.Day,
                time.Hours,
                time.Minutes,
                time.Seconds,
                date.Offset);
        }
        else
        {
            SelectedDate = null;
        }
    }
}
