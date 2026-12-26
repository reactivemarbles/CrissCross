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

/// <summary>Checks which label a search query opens in <see cref="NavigationSuggestions"/>.</summary>
public sealed class NavigationSuggestionsTests
{
    /// <summary>The menu labels in menu order.</summary>
    private static readonly string[] _labels = ["Home page", "Home", "Color picker", "Date picker"];

    /// <summary>An equal label wins over an earlier partial match, and words match in any order and case.</summary>
    /// <param name="query">The submitted query.</param>
    /// <param name="expected">The expected label.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("home", "Home")]
    [Arguments("hom", "Home page")]
    [Arguments("PICKER", "Color picker")]
    [Arguments("picker  date", "Date picker")]
    [Arguments(" page ", "Home page")]
    [Arguments("home picker", null)]
    [Arguments("", null)]
    [Arguments("   ", null)]
    [Arguments(null, null)]
    public async Task FindBest_FindsTheNamedLabel(string? query, string? expected) =>
        await Assert.That(NavigationSuggestions.FindBest(_labels, query)).IsEqualTo(expected);

    /// <summary>An empty menu has no match.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FindBest_WithoutLabels_FindsNothing() =>
        await Assert.That(NavigationSuggestions.FindBest([], "home")).IsNull();
}
