// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the cell size of <see cref="VirtualizingGridView"/>.</summary>
public sealed class VirtualizingGridViewTests
{
    /// <summary>The NativeItemCount test value.</summary>
    private const int NativeItemCount = 30;

    /// <summary>The largest length of a row.</summary>
    private const int MaximumLength = 2_000;

    /// <summary>The smallest length of an item.</summary>
    private const int MinimumItemWidth = 25;

    /// <summary>The largest length of an item.</summary>
    private const int MaximumItemWidth = 300;

    /// <summary>The distance allowed for the slack against rounding errors.</summary>
    private const double Tolerance = 0.02;

    /// <summary>A cell holds an item of 100 and its part of the space, and the margin places the first item.</summary>
    /// <param name="mode">The spacing mode.</param>
    /// <param name="stretch">Whether items fill the row.</param>
    /// <param name="rowWidth">The length of the row.</param>
    /// <param name="maximum">The largest length of an item.</param>
    /// <param name="slot">The expected length of a cell.</param>
    /// <param name="margin">The expected margin of the panel.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(SpacingMode.None, false, 340D, double.PositiveInfinity, 100D, 0D)]
    [Arguments(SpacingMode.Uniform, false, 340D, double.PositiveInfinity, 110D, 5D)]
    [Arguments(SpacingMode.BetweenItemsOnly, false, 340D, double.PositiveInfinity, 120D, -10D)]
    [Arguments(SpacingMode.StartAndEndOnly, false, 340D, double.PositiveInfinity, 100D, 20D)]
    [Arguments(SpacingMode.Uniform, true, 330D, double.PositiveInfinity, 110D, 0D)]
    [Arguments(SpacingMode.Uniform, true, 340D, 105D, 111.25D, 3.125D)]
    public async Task GetSlot_SharesTheRow(SpacingMode mode, bool stretch, double rowWidth, double maximum, double slot, double margin)
    {
        const double itemWidth = 100D;

        var actual = VirtualizingGridView.GetSlot(mode, stretch, rowWidth, itemWidth, maximum);

        await Assert.That(actual.Slot).IsEqualTo(slot).Within(Tolerance);
        await Assert.That(actual.Margin).IsEqualTo(margin).Within(Tolerance);
    }

    /// <summary>The panel fits exactly as many cells as items fit into the row, so the spacing never moves an item to another row.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetSlot_KeepsTheNumberOfItemsInARow()
    {
        var inputs = Gen.Select(
            Gen.Enum<SpacingMode>(),
            Gen.Bool,
            Gen.Int[MaximumItemWidth, MaximumLength],
            Gen.Int[MinimumItemWidth, MaximumItemWidth]);

        await Assert.That(() => inputs.Sample(
            static (mode, stretch, rowWidth, itemWidth) =>
            {
                var (slot, margin) = VirtualizingGridView.GetSlot(mode, stretch, rowWidth, itemWidth, double.PositiveInfinity);
                return (int)Math.Floor((rowWidth - margin - margin) / slot) == WrapMetrics.GetItemsPerRow(rowWidth, itemWidth, 1);
            },
            threads: 1)).ThrowsNothing();
    }

    /// <summary>The native panel uses the item size and follows the view orientation.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NativePanelFollowsOrientationAndItemSize()
    {
        var replacementRealized = false;
        await WinUiThread.Run(async () =>
        {
            var view = new VirtualizingGridView
            {
                ItemTemplate = (DataTemplate)XamlReader.Load(
                    "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>"
                    + "<Border Width='80' Height='40'><TextBlock Text='{Binding}'/></Border>"
                    + "</DataTemplate>"),
                SpacingMode = SpacingMode.None,
            };
            for (var index = 0; index < NativeItemCount; index++)
            {
                view.Items.Add(index);
            }

            await TestWindow.Show(view, async () =>
            {
                await Assert.That(await TestWindow.WaitUntil(() => view.ItemsPanelRoot is ItemsWrapGrid { ItemWidth: > 0D, ItemHeight: > 0D })).IsTrue();
                var panel = await Assert.That(view.ItemsPanelRoot).IsTypeOf<ItemsWrapGrid>() ?? throw new InvalidOperationException("The expected template element is missing.");
                await Assert.That(panel.Orientation).IsEqualTo(Orientation.Horizontal);
                await Assert.That(panel.CacheLength).IsEqualTo(1D);
                view.Orientation = Orientation.Horizontal;
                view.UpdateLayout();
                await Assert.That(panel.Orientation).IsEqualTo(Orientation.Vertical);
                await Assert.That(ScrollViewer.GetHorizontalScrollMode(view)).IsEqualTo(ScrollMode.Auto);
                await Assert.That(ScrollViewer.GetVerticalScrollMode(view)).IsEqualTo(ScrollMode.Disabled);
                await Assert.That(ScrollViewer.GetHorizontalScrollBarVisibility(view)).IsEqualTo(ScrollBarVisibility.Auto);
                view.StretchItems = true;
                view.SpacingMode = SpacingMode.Uniform;
                view.Orientation = Orientation.Vertical;
                view.UpdateLayout();
                await Assert.That(panel.Orientation).IsEqualTo(Orientation.Horizontal);
                await Assert.That(ScrollViewer.GetVerticalScrollMode(view)).IsEqualTo(ScrollMode.Auto);
                await Assert.That(ScrollViewer.GetHorizontalScrollMode(view)).IsEqualTo(ScrollMode.Disabled);
                await Assert.That(panel.ItemWidth > 0D).IsTrue();
                await Assert.That(panel.ItemHeight > 0D).IsTrue();
                view.Items.Clear();
                view.Items.Add("Replacement");
                view.UpdateLayout();
                replacementRealized = await TestWindow.WaitUntil(() => view.ContainerFromIndex(0) is not null);
            });
        });
        await Assert.That(replacementRealized).IsTrue();
    }
}
