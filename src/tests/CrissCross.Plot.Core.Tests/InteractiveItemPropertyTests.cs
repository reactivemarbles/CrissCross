// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Drags every part of every interactive item to random places.</summary>
public sealed class InteractiveItemPropertyTests
{
    /// <summary>The start of each item on both axes.</summary>
    private const double Low = 2;

    /// <summary>The middle of each item.</summary>
    private const double Middle = 5;

    /// <summary>The end of each item on the horizontal axis.</summary>
    private const double High = 8;

    /// <summary>The end of each item on the vertical axis. It differs from the horizontal one, so that mixing them up shows.</summary>
    private const double Top = 6;

    /// <summary>The middle of each item between its start and top.</summary>
    private const double Center = 4;

    /// <summary>Half of the width of the rectangle.</summary>
    private const double HalfWidth = 3;

    /// <summary>A position that no item reaches.</summary>
    private const double Outside = 100;

    /// <summary>How far the pointer reaches in each direction.</summary>
    private const double Reach = 0.1;

    /// <summary>The largest position to drag to.</summary>
    private const int MaximumPosition = 50;

    /// <summary>The size of the area that trend lines are drawn in.</summary>
    private const int AreaSize = 100;

    /// <summary>How far outside the area a trend line's points can be.</summary>
    private const int AreaMargin = 20;

    /// <summary>The largest rounding error allowed in a pixel position.</summary>
    private const double Tolerance = 0.01;

    /// <summary>The least depth of the middle of a line that crosses the area. Points are whole numbers, so none is shallower.</summary>
    private const double MinimumDepth = 0.001;

    /// <summary>Adds a level line segment.</summary>
    private static readonly Func<Plot, IPlottable> _addHorizontalSegment = static plot => plot.Add.InteractiveHorizontalLineSegment(Low, High, Middle);

    /// <summary>Adds an upright line segment.</summary>
    private static readonly Func<Plot, IPlottable> _addVerticalSegment = static plot => plot.Add.InteractiveVerticalLineSegment(Middle, Low, High);

    /// <summary>Adds a span along the horizontal axis.</summary>
    private static readonly Func<Plot, IPlottable> _addHorizontalSpan = static plot => plot.Add.InteractiveHorizontalSpan(Low, High);

    /// <summary>Adds a span along the vertical axis.</summary>
    private static readonly Func<Plot, IPlottable> _addVerticalSpan = static plot => plot.Add.InteractiveVerticalSpan(Low, High);

    /// <summary>Adds a sloping line segment.</summary>
    private static readonly Func<Plot, IPlottable> _addLineSegment = static plot => plot.Add.InteractiveLineSegment(new(Low, Low, High, Top));

    /// <summary>Adds a rectangle.</summary>
    private static readonly Func<Plot, IPlottable> _addRectangle = static plot => plot.Add.InteractiveRectangle(new(Low, High, Low, Top));

    /// <summary>Adds a sloping trend line.</summary>
    private static readonly Func<Plot, IPlottable> _addTrendLine = static plot => plot.Add.InteractiveTrendLine(new(Low, Low, High, Top));

