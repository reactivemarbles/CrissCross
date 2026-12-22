// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how a plot turns pixels into positions on its axes, and finds what is under the pointer.</summary>
public sealed class PlotPropertyTests
{
    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const double Tolerance = 0.05;

    /// <summary>The width and height of each drawing.</summary>
    private const int Size = 280;

    /// <summary>The largest value at the start of an axis.</summary>
    private const int MaximumValue = 100;

    /// <summary>The largest search radius, in pixels.</summary>
    private const int MaximumRadius = 20;

    /// <summary>The largest scale of the plot.</summary>
    private const int MaximumScale = 3;

    /// <summary>Makes plots with either axis reversed, at any scale.</summary>
    private static readonly Gen<View> _views =
        from left in Gen.Int[-MaximumValue, MaximumValue]
        from bottom in Gen.Int[-MaximumValue, MaximumValue]
        from width in Gen.Int[1, MaximumValue]
        from height in Gen.Int[1, MaximumValue]
        from reversedX in Gen.Bool
        from reversedY in Gen.Bool
        from scale in Gen.Int[1, MaximumScale]
        from x in Gen.Int[0, Size]
        from y in Gen.Int[0, Size]
        from radius in Gen.Int[1, MaximumRadius]
        select new View(left, bottom, reversedX ? -width : width, reversedY ? -height : height, scale, new(x, y), radius);

    /// <summary>Checks a pixel turned into a position and back is the same pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixel_SurvivesTheRoundTrip()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = view.Open();
            return IsClose(plot.GetPixel(plot.GetCoordinates(view.Pointer)), view.Pointer)
                && plot.GetCoordinates(view.Pointer.X, view.Pointer.Y) == plot.GetCoordinates(view.Pointer);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the area around the pointer reaches the search radius on every side, even on reversed axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Area_SurroundsThePointer()
    {
        var checks = PropertyCheck.Holds(_views, static view =>
        {
            using var plot = view.Open();
            var pointer = plot.GetCoordinates(view.Pointer);
            var fromPixel = plot.GetCoordinateRect(view.Pointer, view.Radius);
            return fromPixel == plot.GetCoordinateRect(view.Pointer.X, view.Pointer.Y, view.Radius)
                && Reaches(plot, view, fromPixel)
                && Reaches(plot, view, plot.GetCoordinateRect(pointer, view.Radius))
                && fromPixel.Contains(pointer);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the axis beside each edge of the data is found, and none is found over the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axis_IsFoundBesideTheData()
    {
        using var plot = new Plot();
        plot.DrawLayout(Size, Size);
        var data = plot.LastRender.DataRect;

        await Assert.That(plot.GetAxis(new(data.Left - 1, data.Center.Y))).IsSameReferenceAs(plot.Axes.Left);
        await Assert.That(plot.GetAxis(new(data.Center.X, data.Bottom + 1))).IsSameReferenceAs(plot.Axes.Bottom);
        await Assert.That(plot.GetAxis(data.Center)).IsNull();
    }

    /// <summary>Checks the pointer can move over a plot that was never drawn, or has a new axis that is not drawn yet.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Panel_IsNotFoundBeforeItIsDrawn()
    {
        using var plot = new Plot();
        await Assert.That(plot.GetPanel(new(1, 1), axesOnly: false)).IsNull();

        plot.DrawLayout(Size, Size);
        var data = plot.LastRender.DataRect;
        var added = plot.Axes.AddLeftAxis();

        await Assert.That(plot.GetPanel(new(data.Left - 1, data.Center.Y), axesOnly: false)).IsSameReferenceAs(plot.Axes.Left);
        await Assert.That(plot.GetAxis(data.Center)).IsNull();

        plot.DrawLayout(Size, Size);
        await Assert.That(plot.LastRender.Layout.PanelSizes.ContainsKey(added)).IsTrue();
    }

    /// <summary>Checks the newest item under the pointer is the one that can be dragged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handle_BelongsToTheNewestItem()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(0, 1, 0, 1);
        plot.DrawLayout(Size, Size);
        var pointer = plot.LastRender.DataRect.Center;
        await Assert.That(plot.GetInteractiveHandle(pointer.X, pointer.Y)).IsNull();

        var position = plot.GetCoordinates(pointer);
        _ = plot.Add.InteractiveMarker(position);
        var newest = plot.Add.InteractiveMarker(position);
        _ = plot.Add.Marker(position);

        var handle = plot.GetInteractiveHandle(pointer.X, pointer.Y);
        await Assert.That(handle?.Parent).IsSameReferenceAs(newest);
        await Assert.That(plot.GetInteractiveHandle(pointer.X + Size, pointer.Y)).IsNull();
    }

    /// <summary>Checks the edges of an area are the search radius away from the pointer.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="view">The view.</param>
    /// <param name="area">The area.</param>
    /// <returns>Whether every edge is.</returns>
    private static bool Reaches(Plot plot, View view, CoordinateRect area)
    {
        var first = plot.GetPixel(new(area.Left, area.Bottom));
        var second = plot.GetPixel(new(area.Right, area.Top));
        var start = new Pixel(Math.Min(first.X, second.X), Math.Min(first.Y, second.Y));
        var end = new Pixel(Math.Max(first.X, second.X), Math.Max(first.Y, second.Y));
        return IsClose(start, new(view.Pointer.X - view.Radius, view.Pointer.Y - view.Radius))
            && IsClose(end, new(view.Pointer.X + view.Radius, view.Pointer.Y + view.Radius));
    }

    /// <summary>Checks two pixels are in the same place, apart from rounding.</summary>
    /// <param name="actual">The first pixel.</param>
    /// <param name="expected">The second pixel.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsClose(Pixel actual, Pixel expected) =>
        Math.Abs(actual.X - expected.X) < Tolerance && Math.Abs(actual.Y - expected.Y) < Tolerance;

    /// <summary>A plot and the pointer over it.</summary>
    /// <param name="Left">The value at the left.</param>
    /// <param name="Bottom">The value at the bottom.</param>
    /// <param name="Width">The distance to the value at the right, which is negative on a reversed axis.</param>
    /// <param name="Height">The distance to the value at the top, which is negative on a reversed axis.</param>
    /// <param name="Scale">The scale of the plot.</param>
    /// <param name="Pointer">The pixel under the pointer.</param>
    /// <param name="Radius">The search radius, in pixels.</param>
    private sealed record View(int Left, int Bottom, int Width, int Height, int Scale, Pixel Pointer, int Radius)
    {
        /// <summary>Draws a plot with this view.</summary>
        /// <returns>The plot.</returns>
        internal Plot Open()
        {
            var plot = new Plot { ScaleFactor = Scale };
            plot.Axes.SetLimits(Left, Left + Width, Bottom, Bottom + Height);
            plot.DrawLayout(Size, Size);
            return plot;
        }
    }
}
