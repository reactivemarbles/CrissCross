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
}
