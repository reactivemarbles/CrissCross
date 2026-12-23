// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="SuggestionFilter"/> with generated lists and search texts.</summary>
public sealed class SuggestionFilterPropertyTests
{
    /// <summary>The number of inputs for each property.</summary>
    private const int Iterations = 2_000;

    /// <summary>The longest list and the longest text.</summary>
    private const int MaximumLength = 8;

    /// <summary>The result has the items with every word, in their original order.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Filter_AgreesWithTheRule()
    {
        var text = Gen.String[Gen.Char["abAB "], 0, MaximumLength];

        await Assert
            .That(() => Gen.Select(text.Array[0, MaximumLength], text).Sample(
                static input =>
                {
                    var (items, search) = input;
                    var words = search.ToUpperInvariant().Split(' ');
                    var expected = Array.FindAll(items, item => Array.TrueForAll(words, word => item.ToUpperInvariant().Contains(word, StringComparison.Ordinal)));
                    var matches = SuggestionFilter.Filter(items, search, static item => (string)item);
                    var actual = new string[matches.Count];
                    matches.CopyTo(actual, 0);
                    return actual.AsSpan().SequenceEqual(expected);
                },
                iter: Iterations,
                threads: 1))
            .ThrowsNothing();
    }

    /// <summary>Every item is found by its own text.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Filter_FindsAnItemByItsText() =>
        await Assert
            .That(static () => Gen.String.Sample(
                static text => SuggestionFilter.Filter(new[] { text }, text, static item => (string)item).Count == 1,
                iter: Iterations,
                threads: 1))
            .ThrowsNothing();
}
