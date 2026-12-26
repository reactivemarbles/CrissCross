// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a date/time range picker surface for reports, logs, and dashboard filters.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DateTimeRangePicker : Control
{
    /// <summary>Property for <see cref="Start"/>.</summary>
    public static readonly DependencyProperty StartProperty = DependencyProperty.Register(
        nameof(Start),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnRangeInputChanged));

    /// <summary>Property for <see cref="End"/>.</summary>
    public static readonly DependencyProperty EndProperty = DependencyProperty.Register(
        nameof(End),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnRangeInputChanged));

    /// <summary>Property for <see cref="CurrentRange"/>.</summary>
    public static readonly DependencyProperty CurrentRangeProperty = DependencyProperty.Register(
        nameof(CurrentRange),
        typeof(DateTimeRange),
        typeof(DateTimeRangePicker),
        new(null));

    /// <summary>Property for <see cref="SelectedPreset"/>.</summary>
    public static readonly DependencyProperty SelectedPresetProperty = DependencyProperty.Register(
        nameof(SelectedPreset),
        typeof(DateTimeRangePreset),
        typeof(DateTimeRangePicker),
        new(DateTimeRangePreset.Custom, OnRangeInputChanged));

    /// <summary>Property for <see cref="RangeLabel"/>.</summary>
    public static readonly DependencyProperty RangeLabelProperty = DependencyProperty.Register(
        nameof(RangeLabel),
        typeof(string),
        typeof(DateTimeRangePicker),
        new(null, OnRangeInputChanged));

    /// <summary>Property for <see cref="ReferenceTime"/>.</summary>
    public static readonly DependencyProperty ReferenceTimeProperty = DependencyProperty.Register(
        nameof(ReferenceTime),
        typeof(DateTimeOffset),
        typeof(DateTimeRangePicker),
        new(default(DateTimeOffset)));

    /// <summary>Property for <see cref="RangeChangedCommand"/>.</summary>
    public static readonly DependencyProperty RangeChangedCommandProperty = DependencyProperty.Register(
        nameof(RangeChangedCommand),
        typeof(ICommand),
        typeof(DateTimeRangePicker),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="DateTimeRangePicker"/> class.</summary>
    public DateTimeRangePicker()
    {
        ApplyRangeCommand = new RangePickerCommand(ApplyRange);
        ApplyPresetCommand = new RangePickerParameterCommand(ApplyPreset);
        CurrentRange = CreateRange();
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Fills the inputs from a preset, publishes the range and runs the change command if enabled.</summary>
    /// <param name="preset">A preset enum value or name. Names ignore case. Unrecognized input uses the custom definition.</param>
    public void ApplyPreset(object? preset)
    {
        var presetValue = ParsePreset(preset);
        var definition = ResolvePresetDefinition(presetValue);
        var range = definition.CreateRange(ResolveReferenceTime());

        SetCurrentValue(SelectedPresetProperty, presetValue);
        SetCurrentValue(RangeLabelProperty, definition.DisplayName);
        SetCurrentValue(StartProperty, range.Start);
        SetCurrentValue(EndProperty, range.End);
        EmitRange(range);
    }

    /// <summary>Refreshes the range snapshot without running the change command.</summary>
    /// <param name="dependencyObject">The picker whose range input changed.</param>
    /// <param name="args">The property change data.</param>
    private static void OnRangeInputChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        _ = args;
        if (dependencyObject is not DateTimeRangePicker picker)
        {
            return;
        }

        picker.SetCurrentValue(CurrentRangeProperty, picker.CreateRange());
    }

    /// <summary>Reads a preset from an enum value or text.</summary>
    /// <param name="value">The command argument to read.</param>
    /// <returns>The input enum or the parsed value. A missing or unrecognized name returns the custom preset.</returns>
    private static DateTimeRangePreset ParsePreset(object? value)
    {
        if (value is DateTimeRangePreset preset)
        {
            return preset;
        }

        return Enum.TryParse(
            Convert.ToString(value, CultureInfo.InvariantCulture),
            ignoreCase: true,
            out DateTimeRangePreset parsed)
            ? parsed
            : DateTimeRangePreset.Custom;
    }

    /// <summary>Wraps an action that does not use a command argument.</summary>
    private sealed class RangePickerCommand : ICommand
    {
        /// <summary>The picker action to run.</summary>
        private readonly Action _execute;

        /// <summary>Initializes a new instance of the <see cref="RangePickerCommand"/> class.</summary>
        /// <param name="execute">The action to call when the command runs.</param>
        public RangePickerCommand(Action execute) => _execute = execute;

        /// <summary>Occurs after the picker action runs.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports that the action can run without a parameter.</summary>
        /// <param name="parameter">The command argument. The check ignores it.</param>
        /// <returns>Always <c>true</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Runs the picker action and raises the command availability event.</summary>
        /// <param name="parameter">The command argument. The action ignores it.</param>
        public void Execute(object? parameter)
        {
            _execute();
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Wraps an action that receives the preset argument.</summary>
    private sealed class RangePickerParameterCommand : ICommand
    {
        /// <summary>The picker action that accepts the supplied argument.</summary>
        private readonly Action<object?> _execute;

        /// <summary>Initializes a new instance of the <see cref="RangePickerParameterCommand"/> class.</summary>
        /// <param name="execute">The action that receives the command argument.</param>
        public RangePickerParameterCommand(Action<object?> execute) => _execute = execute;

        /// <summary>Occurs after the preset action runs.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports that the preset action can run for any argument.</summary>
        /// <param name="parameter">The proposed preset argument.</param>
        /// <returns>Always <c>true</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Passes the preset to the action and raises the command availability event.</summary>
        /// <param name="parameter">The preset argument, passed through unchanged.</param>
        public void Execute(object? parameter)
        {
            _execute(parameter);
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
