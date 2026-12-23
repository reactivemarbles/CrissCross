// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.VisualTree;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the buttons of controls that show a state object follow each new state.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class StateButtonTests
{
    /// <summary>The number of items on a page.</summary>
    private const int PageSize = 10;

    /// <summary>The number of items that fill three pages.</summary>
    private const int ThreePages = 30;

    /// <summary>The index of the last of three pages.</summary>
    private const int LastPage = 2;

    /// <summary>The key of the first step.</summary>
    private const string FirstKey = "first";

    /// <summary>The key of the second step.</summary>
    private const string SecondKey = "second";

    /// <summary>The key of the step that cannot be entered.</summary>
    private const string ClosedKey = "closed";

    /// <summary>The title of the first step, and the caption of the button for the first page.</summary>
    private const string FirstCaption = "First";

    /// <summary>The caption of the button that applies filters.</summary>
    private const string ApplyCaption = "Apply";

    /// <summary>The caption of the button that saves changes.</summary>
    private const string CommitCaption = "Commit";

    /// <summary>The caption of the button that moves on.</summary>
    private const string NextCaption = "Next";

    /// <summary>Checks the pager's buttons ask for the right page, and follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pager_FollowsTheState()
    {
        var command = new RecordingCommand();
        var pager = new Controls.DataPager { PageRequestCommand = command };
        using var host = new ControlHost(pager);
        await Assert.That(FindButton(pager, NextCaption).IsEffectivelyEnabled).IsFalse();

        pager.PaginationState = new(1, PageSize, ThreePages);
        foreach (var caption in new[] { FirstCaption, "Prev", NextCaption, "Last" })
        {
            host.Click(FindButton(pager, caption));
        }

        int[] pages = [.. command.Parameters.ConvertAll(static request => ((PageRequest)request!).PageIndex)];
        await Assert.That(pages.AsSpan().SequenceEqual([0, 0, LastPage, LastPage])).IsTrue();
        await Assert.That(pager.CurrentRequest).IsSameReferenceAs(command.Parameters[^1]);

        pager.PaginationState = new(LastPage, PageSize, ThreePages);
        await Assert.That(FindButton(pager, NextCaption).IsEffectivelyEnabled).IsFalse();
        await Assert.That(FindButton(pager, "Prev").IsEffectivelyEnabled).IsTrue();
    }

    /// <summary>Checks a page request carries the sorting and search, and stays on a page that exists.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageRequest_CarriesTheSortingAndSearch()
    {
        var query = new SearchQueryState("pump");
        var pager = new Controls.DataPager { SortKey = "name", SortDescending = true, QueryState = query };
        await Assert.That(pager.CreateRequest(-1).PageIndex).IsEqualTo(0);
        pager.NextPageCommand.Execute(null);
        await Assert.That(pager.CurrentRequest).IsNull();
        pager.PaginationState = new(0, PageSize, ThreePages);
        pager.MoveToPage(int.MaxValue);
        var request = pager.CurrentRequest!;
        await Assert.That(request.PageIndex).IsEqualTo(LastPage);
        await Assert.That(request.PageSize).IsEqualTo(PageSize);
        await Assert.That(request.SortKey).IsEqualTo("name");
        await Assert.That(request.SortDescending).IsTrue();
        await Assert.That(request.QueryState).IsSameReferenceAs(query);
    }

    /// <summary>Checks the stepper's buttons move between steps, and follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stepper_FollowsTheState()
    {
        var enter = new RecordingCommand();
        var requested = new RecordingCommand();
        var first = new StepDescriptor(FirstKey, FirstCaption);
        var second = new StepDescriptor(SecondKey, "Second", new() { EnterCommand = enter });
        var closed = new StepDescriptor(ClosedKey, "Closed", new() { IsEnabled = false });
        var stepper = new Controls.Stepper { StepRequestedCommand = requested };
        using var host = new ControlHost(stepper);
        await Assert.That(FindButton(stepper, NextCaption).IsEffectivelyEnabled).IsFalse();

        stepper.State = new([first, second, closed], FirstKey);
        host.Click(FindButton(stepper, NextCaption));
        await Assert.That(stepper.CurrentKey).IsEqualTo(SecondKey);
        await Assert.That(enter.Parameters[0]).IsSameReferenceAs(second);

        stepper.State = new([first, second, closed], SecondKey);
        await Assert.That(FindButton(stepper, NextCaption).IsEffectivelyEnabled).IsFalse();
        host.Click(FindButton(stepper, "Previous"));
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
        await Assert.That(string.Join(' ', requested.Parameters)).IsEqualTo("second first");
    }

    /// <summary>Checks only steps that can be entered are jumped to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stepper_JumpsToOpenSteps()
    {
        var first = new StepDescriptor(FirstKey, FirstCaption);
        var closed = new StepDescriptor(ClosedKey, "Closed", new() { IsEnabled = false });
        var stepper = new Controls.Stepper { State = new([first, closed]) };
        await Assert.That(stepper.JumpToStepCommand.CanExecute(first)).IsTrue();
        await Assert.That(stepper.JumpToStepCommand.CanExecute(closed)).IsFalse();
        await Assert.That(stepper.JumpToStepCommand.CanExecute(1)).IsFalse();
        stepper.CurrentKey = null;
        foreach (var target in new object?[] { null, 1, " ", "missing", closed, ClosedKey })
        {
            stepper.JumpToStepCommand.Execute(target);
            await Assert.That(stepper.CurrentKey).IsNull();
        }

        stepper.JumpToStepCommand.Execute($" {FirstKey} ");
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
        stepper.CurrentKey = null;
        stepper.JumpToStepCommand.Execute(first);
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
        stepper.PreviousStepCommand.Execute(null);
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
    }

    /// <summary>Checks the filter panel's buttons follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterPanel_FollowsTheState()
    {
        var apply = new RecordingCommand();
        var clear = new RecordingCommand();
        var panel = new Controls.DataFilterPanel { ApplyFiltersCommand = apply, ClearFiltersCommand = clear, SearchText = "pump" };
        using var host = new ControlHost(panel);
        await Assert.That(FindButton(panel, ApplyCaption).IsEffectivelyEnabled).IsFalse();

        panel.FilterState = new(null, null, isDirty: true);
        host.Click(FindButton(panel, ApplyCaption));
        await Assert.That(panel.SubmittedQueryState!.Text).IsEqualTo("pump");
        await Assert.That(apply.Parameters[0]).IsSameReferenceAs(panel.SubmittedQueryState);
        await Assert.That(FindButton(panel, "Clear").IsEffectivelyEnabled).IsFalse();

        panel.FilterState = new();
        await Assert.That(FindButton(panel, ApplyCaption).IsEffectivelyEnabled).IsFalse();
        panel.ClearCommand.Execute(null);
        await Assert.That(clear.Parameters).IsEmpty();
        panel.ClearFilters();
        await Assert.That(clear.Parameters[0]).IsSameReferenceAs(panel.FilterState);
    }

    /// <summary>Checks the property grid's buttons follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyGrid_FollowsTheState()
    {
        var commit = new RecordingCommand();
        var reset = new RecordingCommand();
        var grid = new Controls.PropertyGridLite { CommitChangesCommand = commit, ResetChangesCommand = reset };
        using var host = new ControlHost(grid);
        await Assert.That(FindButton(grid, CommitCaption).IsEffectivelyEnabled).IsFalse();
        await Assert.That(grid.CreateVisibleState().Descriptors).IsEmpty();

        var changed = new PropertyDescriptorModel("speed", "Speed", new() { Value = 1, OriginalValue = 0, ResetCommand = new RecordingCommand() });
        grid.InspectorState = new([changed]);
        host.Click(FindButton(grid, CommitCaption));
        await Assert.That(((PropertyGridState)commit.Parameters[0]!).Descriptors[0]).IsSameReferenceAs(changed);
        grid.ResetCommand.Execute(null);
        await Assert.That(reset.Parameters[0]).IsSameReferenceAs(grid.InspectorState);

        grid.InspectorState = new([changed], null, isCommitting: true);
        await Assert.That(FindButton(grid, CommitCaption).IsEffectivelyEnabled).IsFalse();
        grid.CommitCommand.Execute(null);
        await Assert.That(commit.Parameters.Count).IsEqualTo(1);
    }

    /// <summary>Finds the last button with a caption, which is the control's own rather than an item's.</summary>
    /// <param name="control">The control.</param>
    /// <param name="caption">The caption.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">The control has no such button.</exception>
    private static Button FindButton(Control control, string caption)
    {
        Button? found = null;
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is Button button && Equals(button.Content, caption))
            {
                found = button;
            }
        }

        return found ?? throw new InvalidOperationException($"The control has no {caption} button.");
    }
}