    /// <summary>Every part that can be dragged, with the limits its item has afterwards.</summary>
    private static readonly Dictionary<string, Grab> _grabs = new(StringComparer.Ordinal)
    {
        ["Horizontal line"] = new(static plot => plot.Add.InteractiveHorizontalLine(Middle), new(Outside, Middle), static to => AxisLimits.VerticalOnly(to.Y, to.Y)),
        ["Vertical line"] = new(static plot => plot.Add.InteractiveVerticalLine(Middle), new(Middle, Outside), static to => AxisLimits.HorizontalOnly(to.X, to.X)),
        ["Marker"] = new(static plot => plot.Add.InteractiveMarker(new(Middle, Middle)), new(Middle, Middle), static to => Box(to.X, to.X, to.Y, to.Y)),
        ["Horizontal segment start"] = new(_addHorizontalSegment, new(Low, Middle), static to => Box(to.X, High, Middle, Middle)),
        ["Horizontal segment end"] = new(_addHorizontalSegment, new(High, Middle), static to => Box(Low, to.X, Middle, Middle)),
        ["Horizontal segment body"] = new(_addHorizontalSegment, new(Center, Middle), static to => Box(Low, High, to.Y, to.Y)),
        ["Vertical segment start"] = new(_addVerticalSegment, new(Middle, Low), static to => Box(Middle, Middle, to.Y, High)),
        ["Vertical segment end"] = new(_addVerticalSegment, new(Middle, High), static to => Box(Middle, Middle, Low, to.Y)),
        ["Vertical segment body"] = new(_addVerticalSegment, new(Middle, Center), static to => Box(to.X, to.X, Low, High)),
        ["Horizontal span start"] = new(_addHorizontalSpan, new(Low, Outside), static to => AxisLimits.HorizontalOnly(Math.Min(to.X, High), Math.Max(to.X, High))),
        ["Horizontal span end"] = new(_addHorizontalSpan, new(High, Outside), static to => AxisLimits.HorizontalOnly(Math.Min(Low, to.X), Math.Max(Low, to.X))),
        ["Horizontal span body"] = new(_addHorizontalSpan, new(Center, Outside), static to => AxisLimits.HorizontalOnly(to.X - HalfWidth, to.X + HalfWidth)),
        ["Vertical span start"] = new(_addVerticalSpan, new(Outside, Low), static to => AxisLimits.VerticalOnly(Math.Min(to.Y, High), Math.Max(to.Y, High))),
        ["Vertical span end"] = new(_addVerticalSpan, new(Outside, High), static to => AxisLimits.VerticalOnly(Math.Min(Low, to.Y), Math.Max(Low, to.Y))),
        ["Vertical span body"] = new(_addVerticalSpan, new(Outside, Center), static to => AxisLimits.VerticalOnly(to.Y - HalfWidth, to.Y + HalfWidth)),
        ["Line segment start"] = new(_addLineSegment, new(Low, Low), static to => Box(to.X, High, to.Y, Top)),
        ["Line segment end"] = new(_addLineSegment, new(High, Top), static to => Box(Low, to.X, Low, to.Y)),
        ["Rectangle left"] = new(_addRectangle, new(Low, Center), static to => Box(to.X, High, Low, Top)),
        ["Rectangle right"] = new(_addRectangle, new(High, Center), static to => Box(Low, to.X, Low, Top)),
        ["Rectangle top"] = new(_addRectangle, new(Middle, Top), static to => Box(Low, High, Low, to.Y)),
        ["Rectangle bottom"] = new(_addRectangle, new(Middle, Low), static to => Box(Low, High, to.Y, Top)),
        ["Rectangle body"] = new(_addRectangle, new(Middle, Center), static to => Box(to.X - HalfWidth, to.X + HalfWidth, to.Y - Low, to.Y + Low)),
        ["Trend line start"] = new(_addTrendLine, new(Low, Low), static to => Box(to.X, High, to.Y, Top)),
        ["Trend line end"] = new(_addTrendLine, new(High, Top), static to => Box(Low, to.X, Low, to.Y)),
        ["Trend line before its start"] = new(_addTrendLine, new(-1, 0), static to => Box(to.X, High, to.Y, Top)),
        ["Trend line past its end"] = new(_addTrendLine, new(High + HalfWidth, High), static to => Box(Low, to.X, Low, to.Y)),
        ["Flat trend line"] = new(static plot => plot.Add.InteractiveTrendLine(new(Low, Middle, High, Middle)), new(Outside, Middle), static to => Box(Low, to.X, Middle, to.Y)),
        ["Upright trend line"] = new(static plot => plot.Add.InteractiveTrendLine(new(Middle, Low, Middle, High)), new(Middle, Outside), static to => Box(Middle, to.X, Low, to.Y)),
    };

    /// <summary>Gets the name of each part.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetNames() => [.. _grabs.Keys];

