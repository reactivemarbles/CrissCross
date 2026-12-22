// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Draws everything that can be added to a plot.</summary>
public sealed class PlottableDrawingTests
{
    /// <summary>The width of each drawing.</summary>
    private const int Width = 300;

    /// <summary>The height of each drawing.</summary>
    private const int Height = 200;

    /// <summary>The start of both axes.</summary>
    private const double Start = -1;

    /// <summary>The end of both axes.</summary>
    private const double End = 7;

    /// <summary>Gets the name of each item in the catalogue.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> GetNames() => PlottableCatalogue.GetNames();

    /// <summary>Checks an item shows, and that hiding it leaves the same picture as removing it.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetNames))]
    public async Task Item_ShowsUntilHidden(string name)
    {
        var add = PlottableCatalogue.Items[name][0];
        var shown = Draw(add, static (_, _) => { });
        var hidden = Draw(add, static (_, item) => item.IsVisible = false);
        var removed = Draw(add, ReplaceWithHiddenLine);

        await Assert.That(shown.AsSpan().SequenceEqual(removed)).IsFalse();
        await Assert.That(hidden.AsSpan().SequenceEqual(removed)).IsTrue();
    }

    /// <summary>Checks each way to add an item gives the same picture.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetNames))]
    public async Task EveryOverload_DrawsTheSamePicture(string name)
    {
        var ways = PlottableCatalogue.Items[name];
        var expected = Draw(ways[0], static (_, _) => { });

        for (var index = 1; index < ways.Length; index++)
        {
            var picture = Draw(ways[index], static (_, _) => { });
            await Assert.That(picture.AsSpan().SequenceEqual(expected)).IsTrue().Because($"way {index} to add {name} should match the first");
        }
    }

    /// <summary>Checks fitting the axes to an item gives real limits that hold the item.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetNames))]
    public async Task AutoScale_FitsTheItem(string name)
    {
        using var plot = new Plot();
        var item = PlottableCatalogue.Items[name][0](plot);

        plot.Axes.AutoScale();
        plot.RenderInMemory(Width, Height);
        var wanted = item.GetAxisLimits();
        var view = plot.Axes.GetLimits();

        await Assert.That(view.IsReal).IsTrue();
        await Assert.That(view.HasArea).IsTrue();
        await Assert.That(!wanted.IsRealX || (view.Left <= wanted.Left && view.Right >= wanted.Right)).IsTrue();
        await Assert.That(!wanted.IsRealY || (view.Bottom <= wanted.Bottom && view.Top >= wanted.Top)).IsTrue();
    }

    /// <summary>Checks an item with a legend text appears in the legend.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetNames))]
    public async Task LegendText_AddsLegendItem(string name)
    {
        using var plot = new Plot();
        var item = PlottableCatalogue.Items[name][0](plot);
        List<LegendItem> before = [.. item.LegendItems];
        if (item is IHasLegendText named)
        {
            named.LegendText = name;
            List<LegendItem> after = [.. item.LegendItems];
            await Assert.That(after.Exists(entry => entry.LabelText == name)).IsTrue();
        }

        _ = plot.ShowLegend();
        plot.RenderInMemory(Width, Height);

        await Assert.That(before.TrueForAll(static entry => entry is not null)).IsTrue();
    }

    /// <summary>Removes an item. A hidden line takes its place, because a plot with no items at all chooses its ticks differently.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="item">The item.</param>
    private static void ReplaceWithHiddenLine(Plot plot, IPlottable item)
    {
        plot.Remove(item);
        plot.Add.Line(0, 0, 1, 1).IsVisible = false;
    }

    /// <summary>Draws an item on fixed axes.</summary>
    /// <param name="add">Adds the item.</param>
    /// <param name="change">Changes the plot before it is drawn.</param>
    /// <returns>The pixels of the picture.</returns>
    private static byte[] Draw(Func<Plot, IPlottable> add, Action<Plot, IPlottable> change)
    {
        using var plot = new Plot();
        var item = add(plot);
        if (item is IManagesAxisLimits manager)
        {
            manager.ManageAxisLimits = false;
        }

        change(plot, item);
        plot.Axes.SetLimits(Start, End, Start, End);
        using var picture = plot.GetImage(Width, Height);
        return picture.GetImageBytes(ImageFormat.Bmp);
    }
}
