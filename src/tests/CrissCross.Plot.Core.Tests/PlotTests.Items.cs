// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the items, legend, titles and pictures of a plot.</summary>
public sealed partial class PlotTests
{
    /// <summary>The label of the item in the legend tests.</summary>
    private const string ItemLabel = "Rainfall";

    /// <summary>Checks items can be found and removed by type, by condition and one at a time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_AreFoundAndRemovedByType()
    {
        using Plot plot = new();
        var first = plot.Add.Marker(1, 1);
        var second = plot.Add.Marker(0, 0);
        var text = plot.Add.Text("Note", 1, 1);
        plot.PlottableList.Add(first);

        await Assert.That(plot.GetPlottables().SequenceEqual([first, second, text, first])).IsTrue();
        await Assert.That(plot.GetPlottables<Marker>().SequenceEqual([first, second, first])).IsTrue();
        plot.Remove(first);
        await Assert.That(plot.GetPlottables().SequenceEqual([second, text])).IsTrue();
        plot.Remove<Marker>(marker => marker == first);
        await Assert.That(plot.GetPlottables().SequenceEqual([second, text])).IsTrue();
        plot.Remove<Marker>(marker => marker == second);
        await Assert.That(plot.GetPlottables().SequenceEqual([text])).IsTrue();
        plot.Remove(text.GetType().BaseType!);
        await Assert.That(plot.PlottableList.Count).IsEqualTo(1);
        plot.Remove(text.GetType());
        await Assert.That(plot.PlottableList.Count).IsEqualTo(0);
        _ = plot.Add.Marker(1, 1);
        plot.Clear<Text>();
        await Assert.That(plot.PlottableList.Count).IsEqualTo(1);
        plot.Clear();
        await Assert.That(plot.PlottableList.Count).IsEqualTo(0);
    }

    /// <summary>Checks items move to the front and back, and items from elsewhere are not added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_MoveInTheDrawingOrder()
    {
        using Plot plot = new();
        var first = plot.Add.Marker(0, 0);
        var second = plot.Add.Marker(1, 1);
        var other = new Text();
        plot.MoveToTop(first);
        await Assert.That(plot.PlottableList[^1]).IsSameReferenceAs(first);
        plot.MoveToBottom(first);
        await Assert.That(plot.PlottableList[0]).IsSameReferenceAs(first);
        plot.MoveToTop(other);
        plot.MoveToBottom(other);

        await Assert.That(plot.GetPlottables().SequenceEqual([first, second])).IsTrue();
    }

    /// <summary>Checks axes and panels are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxesAndPanels_AreRemoved()
    {
        using Plot plot = new();
        var axis = plot.Axes.AddRightAxis();
        IPanel panel = plot.ShowLegend(Edge.Right);
        plot.Developer_ShowAxisDetails();
        await Assert.That(axis.ShowDebugInformation).IsTrue();
        plot.Remove(axis);
        plot.Remove(panel);

        await Assert.That(plot.Axes.GetPanels()).DoesNotContain(axis);
        await Assert.That(plot.Axes.GetPanels()).DoesNotContain(panel);
    }

    /// <summary>Checks the grid and axes are hidden and shown together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxesAndGrid_AreHiddenAndShown()
    {
        using Plot plot = new();
        plot.HideAxesAndGrid();
        await Assert.That(plot.Axes.Left.IsVisible).IsFalse();
        await Assert.That(plot.Grid.IsVisible).IsFalse();
        plot.ShowAxesAndGrid();
        await Assert.That(plot.Axes.Left.IsVisible).IsTrue();
        await Assert.That(plot.Grid.IsVisible).IsTrue();
    }

