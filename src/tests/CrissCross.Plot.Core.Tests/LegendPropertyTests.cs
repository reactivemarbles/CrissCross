// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks legends place their items without overlaps, and never change the plots they describe.</summary>
public sealed class LegendPropertyTests
{
    /// <summary>The most items in a legend.</summary>
    private const int MaximumItems = 12;

    /// <summary>The largest side of the space for a legend.</summary>
    private const int MaximumSide = 400;

    /// <summary>The largest marker, which is larger than a normal symbol.</summary>
    private const int MaximumMarker = 40;

    /// <summary>The largest rounding error allowed.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The longest label.</summary>
    private const int MaximumLabel = 12;

    /// <summary>A text size that is not the usual one.</summary>
    private const float LargeText = 30;

    /// <summary>The name that a vector picture gives to the color of the debug rectangles.</summary>
    private const string DebugColor = "fuchsia";

    /// <summary>Values that rise.</summary>
    private static readonly double[] _rising = [0, 1];

    /// <summary>Values that fall.</summary>
    private static readonly double[] _falling = [1, 0];

    /// <summary>Makes legends, and the space each one has.</summary>
    private static readonly Gen<(string[] Labels, int[] Markers, Orientation Orientation, bool Tight, PixelSize Space)> _legends =
        from labels in Gen.String[Gen.Char.AlphaNumeric, 1, MaximumLabel].Array[1, MaximumItems]
        from markers in Gen.Int[0, MaximumMarker].Array[labels.Length]
        from orientation in Gen.Enum<Orientation>()
        from tight in Gen.Bool
        from width in Gen.Int[1, MaximumSide]
        from height in Gen.Int[1, MaximumSide]
        select (labels, markers, orientation, tight, new PixelSize((float)width, height));

