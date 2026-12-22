// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A button that opens a calendar in a popup so the user can pick a date.</summary>
[System.Diagnostics.DebuggerDisplay("CalendarDatePicker: {IsTodayHighlighted}")]
public class CalendarDatePicker : global::Avalonia.Controls.Button
{
    /// <summary>Identifies the <see cref="IsCalendarOpen"/> styled property. The default value is <see langword="false"/>.</summary>
    public static readonly StyledProperty<bool> IsCalendarOpenProperty = AvaloniaProperty.Register<
        CalendarDatePicker,
        bool
    >(nameof(IsCalendarOpen), false);

    /// <summary>Identifies the <see cref="IsTodayHighlighted"/> styled property. The default value is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool> IsTodayHighlightedProperty = AvaloniaProperty.Register<
        CalendarDatePicker,
        bool
    >(nameof(IsTodayHighlighted), true);

    /// <summary>Identifies the <see cref="Date"/> styled property. The default value is <see langword="null"/>.</summary>
    public static readonly StyledProperty<DateTimeOffset?> DateProperty = AvaloniaProperty.Register<
        CalendarDatePicker,
        DateTimeOffset?
    >(nameof(Date));

    /// <summary>Identifies the <see cref="FirstDayOfWeek"/> styled property. The default value is Sunday.</summary>
    public static readonly StyledProperty<DayOfWeek> FirstDayOfWeekProperty = AvaloniaProperty.Register<
        CalendarDatePicker,
        DayOfWeek
    >(nameof(FirstDayOfWeek), DayOfWeek.Sunday);

    /// <summary>The popup that holds the calendar, or <see langword="null"/> before it is created.</summary>
    private Popup? _popup;

    /// <summary>Gets or sets a value indicating whether the calendar highlights today's date. The default is <see langword="true"/>.</summary>
    public bool IsTodayHighlighted
    {
        get => GetValue(IsTodayHighlightedProperty);
        set => SetValue(IsTodayHighlightedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the calendar popup is shown. Clicking the button switches it.</summary>
    public bool IsCalendarOpen
    {
        get => GetValue(IsCalendarOpenProperty);
        set => SetValue(IsCalendarOpenProperty, value);
    }

    /// <summary>Gets or sets the day that the calendar shows as the start of the week. The default is Sunday.</summary>
    public DayOfWeek FirstDayOfWeek
    {
        get => GetValue(FirstDayOfWeekProperty);
        set => SetValue(FirstDayOfWeekProperty, value);
    }

    /// <summary>Gets or sets the chosen date, or <see langword="null"/> when none is chosen. A calendar choice uses the local time zone offset.</summary>
    public DateTimeOffset? Date
    {
        get => GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    /// <summary>Opens or closes the calendar.</summary>
    protected override void OnClick()
    {
        base.OnClick();
        SetCurrentValue(IsCalendarOpenProperty, !IsCalendarOpen);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);
        base.OnPropertyChanged(change);
        if (change.Property != IsCalendarOpenProperty || !IsCalendarOpen || _popup is not null)
        {
            return;
        }

        CreatePopup();
    }

    /// <summary>Copies the day picked in the calendar to <see cref="Date"/>, in the local time zone, and closes the calendar.</summary>
    /// <param name="sender">The calendar.</param>
    /// <param name="e">The selection change data.</param>
    protected virtual void OnSelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        // A date set from code also selects its day here, and must keep its own time and offset.
        if (sender is global::Avalonia.Controls.Calendar { SelectedDate: { } selected } && DateOnly.FromDateTime(selected) != (Date is { } date ? DateOnly.FromDateTime(date.DateTime) : null))
        {
            var selectedDate = DateTime.SpecifyKind(selected, DateTimeKind.Unspecified);
            SetCurrentValue(DateProperty, new DateTimeOffset(selectedDate, TimeZoneInfo.Local.GetUtcOffset(selectedDate)));
        }

        SetCurrentValue(IsCalendarOpenProperty, false);
    }

    /// <summary>Creates the calendar and the popup that holds it, and keeps both in step with this control.</summary>
    private void CreatePopup()
    {
        var calendar = new global::Avalonia.Controls.Calendar { SelectedDate = Date?.DateTime };
        KeepInStep(calendar, global::Avalonia.Controls.Calendar.IsTodayHighlightedProperty, IsTodayHighlightedProperty);
        KeepInStep(calendar, global::Avalonia.Controls.Calendar.FirstDayOfWeekProperty, FirstDayOfWeekProperty);
        _ = this.GetObservable(DateProperty).Subscribe(date => calendar.SelectedDate = date?.DateTime);
        calendar.SelectedDatesChanged += OnSelectedDatesChanged;

        _popup = new() { PlacementTarget = this, Placement = PlacementMode.Bottom, Child = calendar, IsLightDismissEnabled = true, VerticalOffset = 1D, };
        LogicalChildren.Add(_popup);
        KeepInStep(_popup, Popup.IsOpenProperty, IsCalendarOpenProperty);
    }

    /// <summary>Binds a property of a part to a property of this control, in both directions.</summary>
    /// <param name="part">The part.</param>
    /// <param name="partProperty">The part's property.</param>
    /// <param name="property">This control's property.</param>
    private void KeepInStep(AvaloniaObject part, AvaloniaProperty partProperty, AvaloniaProperty property) =>
        part[partProperty.Bind().WithMode(BindingMode.TwoWay)] = this[property.Bind().WithMode(BindingMode.TwoWay)];
}
