// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control for picking a date and time range, for use in reports, logs and dashboard filters.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimeRangePicker: {Start}")]
public class DateTimeRangePicker : TemplatedControl
{
    /// <summary>Identifies the <see cref="Start"/> styled property, which binds two ways by default.</summary>
    public static readonly StyledProperty<DateTimeOffset?> StartProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeOffset?
    >(nameof(Start), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="End"/> styled property, which binds two ways by default.</summary>
    public static readonly StyledProperty<DateTimeOffset?> EndProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeOffset?
    >(nameof(End), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="CurrentRange"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeRange?> CurrentRangeProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeRange?
    >(nameof(CurrentRange));

    /// <summary>Identifies the <see cref="SelectedPreset"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeRangePreset> SelectedPresetProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeRangePreset
    >(nameof(SelectedPreset), DateTimeRangePreset.Custom);

    /// <summary>Identifies the <see cref="RangeLabel"/> styled property.</summary>
    public static readonly StyledProperty<string?> RangeLabelProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        string?
    >(nameof(RangeLabel));

    /// <summary>Identifies the <see cref="ReferenceTime"/> styled property.</summary>
    public static readonly StyledProperty<DateTimeOffset> ReferenceTimeProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        DateTimeOffset
    >(nameof(ReferenceTime));

    /// <summary>Identifies the <see cref="RangeChangedCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> RangeChangedCommandProperty = AvaloniaProperty.Register<
        DateTimeRangePicker,
        ICommand?
    >(nameof(RangeChangedCommand));

    /// <summary>Initializes a new instance of the <see cref="DateTimeRangePicker"/> class.</summary>
    public DateTimeRangePicker()
    {
        ApplyRangeCommand = new RangePickerCommand(ApplyRange);
        ApplyPresetCommand = new RangePickerParameterCommand(ApplyPreset);
        CurrentRange = CreateRange();
    }

    /// <summary>Gets or sets the start of the selected range. It may be null. Changing it rebuilds <see cref="CurrentRange"/>.</summary>
    public DateTimeOffset? Start
    {
        get => GetValue(StartProperty);
        set => SetValue(StartProperty, value);
    }

    /// <summary>Gets or sets the end of the selected range. It may be null. Changing it rebuilds <see cref="CurrentRange"/>.</summary>
    public DateTimeOffset? End
    {
        get => GetValue(EndProperty);
        set => SetValue(EndProperty, value);
    }

    /// <summary>
    /// Gets or sets the current range, built from <see cref="Start"/>, <see cref="End"/>, <see cref="SelectedPreset"/> and <see cref="RangeLabel"/>.
    /// </summary>
    public DateTimeRange? CurrentRange
    {
        get => GetValue(CurrentRangeProperty);
        set => SetValue(CurrentRangeProperty, value);
    }

    /// <summary>
    /// Gets or sets the selected preset. A preset is a named range, such as today or this month. The default is <see cref="DateTimeRangePreset.Custom"/>.
    /// Setting this property does not change <see cref="Start"/> or <see cref="End"/>; use <see cref="ApplyPreset"/> for that.
    /// </summary>
    public DateTimeRangePreset SelectedPreset
    {
        get => GetValue(SelectedPresetProperty);
        set => SetValue(SelectedPresetProperty, value);
    }

    /// <summary>Gets or sets an optional label used when formatting the range. <see cref="ApplyPreset"/> replaces it with the preset's display name.</summary>
    public string? RangeLabel
    {
        get => GetValue(RangeLabelProperty);
        set => SetValue(RangeLabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the point in time used to calculate relative presets.
    /// If you leave it at the default value, the control uses the local time from <see cref="TimeProvider"/>.
    /// </summary>
    public DateTimeOffset ReferenceTime
    {
        get => GetValue(ReferenceTimeProperty);
        set => SetValue(ReferenceTimeProperty, value);
    }

    /// <summary>Gets or sets the clock used when no <see cref="ReferenceTime"/> is supplied. The default is <see cref="System.TimeProvider.System"/>.</summary>
    /// <exception cref="ArgumentNullException">The value being set is null.</exception>
    public TimeProvider TimeProvider
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    } = TimeProvider.System;

    /// <summary>Gets or sets the command run when a range is applied. The command parameter is the <see cref="DateTimeRange"/>.</summary>
    public ICommand? RangeChangedCommand
    {
        get => GetValue(RangeChangedCommandProperty);
        set => SetValue(RangeChangedCommandProperty, value);
    }

    /// <summary>Gets the command that calls <see cref="ApplyRange"/>. It can always run and ignores its parameter.</summary>
    public ICommand ApplyRangeCommand { get; }

    /// <summary>Gets the command that passes its parameter to <see cref="ApplyPreset"/>. It can always run.</summary>
    public ICommand ApplyPresetCommand { get; }

    /// <summary>Creates a range from the current picker values. It does not run any command.</summary>
    /// <returns>A new range with the current start, end, preset and label.</returns>
    public DateTimeRange CreateRange() => new(Start, End, SelectedPreset, RangeLabel);

    /// <summary>Stores the current picker values in <see cref="CurrentRange"/> and passes the range to <see cref="RangeChangedCommand"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyRange() => EmitRange(CreateRange());

    /// <summary>
    /// Applies a preset. It updates <see cref="SelectedPreset"/>, <see cref="RangeLabel"/>, <see cref="Start"/> and <see cref="End"/>.
    /// It then passes the new range to <see cref="RangeChangedCommand"/>.
    /// </summary>
    /// <param name="preset">
    /// A <see cref="DateTimeRangePreset"/> value or its name, ignoring case. Null or an unknown name means <see cref="DateTimeRangePreset.Custom"/>.
    /// </param>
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

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentNullException.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (
            change.Property != StartProperty
            && change.Property != EndProperty
            && change.Property != SelectedPresetProperty
            && change.Property != RangeLabelProperty)
        {
            return;
        }

        CurrentRange = CreateRange();
    }

    /// <summary>Converts a command parameter into a preset.</summary>
    /// <param name="value">A preset value, a preset name or null.</param>
    /// <returns>The matching preset, or <see cref="DateTimeRangePreset.Custom"/> if the value cannot be parsed.</returns>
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

    /// <summary>Finds the definition that calculates the range for a preset.</summary>
    /// <param name="preset">The preset to look up.</param>
    /// <returns>The matching definition, or the custom definition for any other value.</returns>
    private static DateTimeRangePresetDefinition ResolvePresetDefinition(DateTimeRangePreset preset) =>
        preset switch
        {
            DateTimeRangePreset.Today => DateTimeRangePresetDefinition.Today,
            DateTimeRangePreset.Yesterday => DateTimeRangePresetDefinition.Yesterday,
            DateTimeRangePreset.LastSevenDays => DateTimeRangePresetDefinition.LastSevenDays,
            DateTimeRangePreset.ThisMonth => DateTimeRangePresetDefinition.ThisMonth,
            _ => DateTimeRangePresetDefinition.Custom,
        };

    /// <summary>Stores a range in <see cref="CurrentRange"/> and runs <see cref="RangeChangedCommand"/> if it can run.</summary>
    /// <param name="range">The range to store and send.</param>
    private void EmitRange(DateTimeRange range)
    {
        CurrentRange = range;
        if (RangeChangedCommand?.CanExecute(range) != true)
        {
            return;
        }

        RangeChangedCommand.Execute(range);
    }

    /// <summary>Chooses the time used to calculate presets.</summary>
    /// <returns><see cref="ReferenceTime"/> if it is set; otherwise, the local time from <see cref="TimeProvider"/>.</returns>
    private DateTimeOffset ResolveReferenceTime() => ReferenceTime == default ? TimeProvider.GetLocalNow() : ReferenceTime;

    /// <summary>A command that runs a range action and ignores the command parameter.</summary>
    private sealed class RangePickerCommand : ICommand
    {
        /// <summary>The action that the command runs.</summary>
        private readonly Action _execute;

        /// <summary>Initializes a new instance of the <see cref="RangePickerCommand"/> class.</summary>
        /// <param name="execute">The action to run.</param>
        public RangePickerCommand(Action execute) => _execute = execute;

        /// <summary>Occurs after the command has run its action.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Checks whether the command can run.</summary>
        /// <param name="parameter">Not used.</param>
        /// <returns>Always true.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Runs the action, then raises <see cref="CanExecuteChanged"/>.</summary>
        /// <param name="parameter">Not used.</param>
        public void Execute(object? parameter)
        {
            _execute();
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>A command that passes its parameter to a range action.</summary>
    private sealed class RangePickerParameterCommand : ICommand
    {
        /// <summary>The action that receives the command parameter.</summary>
        private readonly Action<object?> _execute;

        /// <summary>Initializes a new instance of the <see cref="RangePickerParameterCommand"/> class.</summary>
        /// <param name="execute">The action to run with the command parameter.</param>
        public RangePickerParameterCommand(Action<object?> execute) => _execute = execute;

        /// <summary>Occurs after the command has run its action.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Checks whether the command can run.</summary>
        /// <param name="parameter">Not used.</param>
        /// <returns>Always true.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Runs the action with the parameter, then raises <see cref="CanExecuteChanged"/>.</summary>
        /// <param name="parameter">The value passed to the action.</param>
        public void Execute(object? parameter)
        {
            _execute(parameter);
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
