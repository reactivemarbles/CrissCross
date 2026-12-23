// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Drives the navigation engine with random sequences and compares it with a plain list.</summary>
public sealed class RoutedNavigationEnginePropertyTests
{
    /// <summary>The longest sequence.</summary>
    private const int MaximumSteps = 30;

    /// <summary>The operations a host or its platform can perform.</summary>
    private enum Step
    {
        /// <summary>Navigate forward.</summary>
        Forward = 0,

        /// <summary>Navigate forward and clear the history.</summary>
        Reset = 1,

        /// <summary>Navigate forward, but have the current view model refuse.</summary>
        RefusedForward = 2,

        /// <summary>Navigate back.</summary>
        Back = 3,

        /// <summary>Navigate back, but have the current view model refuse.</summary>
        RefusedBack = 4,

        /// <summary>Clear the history.</summary>
        Clear = 5,

        /// <summary>Turn back navigation on or off.</summary>
        ToggleBack = 6,

        /// <summary>Refresh the host.</summary>
        Refresh = 7,

        /// <summary>Record a forward navigation the platform made.</summary>
        PlatformForward = 8,

        /// <summary>Record a back navigation the platform made.</summary>
        PlatformBack = 9,
    }

    /// <summary>Checks the history, current view and view model always match a simple list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySequence_MatchesASimpleHistory()
    {
        var steps = Gen.OneOf(Gen.OneOf(Step.Forward, Step.Forward, Step.Back), Gen.Enum<Step>()).Array[1, MaximumSteps];

        var checkedInputs = PropertyCheck.Holds(steps, FollowsModel);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Runs one sequence against the engine and the list.</summary>
    /// <param name="steps">The operations.</param>
    /// <returns>Whether both agreed after every step.</returns>
    private static bool FollowsModel(Step[] steps)
    {
        using var host = EngineHost.Create();
        var history = new List<RecordingViewModel>();
        RecordingViewModel? current = null;
        for (var index = 0; index < steps.Length; index++)
        {
            current = Apply(host, history, current, steps[index], new($"step-{index}"));
            if (!Matches(host, history, current))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Applies one operation to both sides.</summary>
    /// <param name="host">The host under test.</param>
    /// <param name="history">The expected history.</param>
    /// <param name="current">The expected view model on screen.</param>
    /// <param name="step">The operation.</param>
    /// <param name="next">The view model for a forward operation.</param>
    /// <returns>The view model that should now be on screen.</returns>
    private static RecordingViewModel? Apply(
        EngineHost host,
        List<RecordingViewModel> history,
        RecordingViewModel? current,
        Step step,
        RecordingViewModel next)
    {
        var refused = Refuse(step, current);
        switch (step)
        {
            case Step.Forward or Step.Reset or Step.RefusedForward:
            {
                host.Engine.Navigate(next, new RecordingView(), null, step == Step.Reset);
                return refused ? current : Push(history, next, step == Step.Reset);
            }

            case Step.Back or Step.RefusedBack:
            {
                _ = host.Engine.NavigateBack(null);
                return refused || host.NavigateBackIsEnabled != true ? current : Pop(history, current);
            }

            case Step.PlatformForward:
            {
                host.Engine.RecordForward(next, new RecordingView { ViewModel = next });
                return Push(history, next, reset: false);
            }

            case Step.PlatformBack:
            {
                host.Engine.RecordBack();
                return Pop(history, current);
            }

            case Step.Clear:
            {
                host.Engine.ClearHistory();
                history.Clear();
                return current;
            }

            case Step.ToggleBack:
            {
                host.NavigateBackIsEnabled = host.NavigateBackIsEnabled != true;
                return current;
            }

            default:
            {
                host.Engine.Refresh();
                Trim(history, host.NavigateBackIsEnabled == false);
                return current;
            }
        }
    }

    /// <summary>Tells the current view model whether to refuse the next request.</summary>
    /// <param name="step">The operation.</param>
    /// <param name="current">The view model on screen.</param>
    /// <returns>Whether the request will be refused.</returns>
    private static bool Refuse(Step step, RecordingViewModel? current)
    {
        if (current is null)
        {
            return false;
        }

        current.Cancel = step is Step.RefusedForward or Step.RefusedBack;
        return current.Cancel;
    }

    /// <summary>Adds an expected entry.</summary>
    /// <param name="history">The expected history.</param>
    /// <param name="next">The new entry.</param>
    /// <param name="reset">Whether to clear the history first.</param>
    /// <returns>The view model that should now be on screen, which is <paramref name="next"/>.</returns>
    private static RecordingViewModel Push(List<RecordingViewModel> history, RecordingViewModel next, bool reset)
    {
        if (reset)
        {
            history.Clear();
        }

        history.Add(next);
        return next;
    }

    /// <summary>Keeps only the newest expected entry when back navigation is off.</summary>
    /// <param name="history">The expected history.</param>
    /// <param name="backIsOff">Whether back navigation is off.</param>
    private static void Trim(List<RecordingViewModel> history, bool backIsOff)
    {
        if (!backIsOff || history.Count <= 1)
        {
            return;
        }

        history.RemoveRange(0, history.Count - 1);
    }

    /// <summary>Removes the newest expected entry unless it is the only one.</summary>
    /// <param name="history">The expected history.</param>
    /// <param name="current">The expected view model on screen.</param>
    /// <returns>The view model that should now be on screen.</returns>
    private static RecordingViewModel? Pop(List<RecordingViewModel> history, RecordingViewModel? current)
    {
        if (history.Count <= 1)
        {
            return current;
        }

        history.RemoveAt(history.Count - 1);
        return history[^1];
    }

    /// <summary>Compares the engine with the expected state.</summary>
    /// <param name="host">The host under test.</param>
    /// <param name="history">The expected history.</param>
    /// <param name="current">The expected view model on screen.</param>
    /// <returns>Whether they agree.</returns>
    private static bool Matches(EngineHost host, List<RecordingViewModel> history, RecordingViewModel? current) =>
        host.NavigationStack.Count == history.Count
        && ReferenceEquals(host.Engine.ActiveViewModel, current)
        && ReferenceEquals(host.Engine.CurrentView?.ViewModel, current);
}
