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

/// <summary>Checks the row of a <see cref="StatusBarPanel"/>.</summary>
public sealed class StatusBarPanelTests
{
    /// <summary>The width of the row.</summary>
    private const double Available = 100D;

    /// <summary>
    /// Items stand at both ends, and the last start item fills the space between. Items never get more than the row has,
    /// and end items go first.
    /// </summary>
    /// <param name="widths">The width of each item.</param>
    /// <param name="ends">One letter for each item: S for a start item and E for an end item.</param>
    /// <param name="starts">The expected position of each item.</param>
    /// <param name="lengths">The expected width of each item.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(new double[0], "", new double[0], new double[0])]
    [Arguments(new[] { 20D, 30D }, "SS", new[] { 0D, 20D }, new[] { 20D, 80D })]
    [Arguments(new[] { 20D, 30D }, "SE", new[] { 0D, 70D }, new[] { 70D, 30D })]
    [Arguments(new[] { 20D, 30D }, "ES", new[] { 80D, 0D }, new[] { 20D, 80D })]
    [Arguments(new[] { 20D, 30D }, "EE", new[] { 50D, 70D }, new[] { 20D, 30D })]
    [Arguments(new[] { 10D, 20D, 30D, 5D }, "SESE", new[] { 0D, 75D, 10D, 95D }, new[] { 10D, 20D, 65D, 5D })]
    [Arguments(new[] { 80D, 40D, 10D }, "SSS", new[] { 0D, 80D, 100D }, new[] { 80D, 20D, 0D })]
    [Arguments(new[] { 50D, 120D }, "SE", new[] { 0D, 0D }, new[] { 0D, 100D })]
    [Arguments(new[] { 70D, 60D }, "EE", new[] { 0D, 40D }, new[] { 40D, 60D })]
    public async Task Arrange_FillsTheRow(double[] widths, string ends, double[] starts, double[] lengths)
    {
        var slots = new (double Start, double Length)[widths.Length];

        StatusBarPanel.Arrange(widths, Array.ConvertAll(ends.ToCharArray(), static end => end == 'E'), Available, slots);

        await Assert.That(slots.Length).IsEqualTo(starts.Length);
        for (var index = 0; index < slots.Length; index++)
        {
            await Assert.That(slots[index]).IsEqualTo((starts[index], lengths[index]));
        }
    }
}
