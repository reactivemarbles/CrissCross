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

/// <summary>Checks query submission and filter command availability.</summary>
public sealed class DataFilterPanelTests
{
    /// <summary>The expected test value.</summary>
    private const int ResultCount = 12;

    /// <summary>The expected test value.</summary>
    private const int ExpectedChanges = 2;

    /// <summary>The submitted search text.</summary>
    private const string SearchText = "needle";

    /// <summary>Submitting without shared state still publishes the text and count.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ApplyFilters_PublishesTextWithoutFilterState()
    {
        var observed = false;
        await WinUiThread.Run(async () =>
        {
            var panel = new DataFilterPanel { SearchText = SearchText, ResultCount = ResultCount };
            panel.ApplyFilters();
            var query = await Assert.That(panel.SubmittedQueryState).IsNotNull();
            await Assert.That(query.Text).IsEqualTo(SearchText);
            await Assert.That(query.SubmittedText).IsEqualTo(SearchText);
            await Assert.That(query.ResultCount).IsEqualTo(ResultCount);
            await Assert.That(query.ActiveFilterCount).IsEqualTo(0);
            await Assert.That(panel.ApplyCommand.CanExecute(null)).IsFalse();
            observed = panel.ClearCommand.CanExecute(null);
            panel.ClearFilters();
        });
        await Assert.That(observed).IsFalse();
    }

    /// <summary>Apply and clear pass their snapshots only to consumers that accept them.</summary>
    /// <param name="accepts">Whether consumers accept the request.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task FilterCommands_PassAcceptedSnapshots(bool accepts)
    {
        var observed = 0;
        await WinUiThread.Run(async () =>
        {
            var apply = new TestDataCommand { Accepts = accepts };
            var clear = new TestDataCommand { Accepts = accepts };
            var state = new DataFilterPanelState(null, (FilterExpression[])[new("name", FilterOperator.Equals, "Ada")], true);
            var panel = new DataFilterPanel
            {
                FilterState = state,
                SearchText = "engineer",
                ResultCount = 1,
                ApplyFiltersCommand = apply,
                ClearFiltersCommand = clear,
                AddFilterCommand = apply,
                RemoveFilterCommand = clear,
            };
            await Assert.That(panel.ApplyCommand.CanExecute(null)).IsTrue();
            await Assert.That(panel.ClearCommand.CanExecute(null)).IsTrue();
            panel.ApplyCommand.Execute(null);
            panel.ClearCommand.Execute(null);
            await Assert.That(panel.SubmittedQueryState!.ActiveFilterCount).IsEqualTo(1);
            await Assert.That(apply.Executions).IsEqualTo(accepts ? 1 : 0);
            await Assert.That(apply.Parameter).IsSameReferenceAs(accepts ? panel.SubmittedQueryState : null);
            await Assert.That(clear.Parameter).IsSameReferenceAs(accepts ? state : null);
            await Assert.That(panel.AddFilterCommand).IsSameReferenceAs(apply);
            await Assert.That(panel.RemoveFilterCommand).IsSameReferenceAs(clear);
            observed = clear.Executions;
        });
        await Assert.That(observed).IsEqualTo(accepts ? 1 : 0);
    }

    /// <summary>Replacing shared state notifies both commands and observes busy state.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FilterState_NotifiesCommandAvailability()
    {
        var observed = 0;
        await WinUiThread.Run(async () =>
        {
            var panel = new DataFilterPanel();
            var applyChanges = 0;
            var clearChanges = 0;
            panel.ApplyCommand.CanExecuteChanged += (_, _) => applyChanges++;
            panel.ClearCommand.CanExecuteChanged += (_, _) => clearChanges++;
            panel.FilterState = new(null, (FilterExpression[])[new("name", FilterOperator.Equals, "Ada")], true, true);
            await Assert.That(panel.ApplyCommand.CanExecute(null)).IsFalse();
            await Assert.That(panel.ClearCommand.CanExecute(null)).IsFalse();
            panel.FilterState = null;
            await Assert.That(applyChanges).IsEqualTo(ExpectedChanges);
            observed = clearChanges;
        });
        await Assert.That(observed).IsEqualTo(ExpectedChanges);
    }
}
