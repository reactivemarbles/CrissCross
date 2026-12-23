// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using ReactiveUI;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the segmented control keeps its key, its selected item and its command in step.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class SegmentedControlTests
{
    /// <summary>The first key.</summary>
    private const string Day = "day";

    /// <summary>The second key.</summary>
    private const string Week = "week";

    /// <summary>The key of the item that cannot be chosen.</summary>
    private const string Year = "year";

    /// <summary>Checks a key set from code selects its item without running the command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeyFromCode_SelectsWithoutRunningTheCommand()
    {
        List<string> reported = [];
        var control = new SegmentedControl { SelectionChangedCommand = ReactiveCommand.Create<string>(reported.Add), SelectedKey = Week };
        await Assert.That(control.SelectedItem).IsNull();

        control.SelectionState = CreateState(Day);
        await Assert.That(control.SelectedKey).IsEqualTo(Day);

        control.SelectedKey = Week;
        await Assert.That(((SegmentItem)control.SelectedItem!).Key).IsEqualTo(Week);

        control.SelectedKey = "missing";
        await Assert.That(control.SelectedItem).IsNull();
        await Assert.That(control.SelectedKey).IsNull();
        await Assert.That(reported).IsEmpty();

        control.SelectionState = null;
        await Assert.That(control.SelectedItem).IsNull();
    }

    /// <summary>Checks picking an item reports its key once, and an item that is turned off reports nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickedItem_ReportsItsKeyOnce()
    {
        List<string> reported = [];
        var state = CreateState(Day);
        var control = new SegmentedControl { SelectionState = state };
        control.SelectedItem = state.GetItem(Week);
        control.SelectionChangedCommand = ReactiveCommand.Create<string>(reported.Add);

        control.SelectedItem = state.GetItem(Day);
        control.SelectedItem = state.GetItem(Year);

        await Assert.That(reported.SequenceEqual([Day])).IsTrue();
        await Assert.That(control.SelectedKey).IsEqualTo(Day);
    }

    /// <summary>Creates three items, the last of which is turned off.</summary>
    /// <param name="selectedKey">The key of the selected item.</param>
    /// <returns>The items and the selection.</returns>
    private static SegmentedSelectionState CreateState(string selectedKey) =>
        new([new(Day, "Day"), new(Week, "Week"), new(Year, "Year", isEnabled: false)], selectedKey);
}
