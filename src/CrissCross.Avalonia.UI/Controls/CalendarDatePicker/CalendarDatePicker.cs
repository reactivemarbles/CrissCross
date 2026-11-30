// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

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

    /// <summary>The calendar shown in the popup, or <see langword="null"/> before it is created.</summary>
    private global::Avalonia.Controls.Calendar? _calendar;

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

    /// <inheritdoc />
    protected override void OnClick()
    {
        base.OnClick();

        InitializePopup();

        SetCurrentValue(IsCalendarOpenProperty, !IsCalendarOpen);
    }

    /// <inheritdoc />
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        // Initialize popup after the control is loaded to ensure visual tree is ready
        InitializePopup();
    }

    /// <summary>Copies the date chosen in the calendar to <see cref="Date"/>, using the local time zone offset, and then closes the calendar.</summary>
    /// <param name="sender">The calendar that raised the event.</param>
    /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
    protected virtual void OnSelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_calendar?.SelectedDate is not null)
        {
            var selectedDate = DateTime.SpecifyKind(_calendar.SelectedDate.Value, DateTimeKind.Unspecified);
            SetCurrentValue(
                DateProperty,
                new DateTimeOffset(selectedDate, TimeZoneInfo.Local.GetUtcOffset(selectedDate)));
        }

        if (!IsCalendarOpen)
        {
            return;
        }

        SetCurrentValue(IsCalendarOpenProperty, false);
    }

    /// <summary>Creates the calendar and popup once, keeps their settings in step with this control, and adds the popup to the visual tree.</summary>
    private void InitializePopup()
    {
        if (_popup is not null)
        {
            return;
        }

        var isTodayHighlighted = IsTodayHighlighted;
        var firstDayOfWeek = FirstDayOfWeek;

        _calendar = new global::Avalonia.Controls.Calendar { IsTodayHighlighted = isTodayHighlighted, FirstDayOfWeek = firstDayOfWeek, SelectedDate = Date?.DateTime, };

        var calendar = _calendar;
        _ = this.GetObservable(DateProperty).Subscribe(SyncCalendarDate);
        _ = this.GetObservable(IsTodayHighlightedProperty).Subscribe(SyncCalendarTodayHighlight);
        _ = calendar
            .GetObservable(global::Avalonia.Controls.Calendar.IsTodayHighlightedProperty)
            .Subscribe(SyncPickerTodayHighlight);
        _ = this.GetObservable(FirstDayOfWeekProperty).Subscribe(SyncCalendarFirstDayOfWeek);
        _ = calendar
            .GetObservable(global::Avalonia.Controls.Calendar.FirstDayOfWeekProperty)
            .Subscribe(SyncPickerFirstDayOfWeek);

        _calendar.SelectedDatesChanged += OnSelectedDatesChanged;

        _popup = new Popup { PlacementTarget = this, Placement = PlacementMode.Bottom, Child = _calendar, IsLightDismissEnabled = true, IsOpen = false, VerticalOffset = 1D, };

        var popup = _popup;
        _ = this.GetObservable(IsCalendarOpenProperty).Subscribe(SyncPopupOpenState);
        _ = popup.GetObservable(Popup.IsOpenProperty).Subscribe(SyncPickerOpenState);

        // Add popup to visual tree
        var adornerLayer = AdornerLayer.GetAdornerLayer(this);
        if (adornerLayer is not null)
        {
            adornerLayer.Children.Add(_popup);
        }
        else if (this.GetVisualParent() is Panel parent)
        {
            // Fallback: add to parent panel
            parent.Children.Add(_popup);
        }
    }

    /// <summary>Copies a new date from this control to the calendar.</summary>
    /// <param name="value">The new date, or <see langword="null"/> to clear the selection.</param>
    private void SyncCalendarDate(DateTimeOffset? value)
    {
        if (_calendar?.SelectedDate == value?.DateTime)
        {
            return;
        }

        _calendar!.SelectedDate = value?.DateTime;
    }

    /// <summary>Copies the today highlight setting from this control to the calendar.</summary>
    /// <param name="value"><see langword="true"/> to highlight today's date.</param>
    private void SyncCalendarTodayHighlight(bool value)
    {
        if (_calendar?.IsTodayHighlighted == value)
        {
            return;
        }

        _calendar!.IsTodayHighlighted = value;
    }

    /// <summary>Copies the today highlight setting from the calendar to this control.</summary>
    /// <param name="value"><see langword="true"/> when the calendar highlights today's date.</param>
    private void SyncPickerTodayHighlight(bool value)
    {
        if (IsTodayHighlighted == value)
        {
            return;
        }

        SetCurrentValue(IsTodayHighlightedProperty, value);
    }

    /// <summary>Copies the first day of the week from this control to the calendar.</summary>
    /// <param name="value">The new first day of the week.</param>
    private void SyncCalendarFirstDayOfWeek(DayOfWeek value)
    {
        if (_calendar?.FirstDayOfWeek == value)
        {
            return;
        }

        _calendar!.FirstDayOfWeek = value;
    }

    /// <summary>Copies the first day of the week from the calendar to this control.</summary>
    /// <param name="value">The first day of the week set on the calendar.</param>
    private void SyncPickerFirstDayOfWeek(DayOfWeek value)
    {
        if (FirstDayOfWeek == value)
        {
            return;
        }

        SetCurrentValue(FirstDayOfWeekProperty, value);
    }

    /// <summary>Opens or closes the popup to match this control.</summary>
    /// <param name="value"><see langword="true"/> to open the popup.</param>
    private void SyncPopupOpenState(bool value)
    {
        if (_popup?.IsOpen == value)
        {
            return;
        }

        _popup!.IsOpen = value;
    }

    /// <summary>Updates <see cref="IsCalendarOpen"/> when the popup opens or closes, for example after a click outside it.</summary>
    /// <param name="value"><see langword="true"/> when the popup is open.</param>
    private void SyncPickerOpenState(bool value)
    {
        if (IsCalendarOpen == value)
        {
            return;
        }

        SetCurrentValue(IsCalendarOpenProperty, value);
    }
}
