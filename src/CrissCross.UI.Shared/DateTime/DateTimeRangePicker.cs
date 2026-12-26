// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using SystemTimeProvider = System.TimeProvider;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides the common range picker state and command behavior.</summary>
public partial class DateTimeRangePicker
{
    /// <summary>Gets or sets the clock used to resolve relative presets when no reference time is supplied.</summary>
    /// <value>The clock to use. The default is the system clock.</value>
    public SystemTimeProvider TimeProvider { get; set; } = SystemTimeProvider.System;

    /// <summary>Gets or sets the lower boundary of the selected range, if supplied.</summary>
    public DateTimeOffset? Start
    {
        get => (DateTimeOffset?)GetValue(StartProperty);
        set => SetValue(StartProperty, value);
    }

    /// <summary>Gets or sets the upper boundary of the selected range, if supplied.</summary>
    public DateTimeOffset? End
    {
        get => (DateTimeOffset?)GetValue(EndProperty);
        set => SetValue(EndProperty, value);
    }

    /// <summary>Gets or sets the range snapshot. The picker refreshes it when a range input changes.</summary>
    public DateTimeRange? CurrentRange
    {
        get => (DateTimeRange?)GetValue(CurrentRangeProperty);
        set => SetValue(CurrentRangeProperty, value);
    }

    /// <summary>Gets or sets the selected preset used to resolve the range.</summary>
    public DateTimeRangePreset SelectedPreset
    {
        get => (DateTimeRangePreset)GetValue(SelectedPresetProperty);
        set => SetValue(SelectedPresetProperty, value);
    }

    /// <summary>Gets or sets the optional custom label used when formatting the range.</summary>
    public string? RangeLabel
    {
        get => (string?)GetValue(RangeLabelProperty);
        set => SetValue(RangeLabelProperty, value);
    }

    /// <summary>Gets or sets the time used to resolve relative presets.</summary>
    /// <value>Use the default value to obtain the local time from the configured clock.</value>
    public DateTimeOffset ReferenceTime
    {
        get => (DateTimeOffset)GetValue(ReferenceTimeProperty);
        set => SetValue(ReferenceTimeProperty, value);
    }

    /// <summary>Gets or sets the command invoked after the control emits a range.</summary>
    public ICommand? RangeChangedCommand
    {
        get => (ICommand?)GetValue(RangeChangedCommandProperty);
        set => SetValue(RangeChangedCommandProperty, value);
    }

    /// <summary>Gets the command that applies the current custom range values.</summary>
    public ICommand ApplyRangeCommand { get; }

    /// <summary>Gets the command that applies a named range preset.</summary>
    public ICommand ApplyPresetCommand { get; }

    /// <summary>Creates a range from the input fields without running the change command.</summary>
    /// <returns>A snapshot of the start, end, selected preset and label.</returns>
    public DateTimeRange CreateRange() => new(Start, End, SelectedPreset, RangeLabel);

    /// <summary>Publishes the current range and runs the change command if it accepts the range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyRange() => EmitRange(CreateRange());

    /// <summary>Maps a supported preset to its range definition.</summary>
    /// <param name="preset">The enum that identifies the requested definition.</param>
    /// <returns>The matching definition, or the custom definition if no preset matches.</returns>
    internal static DateTimeRangePresetDefinition ResolvePresetDefinition(DateTimeRangePreset preset) =>
        preset switch
        {
            DateTimeRangePreset.Today => DateTimeRangePresetDefinition.Today,
            DateTimeRangePreset.Yesterday => DateTimeRangePresetDefinition.Yesterday,
            DateTimeRangePreset.LastSevenDays => DateTimeRangePresetDefinition.LastSevenDays,
            DateTimeRangePreset.ThisMonth => DateTimeRangePresetDefinition.ThisMonth,
            _ => DateTimeRangePresetDefinition.Custom,
        };

    /// <summary>Stores the submitted range and passes it to the change command when allowed.</summary>
    /// <param name="range">The range snapshot to publish.</param>
    private void EmitRange(DateTimeRange range)
    {
        CurrentRange = range;
        if (RangeChangedCommand?.CanExecute(range) != true)
        {
            return;
        }

        RangeChangedCommand.Execute(range);
    }

    /// <summary>Chooses the reference time for a preset.</summary>
    /// <returns>The supplied reference time or the clock's local time when none is supplied.</returns>
    private DateTimeOffset ResolveReferenceTime() => ReferenceTime == default ? TimeProvider.GetLocalNow() : ReferenceTime;
}