    /// <summary>Checks a legend has a real size that fits its space, whatever its items need.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layouts_AlwaysFitTheirSpace()
    {
        var checks = PropertyCheck.Holds(_legends, static input =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            var legend = Configure(plot, input);
            var layout = legend.GetLayout(input.Space, paint);
            return layout.LegendItems.Length == input.Labels.Length
                && layout.LegendRect.Width <= Math.Max(input.Space.Width, legend.Padding.Horizontal) + Tolerance
                && layout.LegendRect.Height <= Math.Max(input.Space.Height, legend.Padding.Vertical) + Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks no two items overlap, and each label has all the room it asked for when there is enough space.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_NeverOverlap()
    {
        var checks = PropertyCheck.Holds(_legends, static input =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            var legend = Configure(plot, input);
            var limited = legend.GetLayout(input.Space, paint);
            var free = legend.GetLayout(PixelSize.Infinity, paint);
            return AreSeparate(limited) && AreSeparate(free) && LabelsHaveRoom(free, paint);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks showing one marker shape for every item leaves the plot's own markers alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarkerShapeOverride_LeavesThePlotAlone()
    {
        using var plot = new Plot();
        var scatter = plot.Add.Scatter(_rising, _rising);
        scatter.LegendText = "line";
        var (shape, size, color) = (scatter.MarkerStyle.Shape, scatter.MarkerStyle.Size, scatter.MarkerStyle.FillColor);
        var legend = plot.ShowLegend();
        legend.ManualItems.Add(new() { LabelText = "fill", FillColor = Colors.Red, MarkerColor = Colors.Transparent });
        legend.MarkerShapeOverride = MarkerShape.FilledSquare;
        plot.RenderInMemory();

        await Assert.That(scatter.MarkerStyle.Shape).IsEqualTo(shape);
        await Assert.That(Exactly.Same(scatter.MarkerStyle.Size, size)).IsTrue();
        await Assert.That(scatter.MarkerStyle.FillColor).IsEqualTo(color);
        using var image = legend.GetImage();
        await Assert.That(Has(image, Colors.Red)).IsTrue();
    }

    /// <summary>Checks which items a legend shows, and their order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_AreOrderedAndFiltered()
    {
        using var plot = new Plot();
        var shown = plot.Add.Scatter(_rising, _rising);
        shown.LegendText = "shown";
        var hidden = plot.Add.Scatter(_rising, _falling);
        hidden.LegendText = "hidden";
        hidden.IsVisible = false;
        _ = plot.Add.Scatter(_rising, _falling);
        var legend = plot.ShowLegend();
        legend.ManualItems.Add(new() { LabelText = "last" });
        legend.ManualItems.Add(new() { LabelText = "second", Index = 1 });
        legend.ManualItems.Add(new() { LabelText = "first", Index = 0 });
        legend.ManualItems.Add(new() { LabelText = "third", Index = 1 });
        legend.ManualItems.Add(new() { LabelText = "never", IsVisible = false });

        await Assert.That(GetLabels(legend)).IsEqualTo("first,second,third,shown,last");
        legend.ShowItemsFromHiddenPlottables = true;
        await Assert.That(GetLabels(legend)).IsEqualTo("first,second,third,shown,hidden,last");
        legend.DisplayPlottableLegendItems = false;
        await Assert.That(GetLabels(legend)).IsEqualTo("first,second,third,last");
    }

    /// <summary>Checks one text style can be set for every item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextSettings_ApplyToEveryItem()
    {
        using var plot = new Plot();
        var legend = plot.ShowLegend([new() { LabelText = "one" }, new() { LabelText = "two" }], Alignment.UpperLeft);
        legend.FontSize = LargeText;
        legend.FontColor = Colors.Green;
        legend.FontName = Fonts.Monospace;
        var items = legend.GetItems();

        await Assert.That(Array.TrueForAll(items, static item => Exactly.Same(item.LabelFontSize, LargeText))).IsTrue();
        await Assert.That(Array.TrueForAll(items, static item => item.LabelFontColor == Colors.Green)).IsTrue();
        await Assert.That(Array.TrueForAll(items, static item => item.LabelFontName == Fonts.Monospace)).IsTrue();
        legend.FontName = null;
        legend.SetBestFontOnEachRender = true;
        await Assert.That(legend.GetItems().Length).IsEqualTo(items.Length);
    }

    /// <summary>Checks an empty, hidden or crowded legend can be drawn in every form.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusualLegends_CanBeDrawn()
    {
        using var plot = new Plot();
        var legend = plot.ShowLegend(Alignment.UpperRight, Orientation.Horizontal);
        using var empty = legend.GetImage();
        await Assert.That(empty.Width).IsEqualTo(1);
        await Assert.That(legend.GetSvgXml()).Contains("<svg");
        plot.RenderInMemory();
        await Assert.That(float.IsNaN(legend.LastRenderSize.Width)).IsTrue();

        for (int i = 0; i < MaximumSide; i++)
        {
            legend.ManualItems.Add(new() { LabelText = "item", LineColor = Colors.Blue, LineWidth = 1 });
        }

        await Assert.That(legend.GetSvgXml()).DoesNotContain(DebugColor);
        legend.ShowItemRectangles_DEBUG = true;
        await Assert.That(legend.GetSvgXml()).Contains(DebugColor);
        plot.RenderInMemory();
        await Assert.That(legend.LastRenderSize.Area > 0).IsTrue();
        await Assert.That(legend.GetSvgXml()).Contains("item");
        legend.IsVisible = false;
        plot.RenderInMemory();
        await Assert.That(legend.GetAxisLimits()).IsEqualTo(AxisLimits.NoLimits);
    }

    /// <summary>Sets up a legend.</summary>
    /// <param name="plot">The plot that owns it.</param>
    /// <param name="input">The items and layout.</param>
    /// <returns>The legend.</returns>
    private static Legend Configure(Plot plot, (string[] Labels, int[] Markers, Orientation Orientation, bool Tight, PixelSize Space) input)
    {
        var legend = plot.Legend;
        legend.Orientation = input.Orientation;
        legend.TightHorizontalWrapping = input.Tight;
        for (int i = 0; i < input.Labels.Length; i++)
        {
            legend.ManualItems.Add(new() { LabelText = input.Labels[i], MarkerSize = input.Markers[i] });
        }

        return legend;
    }

    /// <summary>Checks no label shares pixels with another label or symbol. An item with no room is not drawn.</summary>
    /// <param name="layout">The layout.</param>
    /// <returns>Whether every item is separate.</returns>
    private static bool AreSeparate(in LegendLayout layout)
    {
        for (int i = 0; i < layout.LabelRects.Length; i++)
        {
            for (int other = 0; other < i; other++)
            {
                if (Overlaps(layout.LabelRects[i], layout.LabelRects[other]) || Overlaps(layout.SymbolRects[i], layout.SymbolRects[other]))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks two rectangles share more than an edge.</summary>
    /// <param name="first">The first rectangle.</param>
    /// <param name="second">The second rectangle.</param>
    /// <returns>Whether they overlap.</returns>
    private static bool Overlaps(PixelRect first, PixelRect second)
    {
        var shared = first.Intersect(second);
        return shared.Width > Tolerance && shared.Height > Tolerance;
    }

    /// <summary>Checks every label rectangle is at least as wide as its text.</summary>
    /// <param name="layout">The layout.</param>
    /// <param name="paint">The paint to measure with.</param>
    /// <returns>Whether every label has room.</returns>
    private static bool LabelsHaveRoom(in LegendLayout layout, Paint paint)
    {
        for (int i = 0; i < layout.LegendItems.Length; i++)
        {
            var item = layout.LegendItems[i];
            if (layout.LabelRects[i].Width + Tolerance < item.LabelStyle.Measure(item.LabelText, paint).Width)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Joins the labels a legend shows.</summary>
    /// <param name="legend">The legend.</param>
    /// <returns>The labels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetLabels(Legend legend) => string.Join(",", Array.ConvertAll(legend.GetItems(), static item => item.LabelText));

    /// <summary>Checks a picture has a pixel of a color.</summary>
    /// <param name="image">The picture.</param>
    /// <param name="color">The color.</param>
    /// <returns>Whether it has one.</returns>
    private static bool Has(Image image, Color color)
    {
        var pixels = image.GetArrayRGB();
        for (int row = 0; row < pixels.GetLength(0); row++)
        {
            for (int column = 0; column < pixels.GetLength(1); column++)
            {
                if (pixels[row, column].ToStringRGB() == color.ToStringRGB())
                {
                    return true;
                }
            }
        }

        return false;
    }
}
