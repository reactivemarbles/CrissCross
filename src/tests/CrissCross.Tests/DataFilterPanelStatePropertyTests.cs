// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks which filters are active and what they are called.</summary>
public sealed class DataFilterPanelStatePropertyTests
{
    /// <summary>The most filters.</summary>
    private const int MaximumFilters = 5;

    /// <summary>Generates filters whose values may be missing or blank.</summary>
    private static readonly Gen<FilterExpression> Expression = Gen.Select(
        Gen.OneOf("name", "age"),
        Gen.Enum<FilterOperator>(),
        Gen.OneOf<object?>(null, string.Empty, "  ", "x", 0, false),
        Gen.OneOf(null, " ", "Shown"),
        Gen.Bool,
        static (key, @operator, value, name, enabled) => new FilterExpression(key, @operator, value, name, enabled));

    /// <summary>Checks only enabled filters with a value are active, in order, and that the search query holds the same ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_KeepsFiltersWithValues()
    {
        var inputs = Gen.Select(Expression.Array[0, MaximumFilters], Gen.Bool);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (expressions, described) = input;
            var descriptor = new FilterDescriptor("name", "Full name", FilterEditorKind.Text);
            var state = new DataFilterPanelState(described ? [descriptor] : null, expressions);
            var active = Array.FindAll(expressions, static candidate => candidate.IsEnabled && !string.IsNullOrWhiteSpace(candidate.Value?.ToString()));
            var query = state.ToSearchQueryState("text");
            return state.ActiveExpressions.SequenceEqual(active)
                && Array.ConvertAll([.. state.ActiveTokens], static token => token.Key).SequenceEqual(Array.ConvertAll(active, static candidate => candidate.Key))
                && Array.TrueForAll([.. state.ActiveTokens], token => IsNamed(token, active, described))
                && query.ActiveFilterCount == active.Length
                && query.IsFiltered == active.Length > 0;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks that a token starts with the name of a filter that has its key.</summary>
    /// <param name="token">The token.</param>
    /// <param name="active">The active filters.</param>
    /// <param name="described">Whether the name field has a descriptor.</param>
    /// <returns>Whether such a filter exists.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNamed(FilterToken token, FilterExpression[] active, bool described) =>
        Array.Exists(active, candidate => candidate.Key == token.Key && token.DisplayText.StartsWith(ExpectedName(candidate, described), StringComparison.Ordinal));

    /// <summary>Gets the name a filter should show.</summary>
    /// <param name="expression">The filter.</param>
    /// <param name="described">Whether the name field has a descriptor.</param>
    /// <returns>The name.</returns>
    private static string ExpectedName(FilterExpression expression, bool described)
    {
        if (described && expression.FieldKey == "name")
        {
            return "Full name";
        }

        return string.IsNullOrWhiteSpace(expression.DisplayName) ? expression.FieldKey : expression.DisplayName;
    }
}