    /// <summary>Checks each way of showing the legend draws the labels, and hiding it leaves them out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Legend_IsShownAndHidden()
    {
        using Plot plot = new();
        plot.Add.Marker(1, 1).LegendText = ItemLabel;
        _ = plot.ShowLegend();
        await Assert.That(HasLabel(plot, ItemLabel)).IsTrue();
        await Assert.That(plot.GetLegendSvgXml()).Contains(ItemLabel);
        using var picture = plot.GetLegendImage();
        await Assert.That(picture.Width).IsGreaterThan(0);
        _ = plot.HideLegend();
        await Assert.That(HasLabel(plot, ItemLabel)).IsFalse();

        var legend = plot.ShowLegend(Alignment.UpperLeft, Orientation.Horizontal);
        await Assert.That(legend.Alignment).IsEqualTo(Alignment.UpperLeft);
        await Assert.That(legend.Orientation).IsEqualTo(Orientation.Horizontal);
        const string Manual = "Snowfall";
        _ = plot.ShowLegend([new() { LabelText = Manual }]);
        await Assert.That(legend.Alignment).IsEqualTo(Alignment.LowerRight);
        await Assert.That(HasLabel(plot, Manual)).IsTrue();
    }

    /// <summary>Checks a legend on an edge is drawn once, along the edge.</summary>
    /// <param name="edge">The edge.</param>
    /// <param name="orientation">The expected direction of the items.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Edge.Right, Orientation.Vertical)]
    [Arguments(Edge.Bottom, Orientation.Horizontal)]
    public async Task EdgeLegend_IsDrawnOnce(Edge edge, Orientation orientation)
    {
        using Plot plot = new();
        plot.Add.Marker(1, 1).LegendText = ItemLabel;
        var panel = plot.ShowLegend(edge);

        await Assert.That(panel.Edge).IsEqualTo(edge);
        await Assert.That(plot.Legend.Orientation).IsEqualTo(orientation);
        await Assert.That(GetVectorPicture(plot).Split(ItemLabel).Length - 1).IsEqualTo(1);
    }

    /// <summary>Checks titles and axis labels are drawn, and keep their size when none is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Titles_KeepTheirSize()
    {
        const float Large = 30;
        using Plot plot = new();
        plot.Title("Main", Large);
        plot.XLabel("Across", Large);
        plot.YLabel("Upward", Large);
        plot.Title();
        plot.XLabel("Along");
        plot.YLabel("Higher");
        LabelStyle[] labels = [plot.Axes.Title.Label, plot.Axes.Bottom.Label, plot.Axes.Left.Label];

        await Assert.That(Array.ConvertAll(labels, static label => label.Text)).IsEquivalentTo(["Main", "Along", "Higher"]);
        await Assert.That(Array.TrueForAll(labels, static label => label.FontSize is Large)).IsTrue();
        await Assert.That(HasLabel(plot, "Main")).IsTrue();
        plot.Title(false);
        await Assert.That(HasLabel(plot, "Main")).IsFalse();
    }

    /// <summary>Checks a plot takes the style of another plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Style_IsCopiedFromAnotherPlot()
    {
        using Plot source = new();
        using Plot target = new();
        source.FigureBackground.Color = Colors.Navy;
        target.SetStyle(source);

        await Assert.That(target.FigureBackground.Color).IsEqualTo(Colors.Navy);
    }

    /// <summary>Checks a surface is drawn to its edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Surface_IsFilled()
    {
        using Plot plot = new();
        plot.FigureBackground.Color = Colors.Red;
        using var surface = SKSurface.Create(new SKImageInfo(ImageSize, ImageSize));
        plot.Render(surface);
        using var image = surface.Snapshot();
        using var picture = SKBitmap.FromImage(image);

        await Assert.That(picture.GetPixel(0, 0)).IsEqualTo(SKColors.Red);
        await Assert.That(picture.GetPixel(ImageSize - 1, ImageSize - 1)).IsEqualTo(SKColors.Red);
    }

    /// <summary>Checks a format that does not exist is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownFormat_IsRefused()
    {
        using Plot plot = new();
        await Assert.That(() => plot.Save("picture", ImageSize, ImageSize, (ImageFormat)(-1))).Throws<ArgumentException>();
    }

    /// <summary>Draws a plot as a vector picture.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The markup.</returns>
    private static string GetVectorPicture(Plot plot)
    {
        const int VectorSize = 400;
        return plot.GetSvgXml(VectorSize, VectorSize);
    }

    /// <summary>Checks whether a picture of a plot has a label.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="label">The label.</param>
    /// <returns>Whether the label is in the picture.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool HasLabel(Plot plot, string label) => GetVectorPicture(plot).Contains(label, StringComparison.Ordinal);
}
