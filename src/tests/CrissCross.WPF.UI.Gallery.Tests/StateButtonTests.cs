// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Checks the commands of controls that show a state object follow each new state.</summary>
public sealed class StateButtonTests
{
    /// <summary>The number of items on a page.</summary>
    private const int PageSize = 10;

    /// <summary>The number of items that fill two pages.</summary>
    private const int TwoPages = 20;

    /// <summary>Checks every pager command reports a new state and asks for the right page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pager_FollowsTheState()
    {
        var steps = await WpfTestDispatcher.RunAsync(static () =>
        {
            var pager = new DataPager();
            List<string> seen = [];
            Record(seen, "first", pager.FirstPageCommand);
            Record(seen, "previous", pager.PreviousPageCommand);
            Record(seen, "next", pager.NextPageCommand);
            Record(seen, "last", pager.LastPageCommand);
            pager.PaginationState = new(0, PageSize, TwoPages);
            pager.NextPageCommand.Execute(null);
            seen.Add($"page {pager.CurrentRequest?.PageIndex}");
            pager.PaginationState = new(1, PageSize, TwoPages);
            pager.LastPageCommand.Execute(null);
            pager.PreviousPageCommand.Execute(null);
            seen.Add($"page {pager.CurrentRequest?.PageIndex}");
            return string.Join(", ", seen);
        });

        await Assert.That(steps).IsEqualTo(
            "first False, previous False, next True, last True, page 1, first True, previous True, next False, last False, page 0");
    }

    /// <summary>Checks the stepper commands report a new state, and clearing the state clears the steps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stepper_FollowsTheState()
    {
        var steps = await WpfTestDispatcher.RunAsync(static () =>
        {
            var stepper = new Stepper();
            List<string> seen = [];
            Record(seen, "previous", stepper.PreviousStepCommand);
            Record(seen, "next", stepper.NextStepCommand);
            StepDescriptor[] descriptors = [new("one", "One"), new("two", "Two")];
            stepper.State = new(descriptors, "one");
            stepper.NextStepCommand.Execute(null);
            seen.Add(stepper.CurrentKey ?? "none");
            stepper.State = new(descriptors, "two");
            stepper.PreviousStepCommand.Execute(null);
            seen.Add(stepper.CurrentKey ?? "none");
            stepper.State = null;
            seen.Add($"{stepper.CurrentKey ?? "none"} of {stepper.Items.Count}");
            return string.Join(", ", seen);
        });

        await Assert.That(steps).IsEqualTo(
            "previous False, next True, two, previous True, next False, one, previous False, next False, none of 0");
    }

    /// <summary>Checks the filter panel and property grid commands report a new state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterPanelAndPropertyGrid_FollowTheState()
    {
        var steps = await WpfTestDispatcher.RunAsync(static () =>
        {
            List<string> seen = [];
            var panel = new DataFilterPanel { SearchText = "pump" };
            Record(seen, "apply", panel.ApplyCommand);
            Record(seen, "clear", panel.ClearCommand);
            panel.FilterState = new(null, null, isDirty: true);
            panel.ApplyCommand.Execute(null);
            seen.Add(panel.SubmittedQueryState?.Text ?? "none");

            var grid = new PropertyGridLite();
            Record(seen, "commit", grid.CommitCommand);
            Record(seen, "reset", grid.ResetCommand);
            grid.InspectorState = new([new("speed", "Speed", new() { Value = 1, OriginalValue = 0 })]);
            return string.Join(", ", seen);
        });

        await Assert.That(steps).IsEqualTo("apply True, clear False, pump, commit True, reset False");
    }

    /// <summary>Notes whether a command can run each time it reports a change.</summary>
    /// <param name="seen">The notes.</param>
    /// <param name="name">The name to note.</param>
    /// <param name="command">The command.</param>
    private static void Record(List<string> seen, string name, ICommand command) =>
        command.CanExecuteChanged += (_, _) => seen.Add($"{name} {command.CanExecute(null)}");
}
