// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects a range of dates and times for reports, logs, and dashboard filters.</summary>
[TemplatePart(Name = RangeTextPart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = ValidationTextPart, Type = typeof(NativeTextBlock))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DateTimeRangePicker : Control
{
    /// <summary>Property for <see cref="Start"/>.</summary>
    public static readonly DependencyProperty StartProperty = DependencyProperty.Register(
        nameof(Start),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new(null, OnRangeInputChanged));

    /// <summary>Property for <see cref="End"/>.</summary>
    public static readonly DependencyProperty EndProperty = DependencyProperty.Register(
        nameof(End),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new(null, OnRangeInputChanged));

    /// <summary>Property for <see cref="CurrentRange"/>.</summary>
    public static readonly DependencyProperty CurrentRangeProperty = DependencyProperty.Register(
        nameof(CurrentRange),
        typeof(DateTimeRange),
        typeof(DateTimeRangePicker),
        new(null, static (d, _) => ((DateTimeRangePicker)d).ShowRange()));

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

    /// <summary>The name of the range text in the template.</summary>
    private const string RangeTextPart = "PART_RangeText";

    /// <summary>The name of the validation text in the template.</summary>
    private const string ValidationTextPart = "PART_ValidationText";

    /// <summary>The range text in the current template.</summary>
    private NativeTextBlock? _rangeText;

    /// <summary>The validation text in the current template.</summary>
    private NativeTextBlock? _validationText;

    /// <summary>Initializes a new instance of the <see cref="DateTimeRangePicker"/> class.</summary>
    public DateTimeRangePicker()
    {
        DefaultStyleKey = typeof(DateTimeRangePicker);
        ApplyRangeCommand = new RangePickerCommand(_ => ApplyRange());
        ApplyPresetCommand = new RangePickerCommand(ApplyPreset);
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

        SelectedPreset = presetValue;
        RangeLabel = definition.DisplayName;
        Start = range.Start;
        End = range.End;
        EmitRange(range);
    }

    /// <summary>Reads a preset from an enum value or text.</summary>
    /// <param name="value">The command argument to read.</param>
    /// <returns>The input enum or the parsed value. A missing or unrecognized name returns the custom preset.</returns>
    internal static DateTimeRangePreset ParsePreset(object? value)
    {
        if (value is DateTimeRangePreset preset)
        {
            return preset;
        }

        return Enum.TryParse(
            Convert.ToString(value, CultureInfo.InvariantCulture),
            ignoreCase: true,
            out DateTimeRangePreset parsed) && Enum.IsDefined(parsed)
            ? parsed
            : DateTimeRangePreset.Custom;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _rangeText = GetTemplateChild(RangeTextPart) as NativeTextBlock;
        _validationText = GetTemplateChild(ValidationTextPart) as NativeTextBlock;
        ShowRange();
    }

    /// <summary>Refreshes the range snapshot without running the change command.</summary>
    /// <param name="dependencyObject">The picker whose range input changed.</param>
    /// <param name="args">The property change data.</param>
    private static void OnRangeInputChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var picker = (DateTimeRangePicker)dependencyObject;
        picker.CurrentRange = picker.CreateRange();
    }

    /// <summary>Shows the range and what is wrong with it.</summary>
    private void ShowRange()
    {
        _rangeText?.Text = CurrentRange?.DisplayText ?? string.Empty;
        _validationText?.Text = CurrentRange?.ValidationMessage ?? string.Empty;
    }

    /// <summary>Runs an action of the picker as a command that is always available.</summary>
    /// <param name="execute">Receives the command argument.</param>
    private sealed partial class RangePickerCommand(Action<object?> execute) : ICommand
    {
        /// <summary>Occurs after the picker action runs.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports that the action can run for any argument.</summary>
        /// <param name="parameter">The command argument. The check ignores it.</param>
        /// <returns>Always <c>true</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Runs the picker action and raises the command availability event.</summary>
        /// <param name="parameter">The command argument, passed through unchanged.</param>
        public void Execute(object? parameter)
        {
            execute(parameter);
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
