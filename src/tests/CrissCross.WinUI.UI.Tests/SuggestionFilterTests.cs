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

/// <summary>Checks the search of <see cref="SuggestionFilter"/>.</summary>
public sealed class SuggestionFilterTests
{
    /// <summary>The items to search.</summary>
    private static readonly string[] Items = ["Red apple", "Green apple", "Red cherry", "Banana"];

    /// <summary>An item fits when it contains every word, in any order and any case.</summary>
    /// <param name="text">The search text.</param>
    /// <param name="expected">The expected items.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("apple", "Red apple|Green apple")]
    [Arguments("APPLE red", "Red apple")]
    [Arguments("  red  ", "Red apple|Red cherry")]
    [Arguments("an", "Banana")]
    [Arguments("red banana", "")]
    public async Task Filter_FindsAllWords(string text, string expected)
    {
        var matches = (List<object>)SuggestionFilter.Filter(Items, text, static item => (string)item);

        await Assert.That(string.Join('|', matches)).IsEqualTo(expected);
    }

    /// <summary>A search text without words returns the original list.</summary>
    /// <param name="text">The search text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("   ")]
    public async Task Filter_ReturnsTheListWithoutWords(string text) =>
        await Assert.That(ReferenceEquals(SuggestionFilter.Filter(Items, text, static item => (string)item), Items)).IsTrue();

    /// <summary>Missing items are left out, and the text comes from the caller.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Filter_SkipsMissingItems()
    {
        object?[] items = [null, true, false];

        var matches = SuggestionFilter.Filter(items, "yes", static item => item is true ? "yes" : "no");

        await Assert.That(matches.Count).IsEqualTo(1);
        await Assert.That(matches[0] is true).IsTrue();
    }
}
