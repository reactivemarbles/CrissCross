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

/// <summary>Checks the shared widths of <see cref="TreeGridHeaderPanel"/>.</summary>
public sealed class TreeGridHeaderPanelTests
{
    /// <summary>Headers of one group get the width of the widest one. Names are case-sensitive, and headers without a group are left alone.</summary>
    /// <param name="groups">The groups of the headers.</param>
    /// <param name="widths">The width that each header needs.</param>
    /// <param name="expected">The expected widths.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new[] { "a", "a", "b" }, new[] { 10D, 30D, 20D }, new[] { 30D, 30D, 20D })]
    [Arguments(new[] { "a", "b", "a" }, new[] { 30D, 20D, 10D }, new[] { 30D, 20D, 30D })]
    [Arguments(new[] { null, "", null }, new[] { 10D, 30D, 20D }, new[] { 10D, 30D, 20D })]
    [Arguments(new[] { "a", "A" }, new[] { 10D, 30D }, new[] { 10D, 30D })]
    public async Task ShareWidths_UsesTheWidestOfAGroup(string?[] groups, double[] widths, double[] expected)
    {
        var actual = widths.AsSpan().ToArray();

        TreeGridHeaderPanel.ShareWidths(groups, actual);

        await Assert.That(actual.SequenceEqual(expected)).IsTrue();
    }
}
