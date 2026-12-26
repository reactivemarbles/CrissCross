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

/// <summary>Checks workflow state projection and step requests.</summary>
public sealed class StepperTests
{
    /// <summary>The expected test value.</summary>
    private const int ExpectedNotifications = 3;

    /// <summary>The first step key.</summary>
    private const string FirstKey = "first";

    /// <summary>The second step key.</summary>
    private const string SecondKey = "second";

    /// <summary>The first step title.</summary>
    private const string FirstTitle = "First";

    /// <summary>Replacing state projects its items and notifies navigation commands.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task State_ProjectsStepsAndClearsRemovedState()
    {
        var observed = 0;
        await WinUiThread.Run(async () =>
        {
            var stepper = new Stepper();
            var notifications = 0;
            stepper.NextStepCommand.CanExecuteChanged += (_, _) => notifications++;
            var state = new StepperState((StepDescriptor[])[new(FirstKey, FirstTitle), new(SecondKey, "Second")], FirstKey);
            stepper.State = state;
            await Assert.That(stepper.ItemsSource).IsSameReferenceAs(state.Steps);
            await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
            await Assert.That(stepper.PreviousStepCommand.CanExecute(null)).IsFalse();
            await Assert.That(stepper.NextStepCommand.CanExecute(null)).IsTrue();
            stepper.NextStepCommand.Execute(null);
            await Assert.That(stepper.CurrentKey).IsEqualTo(SecondKey);
            stepper.State = new(state.Steps, SecondKey);
            stepper.PreviousStepCommand.Execute(null);
            await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
            stepper.State = null;
            await Assert.That(stepper.ItemsSource).IsNull();
            await Assert.That(stepper.CurrentKey).IsNull();
            await Assert.That(stepper.NextStepCommand.CanExecute(null)).IsFalse();
            observed = notifications;
        });
        await Assert.That(observed).IsEqualTo(ExpectedNotifications);
    }

    /// <summary>Available steps execute entry and request commands only when each accepts its parameter.</summary>
    /// <param name="accepts">Whether command consumers accept requests.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task RequestStep_EntersAvailableStep(bool accepts)
    {
        string? observed = default;
        await WinUiThread.Run(async () =>
        {
            var enter = new TestDataCommand { Accepts = accepts };
            var requested = new TestDataCommand { Accepts = accepts };
            var first = new StepDescriptor(FirstKey, FirstTitle, new() { EnterCommand = enter });
            var blocked = new StepDescriptor("blocked", "Blocked", new() { IsEnabled = false });
            var stepper = new Stepper { State = new((StepDescriptor[])[first, blocked]), StepRequestedCommand = requested, FinishCommand = requested, CancelCommand = enter };
            stepper.RequestStep(" first ");
            await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
            await Assert.That(enter.Executions).IsEqualTo(accepts ? 1 : 0);
            await Assert.That(requested.Executions).IsEqualTo(accepts ? 1 : 0);
            await Assert.That(enter.Parameter).IsSameReferenceAs(accepts ? first : null);
            await Assert.That(requested.Parameter).IsEqualTo(accepts ? FirstKey : null);
            stepper.RequestStep(null);
            stepper.RequestStep(" ");
            stepper.RequestStep("missing");
            stepper.RequestStep("blocked");
            await Assert.That(stepper.FinishCommand).IsSameReferenceAs(requested);
            await Assert.That(stepper.CancelCommand).IsSameReferenceAs(enter);
            observed = stepper.CurrentKey;
        });
        await Assert.That(observed).IsEqualTo(FirstKey);
    }

    /// <summary>Jump accepts keys and available descriptors and reports every dispatched request.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task JumpToStepCommand_ResolvesDescriptorsAndKeys()
    {
        var observed = 0;
        await WinUiThread.Run(async () =>
        {
            var first = new StepDescriptor(FirstKey, FirstTitle);
            var second = new StepDescriptor(SecondKey, "Second");
            var disabled = new StepDescriptor("disabled", "Disabled", new() { CanEnter = false });
            var stepper = new Stepper { State = new((StepDescriptor[])[first, second, disabled]) };
            var changes = 0;
            stepper.JumpToStepCommand.CanExecuteChanged += (_, _) => changes++;
            await Assert.That(stepper.JumpToStepCommand.CanExecute(first)).IsTrue();
            await Assert.That(stepper.JumpToStepCommand.CanExecute(SecondKey)).IsTrue();
            await Assert.That(stepper.JumpToStepCommand.CanExecute(disabled)).IsFalse();
            await Assert.That(stepper.JumpToStepCommand.CanExecute(null)).IsFalse();
            stepper.JumpToStepCommand.Execute(second);
            await Assert.That(stepper.CurrentKey).IsEqualTo(SecondKey);
            stepper.JumpToStepCommand.Execute(FirstKey);
            await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
            stepper.JumpToStepCommand.Execute(new());
            await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
            observed = changes;
        });
        await Assert.That(observed).IsEqualTo(ExpectedNotifications);
    }
}
