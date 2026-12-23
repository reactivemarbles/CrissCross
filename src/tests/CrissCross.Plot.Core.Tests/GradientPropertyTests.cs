// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Panels;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks gradients show the right color at each axis position, and color bars take the room they need.</summary>
public sealed class GradientPropertyTests
{
    /// <summary>The largest axis value.</summary>
    private const int Maximum = 20;

    /// <summary>The most colors in a gradient.</summary>
    private const int MaximumColors = 5;

    /// <summary>The side of a drawing.</summary>
    private const int Size = 200;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-4;

    /// <summary>The width of a color bar that is not the usual one.</summary>
    private const int WideBar = 50;

    /// <summary>Values that rise.</summary>
    private static readonly double[] _rising = [0, 1];

    /// <summary>Values that are all the same.</summary>
    private static readonly double[] _flat = [1, 1];

    /// <summary>Makes a view, half of them reversed, and the colors on an axis.</summary>
    private static readonly Gen<(int Start, int End, AxisGradientDirection Direction, (int Position, byte Shade)[] Stops)> _gradients =
        from start in Gen.Int[-Maximum, Maximum]
        from length in Gen.Int[1, Maximum]
        from reversed in Gen.Bool
        from direction in Gen.Enum<AxisGradientDirection>()
        from stops in Gen.Select(Gen.Int[-Maximum, Maximum + Maximum], Gen.Byte).Array[0, MaximumColors]
        select reversed ? (start + length, start, direction, stops) : (start, start + length, direction, stops);

    /// <summary>Checks a stop that rounding puts almost on the edge of the view does not give two stops at one place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StopAlmostAtTheEdge_IsMergedWithIt()
    {
        const int start = -16;
        const int end = -1;
        const byte shade = 214;
        var gradient = Create(start, end, AxisGradientDirection.Horizontal, [(end, shade)]);

        await Assert.That(gradient.ColorPositions.Length).IsEqualTo(gradient.Colors.Length);
        await Assert.That(gradient.ColorPositions.SequenceEqual([0F, 1F])).IsTrue();
    }

