// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Opens a calendar from a button so the user can choose a date.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CalendarDatePicker : Button
{
    /// <summary>Property for <see cref="IsCalendarOpen"/>.</summary>
    public static readonly DependencyProperty IsCalendarOpenProperty = DependencyProperty.Register(
        nameof(IsCalendarOpen),
        typeof(bool),
        typeof(CalendarDatePicker),
        new(false, static (d, _) => ((CalendarDatePicker)d).UpdatePopup()));

    /// <summary>Property for <see cref="IsTodayHighlighted"/>.</summary>
    public static readonly DependencyProperty IsTodayHighlightedProperty = DependencyProperty.Register(
        nameof(IsTodayHighlighted),
        typeof(bool),
        typeof(CalendarDatePicker),
        new(false, static (d, _) => ((CalendarDatePicker)d).UpdateCalendar()));

    /// <summary>Property for <see cref="Date"/>.</summary>
    public static readonly DependencyProperty DateProperty = DependencyProperty.Register(
        nameof(Date),
        typeof(DateTimeOffset?),
        typeof(CalendarDatePicker),
        new(null, static (d, _) => ((CalendarDatePicker)d).UpdateCalendar()));

    /// <summary>Property for <see cref="FirstDayOfWeek"/>.</summary>
    public static readonly DependencyProperty FirstDayOfWeekProperty = DependencyProperty.Register(
        nameof(FirstDayOfWeek),
        typeof(DayOfWeek),
        typeof(CalendarDatePicker),
        new(DateTimeHelper.GetCurrentDateFormat().FirstDayOfWeek, static (d, _) => ((CalendarDatePicker)d).UpdateCalendar()));

    /// <summary>The space between the button and the calendar.</summary>
    private const double PopupGap = 1D;

    /// <summary>Stops the copies between the properties and the parts from repeating.</summary>
    private readonly ChangeGate _update = new();

    /// <summary>The calendar popup, created when it first opens.</summary>
    private Popup? _popup;

    /// <summary>The calendar in the popup.</summary>
    private Calendar? _calendar;

    /// <summary>Initializes a new instance of the <see cref="CalendarDatePicker"/> class.</summary>
    public CalendarDatePicker()
    {
        DefaultStyleKey = typeof(CalendarDatePicker);
        Click += static (sender, _) => ((CalendarDatePicker)sender).ToggleCalendar();
        Unloaded += UnloadedEvents.Create<CalendarDatePicker>(static element => element.IsCalendarOpen = false);
    }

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
    protected override void OnApplyTemplate()
    {
        // An icon can have only one parent, so each picker needs its own instead of one from the style.
        if (Icon is null && ReadLocalValue(IconProperty) == DependencyProperty.UnsetValue)
        {
            Icon = new SymbolIcon { Symbol = SymbolRegular.CalendarRtl24 };
        }

        base.OnApplyTemplate();
    }

    /// <summary>Moves keyboard focus to the calendar when the popup opens.</summary>
    /// <param name="sender">The popup that opened.</param>
    /// <param name="e">The open notification. The handler does not use it.</param>
    protected virtual void OnPopupOpened(object? sender, object e)
    {
        if (sender is not Popup { Child: Control child })
        {
            return;
        }

        _ = child.Focus(FocusState.Programmatic);
    }

    /// <summary>Closes the popup after the calendar selection changes, if the popup is open.</summary>
    /// <param name="sender">The calendar whose selection changed.</param>
    /// <param name="e">The selection change. The handler does not use its contents.</param>
    protected virtual void OnSelectedDatesChanged(object? sender, CalendarViewSelectedDatesChangedEventArgs e) => IsCalendarOpen = false;

    /// <summary>Opens the calendar, or closes it when it is open.</summary>
    private void ToggleCalendar() => IsCalendarOpen = !IsCalendarOpen;

    /// <summary>Shows or hides the popup to match <see cref="IsCalendarOpen"/>.</summary>
    private void UpdatePopup()
    {
        if (!IsCalendarOpen)
        {
            if (_popup is not null)
            {
                _popup.IsOpen = false;
            }

            return;
        }

        if (XamlRoot is null)
        {
            // A popup needs a window, so a picker outside of one opens when it loads.
            Loaded += OnLoadedWhileOpen;
            return;
        }

        InitializePopup();
        UpdateCalendar();
        _calendar!.RequestedTheme = ActualTheme;
        _popup!.XamlRoot = XamlRoot;
        _popup.IsOpen = true;
    }

    /// <summary>Opens the calendar that was requested before the picker had a window.</summary>
    /// <param name="sender">The picker.</param>
    /// <param name="e">The load data. The handler does not use it.</param>
    private void OnLoadedWhileOpen(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoadedWhileOpen;
        UpdatePopup();
    }

    /// <summary>Creates the popup and its calendar on demand.</summary>
    private void InitializePopup()
    {
        if (_popup is not null)
        {
            return;
        }

        _calendar = new();
        _calendar.SelectedDatesChanged += OnCalendarSelectionChanged;
        _popup = new()
        {
            PlacementTarget = this,
            DesiredPlacement = PopupPlacementMode.BottomEdgeAlignedLeft,
            Child = _calendar,
            IsLightDismissEnabled = true,
            ShouldConstrainToRootBounds = false,
            VerticalOffset = PopupGap,
        };
        _popup.Opened += OnPopupOpened;
        _popup.Closed += (_, _) => IsCalendarOpen = false;
    }

    /// <summary>Copies the picker's properties to the calendar.</summary>
    private void UpdateCalendar()
    {
        if (_calendar is null || !_update.TryEnter())
        {
            return;
        }

        try
        {
            _calendar.IsTodayHighlighted = IsTodayHighlighted;
            _calendar.FirstDayOfWeek = Calendar.ToWindowsDay(FirstDayOfWeek);
            _calendar.SelectedDate = Date;
        }
        finally
        {
            _update.Exit();
        }
    }

    /// <summary>Stores the date that the user selects.</summary>
    /// <param name="sender">The calendar.</param>
    /// <param name="args">The selection data.</param>
    private void OnCalendarSelectionChanged(CalendarView sender, CalendarViewSelectedDatesChangedEventArgs args)
    {
        if (sender.SelectedDates.Count == 0 || !_update.TryEnter())
        {
            return;
        }

        try
        {
            var day = Calendar.ToDay(sender.SelectedDates[0]);
            if (Date is { } date && Calendar.ToDay(date) == day)
            {
                return;
            }

            Date = day;
        }
        finally
        {
            _update.Exit();
        }

        OnSelectedDatesChanged(sender, args);
    }
}
