// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks message counts and field lookup.</summary>
public sealed class ValidationSummaryStatePropertyTests
{
    /// <summary>The most messages.</summary>
    private const int MaximumMessages = 8;

    /// <summary>Checks the counts, the first error and lookup by field.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_CountsEachSeverity()
    {
        var message = Gen.Select(
            Gen.OneOf(null, " ", "name", " Name "),
            Gen.Enum<ValidationSeverity>(),
            static (field, severity) => new ValidationMessage(field, null, "message", severity));
        var inputs = Gen.Select(message.Array[0, MaximumMessages], Gen.OneOf("name", " NAME", " ", "other"));

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (messages, field) = input;
            var state = new ValidationSummaryState(messages);
            var matches = Array.FindAll(messages, candidate => candidate.FieldKey is { } key && key.Equals(field.Trim(), StringComparison.OrdinalIgnoreCase));
            return state.ErrorCount == Count(messages, ValidationSeverity.Error)
                && state.WarningCount == Count(messages, ValidationSeverity.Warning)
                && state.PendingCount == Count(messages, ValidationSeverity.Pending)
                && state.IsValid == !Array.Exists(messages, static candidate => candidate.Severity is ValidationSeverity.Error or ValidationSeverity.Pending)
                && ReferenceEquals(state.FirstError, Array.Find(messages, static candidate => candidate.Severity == ValidationSeverity.Error))
                && state.GetMessagesForField(field).SequenceEqual(matches);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Counts the messages of one severity.</summary>
    /// <param name="messages">The messages.</param>
    /// <param name="severity">The severity.</param>
    /// <returns>The count.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int Count(ValidationMessage[] messages, ValidationSeverity severity) =>
        Array.FindAll(messages, candidate => candidate.Severity == severity).Length;
}