    /// <summary>Checks the stops of a gradient run in order across the screen, and each one has the color for its axis position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisGradients_GiveEachPositionItsColor()
    {
        var checks = PropertyCheck.Holds(_gradients, static input =>
        {
            var gradient = Create(input.Start, input.End, input.Direction, input.Stops);
            for (int i = 0; i < gradient.Colors.Length; i++)
            {
                var position = input.Start + (gradient.ColorPositions[i] * (input.End - input.Start));
                if ((i > 0 && gradient.ColorPositions[i] <= gradient.ColorPositions[i - 1])
                    || !IsShadeAt(gradient.Colors[i], position, input.Stops))
                {
                    return false;
                }
            }

            return Exactly.Same(gradient.ColorPositions[0], 0) && Exactly.Same(gradient.ColorPositions[^1], 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => Create(0, 1, (AxisGradientDirection)Maximum, [])).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a fill under flat data can be drawn with a gradient, which then has only one color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlatData_CanHaveAGradient()
    {
        using var plot = new Plot();
        var scatter = plot.Add.Scatter(_rising, _flat);
        scatter.FillY = true;
        scatter.AxisGradientDirection = AxisGradientDirection.Vertical;
        scatter.ColorPositions.Add(new(Colors.Red, 0));
        plot.RenderInMemory();

        await Assert.That(plot.LastRender.Count).IsGreaterThan(0);
    }

    /// <summary>Checks every kind of gradient can be made with its own colors, with one color and with none.</summary>
    /// <param name="type">The kind of gradient.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(GradientType.Linear)]
    [Arguments(GradientType.Radial)]
    [Arguments(GradientType.Sweep)]
    [Arguments(GradientType.TwoPointConical)]
    public async Task EveryKind_MakesAShader(GradientType type)
    {
        Color[][] lists = [[], [Colors.Red], [Colors.Red, Colors.Blue, Colors.Green]];
        foreach (var colors in lists)
        {
            Gradient gradient = new(type) { Colors = colors, ColorPositions = [0, 1] };
            using var shader = gradient.GetShader(Colors.White, Colors.Black, new(0, Size, Size, 0));
            await Assert.That(shader).IsNotNull();
        }
    }

    /// <summary>Checks a color bar takes room on its own side of the drawing, and none when it is hidden.</summary>
    /// <param name="edge">The side.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Edge.Left)]
    [Arguments(Edge.Right)]
    [Arguments(Edge.Bottom)]
    [Arguments(Edge.Top)]
    public async Task ColorBars_TakeRoomOnTheirSide(Edge edge)
    {
        using var plot = new Plot();
        var heatmap = plot.Add.Heatmap(new RectangularGrid<double>([[0, 1], [Maximum, Maximum]]));
        plot.RenderInMemory(Size, Size);
        var before = plot.LastRender.DataRect;
        var bar = plot.Add.ColorBar(heatmap, edge);
        bar.Label = "scale";
        bar.Width = WideBar;
        plot.RenderInMemory(Size, Size);
        var after = plot.LastRender.DataRect;
        using var paint = Paint.NewDisposablePaint();
        var room = bar.Measure(paint);
        var area = bar.GetPanelRect(after, room, 0, paint);

        await Assert.That(bar.LabelStyle.Text).IsEqualTo(bar.Label);
        await Assert.That(room).IsGreaterThan(WideBar);
        await Assert.That(edge.IsVertical() ? before.Width - after.Width : before.Height - after.Height).IsGreaterThanOrEqualTo(WideBar);
        await Assert.That(area.Intersect(after).HasArea).IsFalse();
        await Assert.That(Exactly.Same(bar.Axis.Max, Maximum)).IsTrue();
        bar.IsVisible = false;
        plot.RenderInMemory(Size, Size);
        await Assert.That(bar.Measure(paint)).IsEqualTo(0);
        await Assert.That(plot.LastRender.DataRect).IsEqualTo(before);
        bar.Edge = (Edge)Maximum;
        await Assert.That(() => bar.GetPanelRect(after, room, 0, paint)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => new ColorBar(heatmap, bar.Edge)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Makes a gradient for a view.</summary>
    /// <param name="start">The value at the start of both axes.</param>
    /// <param name="end">The value at the end of both axes.</param>
    /// <param name="direction">The direction of the gradient.</param>
    /// <param name="stops">The shade at each axis position.</param>
    /// <returns>The gradient.</returns>
    private static Gradient Create(int start, int end, AxisGradientDirection direction, (int Position, byte Shade)[] stops)
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(start, end, start, end);
        using var bitmap = new SKBitmap(1, 1);
        using var canvas = new SKCanvas(bitmap);
        using var pack = new RenderPack(plot, new(0, Size, Size, 0), canvas);
        pack.CalculateLayout();
        AxisLimits data = new(0, 0, Math.Min(start, end), Math.Max(start, end));
        List<AxisGradientColorPosition> colors = new(Array.ConvertAll(stops, static stop => new AxisGradientColorPosition(Color.Gray(stop.Shade), stop.Position)));
        return Gradient.FromAxisLimits(pack, data, direction, new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = pack.DataRect }, colors);
    }

    /// <summary>Checks a color is what the stops give at an axis position, found by looking at the nearest stop on each side.</summary>
    /// <param name="color">The color.</param>
    /// <param name="position">The axis position.</param>
    /// <param name="stops">The stops, in any order.</param>
    /// <returns>Whether the color is right. Two stops may share a position, and either is then right.</returns>
    private static bool IsShadeAt(Color color, double position, (int Position, byte Shade)[] stops)
    {
        if (stops.Length == 0)
        {
            return color == Colors.Black;
        }

        var below = Array.FindAll(stops, stop => stop.Position <= position + Tolerance);
        var above = Array.FindAll(stops, stop => stop.Position >= position - Tolerance);
        var lowest = below.Length == 0 ? Nearest(above, position) : Nearest(below, position);
        var highest = above.Length == 0 ? Nearest(below, position) : Nearest(above, position);
        foreach (var first in lowest)
        {
            foreach (var second in highest)
            {
                double distance = second.Position - first.Position;
                var fraction = distance > 0 ? (position - first.Position) / distance : 0;
                if (Math.Abs(first.Shade + ((second.Shade - first.Shade) * fraction) - color.R) <= 1 + Tolerance)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Finds every stop that is nearest to a position.</summary>
    /// <param name="stops">The stops.</param>
    /// <param name="position">The position.</param>
    /// <returns>The nearest stops, which all have the same position.</returns>
    private static (int Position, byte Shade)[] Nearest((int Position, byte Shade)[] stops, double position)
    {
        var distance = double.PositiveInfinity;
        foreach (var stop in stops)
        {
            distance = Math.Min(distance, Math.Abs(stop.Position - position));
        }

        return Array.FindAll(stops, stop => Math.Abs(stop.Position - position) <= distance + Tolerance);
    }
}
