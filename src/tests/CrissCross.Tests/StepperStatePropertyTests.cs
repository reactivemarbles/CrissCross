// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks step selection and movement for any mix of steps, including repeated keys.</summary>
public sealed class StepperStatePropertyTests
{
    /// <summary>The most steps in a workflow.</summary>
    private const int MaximumSteps = 5;

    /// <summary>Generates steps with few keys, so that repeated and missing keys are common.</summary>
    private static readonly Gen<StepDescriptor> Step = Gen.Select(
        Gen.OneOf("a", " b ", "c"),
        Gen.Enum<StepStatus>(),
        Gen.Bool,
        Gen.Bool,
        Gen.Bool,
        Gen.Enum<ValidationSeverity>().Nullable(),
        static (key, status, enabled, canEnter, canLeave, severity) => new StepDescriptor(key, "Step", new()
        {
            Status = status,
            IsEnabled = enabled,
            CanEnter = canEnter,
            CanLeave = canLeave,
            ValidationMessages = severity is { } value ? [new(null, null, "message", value)] : null,
        }));

    /// <summary>Checks the current step and every move flag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_FollowsTheSteps()
    {
        var inputs = Gen.Select(Step.Array[0, MaximumSteps], Gen.OneOf(null, " ", "a", " b", "c ", "missing"));

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (steps, requested) = input;
            var state = new StepperState(steps, requested);
            var index = FindCurrent(steps, requested?.Trim());
            var current = index < 0 ? null : steps[index];
            var blocking = Array.FindAll(steps, static step => step.IsBlocking).Length;
            var mayLeave = current is { CanLeave: true };
            return state.CurrentIndex == index
                && ReferenceEquals(state.CurrentStep, current)
                && state.CurrentKey == current?.Key
                && state.BlockingStepCount == blocking
                && state.CompletedCount == Array.FindAll(steps, static step => step.Status == StepStatus.Completed).Length
                && state.CanGoPrevious == (mayLeave && index > 0 && steps[index - 1].IsAvailable)
                && state.CanGoNext == (mayLeave && index < steps.Length - 1 && steps[index + 1].IsAvailable)
                && state.CanFinish == (mayLeave && index == steps.Length - 1 && blocking == 0)
                && state.ProgressText == (steps.Length == 0 ? "No steps" : string.Create(CultureInfo.InvariantCulture, $"Step {index + 1} of {steps.Length}"));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Finds the step that should be current: the requested one, then the active one, then the first.</summary>
    /// <param name="steps">The steps.</param>
    /// <param name="requested">The requested key.</param>
    /// <returns>The index, or -1 without steps.</returns>
    private static int FindCurrent(StepDescriptor[] steps, string? requested)
    {
        var index = Array.FindIndex(steps, step => step.Key == requested);
        if (index < 0)
        {
            index = Array.FindIndex(steps, static step => step.Status == StepStatus.Active);
        }

        return index < 0 && steps.Length > 0 ? 0 : index;
    }
}
