// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the presets of <see cref="DateTimeRangePicker"/>.</summary>
public sealed class DateTimeRangePickerTests
{
    /// <summary>A preset comes from an enum value, its name or its number. Other input is a custom range.</summary>
    /// <param name="value">The command argument.</param>
    /// <param name="expected">The expected preset.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(DateTimeRangePreset.Yesterday, DateTimeRangePreset.Yesterday)]
    [Arguments("Today", DateTimeRangePreset.Today)]
    [Arguments("lastSEVENdays", DateTimeRangePreset.LastSevenDays)]
    [Arguments("2", DateTimeRangePreset.Yesterday)]
    [Arguments(1, DateTimeRangePreset.Today)]
    [Arguments("99", DateTimeRangePreset.Custom)]
    [Arguments("Tomorrow", DateTimeRangePreset.Custom)]
    [Arguments("", DateTimeRangePreset.Custom)]
    [Arguments(null, DateTimeRangePreset.Custom)]
    public async Task ParsePreset_ReadsTheArgument(object? value, DateTimeRangePreset expected) =>
        await Assert.That(DateTimeRangePicker.ParsePreset(value)).IsEqualTo(expected);

    /// <summary>Every preset has the definition with the same name, and an unknown one is custom.</summary>
    /// <param name="preset">The preset.</param>
    /// <param name="expected">The preset of the expected definition.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(DateTimeRangePreset.Custom, DateTimeRangePreset.Custom)]
    [Arguments(DateTimeRangePreset.Today, DateTimeRangePreset.Today)]
    [Arguments(DateTimeRangePreset.Yesterday, DateTimeRangePreset.Yesterday)]
    [Arguments(DateTimeRangePreset.LastSevenDays, DateTimeRangePreset.LastSevenDays)]
    [Arguments(DateTimeRangePreset.ThisMonth, DateTimeRangePreset.ThisMonth)]
    [Arguments((DateTimeRangePreset)99, DateTimeRangePreset.Custom)]
    public async Task ResolvePresetDefinition_FindsTheDefinition(DateTimeRangePreset preset, DateTimeRangePreset expected) =>
        await Assert.That(DateTimeRangePicker.ResolvePresetDefinition(preset).Preset).IsEqualTo(expected);

    /// <summary>A preset fills the inputs from the reference time and publishes the same range.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ApplyPreset_FillsTheInputs()
    {
        var midnight = new DateTimeOffset(DateTime.SpecifyKind(DateTime.UnixEpoch.AddDays(1), DateTimeKind.Unspecified));
        var reference = midnight.AddHours(1);
        var (start, end, preset, current) = await WinUiThread.Run(() =>
        {
            var picker = new DateTimeRangePicker { ReferenceTime = reference };
            picker.ApplyPreset(nameof(DateTimeRangePreset.Today));
            return (picker.Start, picker.End, picker.SelectedPreset, picker.CurrentRange);
        });

        await Assert.That(start).IsEqualTo(midnight);
        await Assert.That(end).IsEqualTo(reference);
        await Assert.That(preset).IsEqualTo(DateTimeRangePreset.Today);
        await Assert.That(current!.Start).IsEqualTo(start);
        await Assert.That(current.End).IsEqualTo(end);
    }

    /// <summary>Applying a range notifies only an enabled command and raises the action availability event.</summary>
    /// <param name="enabled">Whether the receiving command accepts the range.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ApplyRangeCommand_PublishesRangeAndHonorsCommandAvailability(bool enabled)
    {
        const int rangeHours = 2;
        var start = DateTimeOffset.UnixEpoch;
        var end = start.AddHours(rangeHours);
        var (range, received, notifications, available) = await WinUiThread.Run(() =>
        {
            var command = new RecordingCommand(enabled);
            var picker = new DateTimeRangePicker { Start = start, End = end, RangeLabel = "Custom period", RangeChangedCommand = command };
            var notifications = 0;
            picker.ApplyRangeCommand.CanExecuteChanged += (_, _) => notifications++;
            var available = picker.ApplyRangeCommand.CanExecute(null);
            picker.ApplyRangeCommand.Execute(null);
            return (picker.CurrentRange, command.Received, notifications, available);
        });

        await Assert.That(range!.Start).IsEqualTo(start);
        await Assert.That(range.End).IsEqualTo(end);
        await Assert.That(range.Label).IsEqualTo("Custom period");
        await Assert.That(received).IsEqualTo(enabled ? range : null);
        await Assert.That(notifications).IsEqualTo(1);
        await Assert.That(available).IsTrue();
    }

    /// <summary>Records the range supplied by the picker.</summary>
    /// <param name="enabled">Whether the command accepts a range.</param>
    private sealed class RecordingCommand(bool enabled) : System.Windows.Input.ICommand
    {
        /// <summary>Occurs when command availability changes.</summary>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <summary>Gets the received range.</summary>
        public DateTimeRange? Received { get; private set; }

        /// <summary>Checks the configured command availability.</summary>
        /// <param name="parameter">The candidate range.</param>
        /// <returns>Whether the command accepts the range.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => enabled;

        /// <summary>Records the supplied range.</summary>
        /// <param name="parameter">The range emitted by the picker.</param>
        public void Execute(object? parameter) => Received = (DateTimeRange?)parameter;
    }
}
