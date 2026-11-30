// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Lets users select a date from a calendar that opens below the button.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:CalendarDatePicker /&gt;
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class CalendarDatePicker : Button
{
    /// <summary>Property for <see cref="IsCalendarOpen"/>.</summary>
    public static readonly DependencyProperty IsCalendarOpenProperty = DependencyProperty.Register(
        nameof(IsCalendarOpen),
        typeof(bool),
        typeof(CalendarDatePicker),
        new(false));

    /// <summary>Property for <see cref="IsTodayHighlighted"/>.</summary>
    public static readonly DependencyProperty IsTodayHighlightedProperty = DependencyProperty.Register(
        nameof(IsTodayHighlighted),
        typeof(bool),
        typeof(CalendarDatePicker),
        new(false));

    /// <summary>Property for <see cref="Date"/>.</summary>
    public static readonly DependencyProperty DateProperty = DependencyProperty.Register(
        nameof(Date),
        typeof(DateTimeOffset?),
        typeof(CalendarDatePicker),
        new(null));

    /// <summary>Property for <see cref="FirstDayOfWeek"/>.</summary>
    public static readonly DependencyProperty FirstDayOfWeekProperty = DependencyProperty.Register(
        nameof(FirstDayOfWeek),
        typeof(DayOfWeek),
        typeof(CalendarDatePicker),
        new(DateTimeHelper.GetCurrentDateFormat().FirstDayOfWeek));

    /// <summary>The calendar popup, created on the first click.</summary>
    private Popup? _popup;

    /// <summary>Gets or sets a value indicating whether the calendar highlights today. The default is false.</summary>
    public bool IsTodayHighlighted
    {
        get => (bool)GetValue(IsTodayHighlightedProperty);
        set => SetValue(IsTodayHighlightedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the calendar popup is open.</summary>
    [Bindable(true)]
    public bool IsCalendarOpen
    {
        get => (bool)GetValue(IsCalendarOpenProperty);
        set => SetValue(IsCalendarOpenProperty, value);
    }

    /// <summary>Gets or sets the first day shown in each week. The default comes from the current culture.</summary>
    public DayOfWeek FirstDayOfWeek
    {
        get => (DayOfWeek)GetValue(FirstDayOfWeekProperty);
        set => SetValue(FirstDayOfWeekProperty, value);
    }

    /// <summary>Gets or sets the selected date. The default is null, which means no date is selected.</summary>
    [Bindable(true)]
    public DateTimeOffset? Date
    {
        get => (DateTimeOffset?)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnClick()
    {
        base.OnClick();

        InitializePopup();

        SetCurrentValue(IsCalendarOpenProperty, !IsCalendarOpen);
    }

    /// <summary>Moves keyboard focus to the popup's child when the sender is a popup with a child.</summary>
    /// <param name="sender">The popup that opened.</param>
    /// <param name="e">The open notification. The handler does not use it.</param>
    protected virtual void OnPopupOpened(object? sender, EventArgs e)
    {
        if (sender is not Popup popup)
        {
            return;
        }

        if (popup.Child is null)
        {
            return;
        }

        _ = popup.Focus();
        _ = Keyboard.Focus(popup.Child);
    }

    /// <summary>Closes the popup after the calendar selection changes, if the popup is open.</summary>
    /// <param name="sender">The calendar whose selection changed.</param>
    /// <param name="e">The selection change. The handler does not use its contents.</param>
    protected virtual void OnSelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!IsCalendarOpen)
        {
            return;
        }

        SetCurrentValue(IsCalendarOpenProperty, false);
    }

    /// <summary>Creates the popup on demand and binds its calendar to the picker.</summary>
    private void InitializePopup()
    {
        if (_popup is not null)
        {
            return;
        }

        var calendar = new System.Windows.Controls.Calendar();
        _ = calendar.SetBinding(
            System.Windows.Controls.Calendar.SelectedDateProperty,
            new Binding(nameof(Date)) { Source = this, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged, Converter = new DateTimeOffsetToDateTimeConverter(), });
        _ = calendar.SetBinding(
            System.Windows.Controls.Calendar.IsTodayHighlightedProperty,
            new Binding(nameof(IsTodayHighlighted)) { Source = this, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged, });
        _ = calendar.SetBinding(
            System.Windows.Controls.Calendar.FirstDayOfWeekProperty,
            new Binding(nameof(FirstDayOfWeek)) { Source = this, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged, });

        calendar.SelectedDatesChanged += OnSelectedDatesChanged;

        _popup = new Popup
        {
            PlacementTarget = this,
            Placement = PlacementMode.Bottom,
            Child = calendar,
            Focusable = false,
            StaysOpen = false,
            VerticalOffset = 1D,
            VerticalAlignment = VerticalAlignment.Center,
            PopupAnimation = PopupAnimation.None,
            AllowsTransparency = true,
        };

        _ = _popup.SetBinding(
            Popup.IsOpenProperty,
            new Binding(nameof(IsCalendarOpen)) { Source = this, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged, });
    }
}