    /// <summary>Checks a dragged part follows the pointer, and the rest of the item stays where it was.</summary>
    /// <param name="name">The part.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetNames))]
    public async Task DraggedPart_FollowsThePointer(string name)
    {
        var grab = _grabs[name];
        var positions = Gen.Int[-MaximumPosition, MaximumPosition];
        var checks = PropertyCheck.Holds(Gen.Select(positions, positions), target =>
        {
            using var plot = new Plot();
            var item = grab.Add(plot);
            var interactive = (IHasInteractiveHandles)item;
            var to = new Coordinates(target.Item1, target.Item2);
            if (interactive.GetHandle(Around(grab.At)) is not { } handle)
            {
                return false;
            }

            interactive.PressHandle(handle);
            interactive.MoveHandle(handle, to);
            interactive.ReleaseHandle(handle);
            return IsSame(item.GetAxisLimits(), grab.GetExpected(to));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a part cannot be grabbed while its item is hidden, or from far away.</summary>
    /// <param name="name">The part.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetNames))]
    public async Task Part_IsOnlyGrabbedWhereItShows(string name)
    {
        var grab = _grabs[name];
        using var plot = new Plot();
        var item = grab.Add(plot);
        var interactive = (IHasInteractiveHandles)item;

        await Assert.That(interactive.GetHandle(Around(new(-Outside, Outside)))).IsNull();

        item.IsVisible = false;
        await Assert.That(interactive.GetHandle(Around(grab.At))).IsNull();
    }

    /// <summary>Checks a trend line that crosses the plot is drawn from edge to edge, corners included.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrendLine_ReachesBothEdges()
    {
        var anywhere = Gen.Int[-AreaMargin, AreaSize + AreaMargin];
        var positions = Gen.OneOf(anywhere, Gen.OneOf(0, AreaSize));
        var inputs = Gen.Select(positions, positions, anywhere, anywhere).Where(static line => line.Item1 != line.Item3 || line.Item2 != line.Item4);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (x1, y1, x2, y2) = input;
            var drawn = InteractiveTrendLine.GeometryHelpers.ExtendLineToEdges(new(x1, y1, x2, y2), new(0, AreaSize, AreaSize, 0));
            double[] sides = [GetSide(0, 0), GetSide(0, AreaSize), GetSide(AreaSize, 0), GetSide(AreaSize, AreaSize)];
            Array.Sort(sides);
            var length = Math.Sqrt(((x2 - x1) * (x2 - x1)) + ((y2 - y1) * (y2 - y1)));
            var staysOnLine = Math.Abs(GetSide(drawn.X1, drawn.Y1)) / length < Tolerance && Math.Abs(GetSide(drawn.X2, drawn.Y2)) / length < Tolerance;
            var crosses = sides[0] < 0 && sides[^1] > 0;
            return staysOnLine && (!crosses || Spans(drawn));

            double GetSide(double x, double y) => ((x2 - x1) * (y - y1)) - ((y2 - y1) * (x - x1));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line runs through the area from one edge to another.</summary>
    /// <param name="line">The line.</param>
    /// <returns>Whether both ends are on an edge and the middle is inside.</returns>
    private static bool Spans(PixelLine line) =>
        Math.Abs(GetDepth(line.X1, line.Y1)) < Tolerance
        && Math.Abs(GetDepth(line.X2, line.Y2)) < Tolerance
        && GetDepth(double.Lerp(line.X1, line.X2, HalfWidth / Top), double.Lerp(line.Y1, line.Y2, HalfWidth / Top)) > MinimumDepth;

    /// <summary>Measures how far a position is inside the area.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <returns>The distance to the nearest edge, which is negative outside.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double GetDepth(double x, double y) => Math.Min(Math.Min(x, AreaSize - x), Math.Min(y, AreaSize - y));

    /// <summary>Makes the area that the pointer reaches.</summary>
    /// <param name="point">The position of the pointer.</param>
    /// <returns>The area.</returns>
    private static CoordinateRect Around(Coordinates point) => new(point.X - Reach, point.X + Reach, point.Y - Reach, point.Y + Reach);

    /// <summary>Makes limits from two pairs of edges in either order.</summary>
    /// <param name="x1">One horizontal edge.</param>
    /// <param name="x2">The other horizontal edge.</param>
    /// <param name="y1">One vertical edge.</param>
    /// <param name="y2">The other vertical edge.</param>
    /// <returns>The limits.</returns>
    private static AxisLimits Box(double x1, double x2, double y1, double y2) => new(Math.Min(x1, x2), Math.Max(x1, x2), Math.Min(y1, y2), Math.Max(y1, y2));

    /// <summary>Compares limits, where an axis can have none.</summary>
    /// <param name="actual">The first limits.</param>
    /// <param name="expected">The second limits.</param>
    /// <returns>Whether they are the same.</returns>
    private static bool IsSame(in AxisLimits actual, in AxisLimits expected) =>
        Exactly.Same(actual.Left, expected.Left)
        && Exactly.Same(actual.Right, expected.Right)
        && Exactly.Same(actual.Bottom, expected.Bottom)
        && Exactly.Same(actual.Top, expected.Top);

    /// <summary>A part of an item that can be dragged.</summary>
    /// <param name="Add">Adds the item.</param>
    /// <param name="At">Where to grab it.</param>
    /// <param name="GetExpected">Gets the limits of the item after a drag.</param>
    private sealed record Grab(Func<Plot, IPlottable> Add, Coordinates At, Func<Coordinates, AxisLimits> GetExpected);
}
