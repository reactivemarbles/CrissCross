// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeRadioButton = Microsoft.UI.Xaml.Controls.RadioButton;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="SegmentedControl"/>.</summary>
public sealed class SegmentedControlTests
{
    /// <summary>A segment is selected when its key is the selected key, with the same case.</summary>
    /// <param name="selectedKey">The selected key.</param>
    /// <param name="expected">Whether the segment is selected.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("day", true)]
    [Arguments("Day", false)]
    [Arguments("week", false)]
    [Arguments(null, false)]
    public async Task IsSelected_ComparesTheKey(string? selectedKey, bool expected) =>
        await Assert.That(SegmentedControl.IsSelected(new SegmentItem("day", "Day"), selectedKey)).IsEqualTo(expected);

    /// <summary>An item that is not a segment is never selected.</summary>
    /// <param name="item">The item.</param>
    /// <param name="selectedKey">The selected key.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("day", "day")]
    [Arguments(null, "day")]
    [Arguments(null, null)]
    public async Task IsSelected_IgnoresOtherItems(object? item, string? selectedKey) =>
        await Assert.That(SegmentedControl.IsSelected(item, selectedKey)).IsFalse();

    /// <summary>Replacing shared state projects its items and key; clearing state retains the projection.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SelectionState_ProjectsItemsAndRetainsThemWhenCleared()
    {
        string? result = null;
        await WinUiThread.Run(async () =>
        {
            var control = new SegmentedControl();
            var state = new SegmentedSelectionState((SegmentItem[])[new("day", "Day"), new("week", "Week")], "week");
            control.SelectionState = state;
            await Assert.That(control.ItemsSource).IsSameReferenceAs(state.Items);
            await Assert.That(control.SelectedKey).IsEqualTo("week");

            control.SelectionState = null;
            await Assert.That(control.ItemsSource).IsSameReferenceAs(state.Items);
            await Assert.That(control.SelectedKey).IsEqualTo("week");
            result = control.SelectedKey;
        });

        await Assert.That(result).IsEqualTo("week");
    }

    /// <summary>Realized segments reflect selection, enabled state, commands and checked changes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Segments_ProjectItemsAndUpdateSelection()
    {
        string? result = null;
        await WinUiThread.Run(async () =>
        {
            var first = new SegmentItem("day", "Day");
            var second = new SegmentItem("week", "Week");
            var disabled = new SegmentItem("month", "Month", false);
            var initialCommand = new TestDataCommand();
            var replacementCommand = new TestDataCommand();
            var control = new SegmentedControl { SelectedKey = "day", SelectionChangedCommand = initialCommand };
            control.Items.Add(first);
            control.Items.Add(second);
            control.Items.Add(disabled);

            await TestWindow.Show(control, async () =>
            {
                const int MonthIndex = 2;
                await Assert.That(await TestWindow.WaitUntil(() => control.ContainerFromIndex(MonthIndex) is NativeRadioButton)).IsTrue();
                var day = (NativeRadioButton)control.ContainerFromIndex(0);
                var week = (NativeRadioButton)control.ContainerFromIndex(1);
                var month = (NativeRadioButton)control.ContainerFromIndex(MonthIndex);
                await Assert.That(day.Tag).IsSameReferenceAs(first);
                await Assert.That(day.Content).IsEqualTo("Day");
                await Assert.That(day.CommandParameter).IsEqualTo("day");
                await Assert.That(day.Command).IsSameReferenceAs(initialCommand);
                await Assert.That(day.IsChecked == true).IsTrue();
                await Assert.That(week.IsChecked == false).IsTrue();
                await Assert.That(month.IsEnabled).IsFalse();

                control.SelectedKey = "week";
                await Assert.That(day.IsChecked == false).IsTrue();
                await Assert.That(week.IsChecked == true).IsTrue();
                control.SelectionChangedCommand = replacementCommand;
                await Assert.That(day.Command).IsSameReferenceAs(replacementCommand);
                await Assert.That(week.Command).IsSameReferenceAs(replacementCommand);
                day.IsChecked = true;
                await Assert.That(control.SelectedKey).IsEqualTo("day");
                await Assert.That(week.IsChecked == false).IsTrue();
            });
            result = control.SelectedKey;
        });

        await Assert.That(result).IsEqualTo("day");
    }
}
