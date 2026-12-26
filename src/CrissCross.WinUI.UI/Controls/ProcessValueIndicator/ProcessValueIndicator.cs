// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using ProcessValueState = CrissCross.Reactive.ProcessValueState;
using ProcessValueStatus = CrissCross.Reactive.ProcessValueStatus;
#else
using ProcessValueState = CrissCross.ProcessValueState;
using ProcessValueStatus = CrissCross.ProcessValueStatus;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a compact industrial process value with range progress and textual condition.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "StatusStates", Name = "Normal")]
[TemplateVisualState(GroupName = "StatusStates", Name = "Alarm")]
[TemplateVisualState(GroupName = "StatusStates", Name = "BadQuality")]
[TemplateVisualState(GroupName = "StatusStates", Name = "InvalidConfiguration")]
public partial class ProcessValueIndicator : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Identifies the <see cref="State"/> dependency property.</summary>
    public static readonly DependencyProperty StateProperty;

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty;

    /// <summary>Identifies the <see cref="DisplayText"/> dependency property.</summary>
    public static readonly DependencyProperty DisplayTextProperty;

    /// <summary>Identifies the <see cref="StatusText"/> dependency property.</summary>
    public static readonly DependencyProperty StatusTextProperty;

    /// <summary>Identifies the <see cref="Percentage"/> dependency property.</summary>
    public static readonly DependencyProperty PercentageProperty;

    /// <summary>Identifies the <see cref="NormalizedValue"/> dependency property.</summary>
    public static readonly DependencyProperty NormalizedValueProperty;

    /// <summary>Identifies the <see cref="HasValidValue"/> dependency property.</summary>
    public static readonly DependencyProperty HasValidValueProperty;

    /// <summary>Identifies the <see cref="IsAlarm"/> dependency property.</summary>
    public static readonly DependencyProperty IsAlarmProperty;

    /// <summary>Identifies the <see cref="Status"/> dependency property.</summary>
    public static readonly DependencyProperty StatusProperty;

    /// <summary>Fallback state used when no process-value snapshot has been supplied.</summary>
    private static readonly ProcessValueState EmptyState = new(
        "Process value",
        null,
        string.Empty,
        0D,
        100D,
        new() { IsGoodQuality = false });

    /// <summary>Initializes static members of the <see cref="ProcessValueIndicator"/> class.</summary>
    static ProcessValueIndicator()
    {
        StateProperty = DependencyProperty.Register(
            nameof(State),
            typeof(ProcessValueState),
            typeof(ProcessValueIndicator),
            new(null, OnStateChanged));

        LabelProperty = CreateReadOnlyProperty(nameof(Label), typeof(string), EmptyState.Label);
        DisplayTextProperty = CreateReadOnlyProperty(nameof(DisplayText), typeof(string), EmptyState.DisplayText);
        StatusTextProperty = CreateReadOnlyProperty(nameof(StatusText), typeof(string), EmptyState.StatusText);
        PercentageProperty = CreateReadOnlyProperty(nameof(Percentage), typeof(double), EmptyState.Percentage);
        NormalizedValueProperty = CreateReadOnlyProperty(nameof(NormalizedValue), typeof(double), EmptyState.NormalizedValue);
        HasValidValueProperty = CreateReadOnlyProperty(nameof(HasValidValue), typeof(bool), EmptyState.HasValidValue);
        IsAlarmProperty = CreateReadOnlyProperty(nameof(IsAlarm), typeof(bool), EmptyState.IsAlarm);
        StatusProperty = CreateReadOnlyProperty(nameof(Status), typeof(ProcessValueStatus), EmptyState.Status);
    }

    /// <summary>Initializes a new instance of the <see cref="ProcessValueIndicator"/> class.</summary>
    public ProcessValueIndicator() => DefaultStyleKey = typeof(ProcessValueIndicator);

    /// <summary>Gets or sets the immutable process value snapshot displayed by the indicator.</summary>
    public ProcessValueState? State
    {
        get => (ProcessValueState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets the measurement label projected from <see cref="State"/>.</summary>
    public string Label => (string)GetValue(LabelProperty);

    /// <summary>Gets the formatted value and unit projected from <see cref="State"/>.</summary>
    public string DisplayText => (string)GetValue(DisplayTextProperty);

    /// <summary>Gets the textual status projected from <see cref="State"/>.</summary>
    public string StatusText => (string)GetValue(StatusTextProperty);

    /// <summary>Gets the clamped range percentage projected from <see cref="State"/>.</summary>
    public double Percentage => (double)GetValue(PercentageProperty);

    /// <summary>Gets the clamped normalized range position projected from <see cref="State"/>.</summary>
    public double NormalizedValue => (double)GetValue(NormalizedValueProperty);

    /// <summary>Gets a value indicating whether <see cref="State"/> contains a displayable value.</summary>
    public bool HasValidValue => (bool)GetValue(HasValidValueProperty);

    /// <summary>Gets a value indicating whether <see cref="State"/> resolves to an alarm status.</summary>
    public bool IsAlarm => (bool)GetValue(IsAlarmProperty);

    /// <summary>Gets the semantic status projected from <see cref="State"/>.</summary>
    public ProcessValueStatus Status => (ProcessValueStatus)GetValue(StatusProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => string.IsNullOrEmpty(Label) ? GetType().Name : $"{Label}: {DisplayText}";

    /// <summary>Gets the visual state of a process value.</summary>
    /// <param name="status">The status of the value.</param>
    /// <param name="isAlarm">Whether the value is in alarm.</param>
    /// <returns>The state name. Bad quality and an invalid range go before an alarm.</returns>
    internal static string GetStatusState(ProcessValueStatus status, bool isAlarm) => status switch
    {
        ProcessValueStatus.BadQuality => nameof(ProcessValueStatus.BadQuality),
        ProcessValueStatus.InvalidConfiguration => nameof(ProcessValueStatus.InvalidConfiguration),
        _ => isAlarm ? "Alarm" : "Normal",
    };

    /// <summary>Copies the immutable state snapshot into template-bindable dependency properties.</summary>
    /// <param name="state">The process value state, or <see langword="null"/> for the empty fallback.</param>
    protected virtual void OnStateChanged(ProcessValueState? state) => ApplyState(state ?? EmptyState);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Registers a property that only the indicator sets.</summary>
    /// <param name="propertyName">The dependency property name.</param>
    /// <param name="propertyType">The dependency property value type.</param>
    /// <param name="defaultValue">The dependency property default value.</param>
    /// <returns>The registered property.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DependencyProperty CreateReadOnlyProperty(
        string propertyName,
        Type propertyType,
        object defaultValue) =>
        DependencyProperty.Register(
            propertyName,
            propertyType,
            typeof(ProcessValueIndicator),
            new(defaultValue));

    /// <summary>Handles changes to the <see cref="State"/> dependency property.</summary>
    /// <param name="dependencyObject">The dependency object that received the state.</param>
    /// <param name="args">The dependency property change data.</param>
    private static void OnStateChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not ProcessValueIndicator indicator)
        {
            return;
        }

        indicator.OnStateChanged((ProcessValueState?)args.NewValue);
    }

    /// <summary>Applies the projected values from a process value state.</summary>
    /// <param name="state">The process value state snapshot.</param>
    private void ApplyState(ProcessValueState state)
    {
        SetValue(LabelProperty, state.Label);
        SetValue(DisplayTextProperty, state.DisplayText);
        SetValue(StatusTextProperty, state.StatusText);
        SetValue(PercentageProperty, state.Percentage);
        SetValue(NormalizedValueProperty, state.NormalizedValue);
        SetValue(HasValidValueProperty, state.HasValidValue);
        SetValue(IsAlarmProperty, state.IsAlarm);
        SetValue(StatusProperty, state.Status);
        UpdateStates();
    }

    /// <summary>Colors the bar and the status text.</summary>
    private void UpdateStates() => _ = VisualStateManager.GoToState(this, GetStatusState(Status, IsAlarm), false);
}
