// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks wrapped plottables can be found under the mouse and dragged.</summary>
public sealed class PlottableDecoratorTests
{
    /// <summary>The side of a drawing.</summary>
    private const int Size = 200;

    /// <summary>The size of a marker.</summary>
    private const int MarkerSize = 20;

    /// <summary>A distance that reaches a marker's edge from outside.</summary>
    private const int Reach = 15;

    /// <summary>The distance of a drag.</summary>
    private const int Distance = 3;

    /// <summary>A plot scale that is not the usual one.</summary>
    private const double Scale = 2;

    /// <summary>Values for plottables that need a list.</summary>
    private static readonly double[] _values = [0, 1];

    /// <summary>Checks a marker is hit on it and near it, and not far from it, at more than one scale.</summary>
    /// <param name="scale">The plot's scale.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(Scale)]
    public async Task IsHit_FindsDrawnPixels(double scale)
    {
        using var plot = new Plot { ScaleFactor = scale };
        HittablePlottableDecorator decorator = new(new Marker { X = 0, Y = 0, Shape = MarkerShape.FilledCircle, Size = MarkerSize, Color = Colors.Red });
        await Assert.That(decorator.IsHit(Pixel.Zero, MarkerSize)).IsFalse();
        plot.PlottableList.Add(decorator);
        plot.Axes.SetLimits(-1, 1, -1, 1);
        plot.RenderInMemory(Size, Size);
        var center = decorator.Axes.GetPixel(Coordinates.Origin) * (float)scale;
        var outside = center.MovedRight(((float)scale * MarkerSize / (float)Scale) + Reach - 1);

        await Assert.That(decorator.IsHit(center, 1)).IsTrue();
        await Assert.That(decorator.IsHit(outside, Reach)).IsTrue();
        await Assert.That(decorator.IsHit(outside, Distance)).IsFalse();
        await Assert.That(decorator.IsHit(center, 0)).IsFalse();
        await Assert.That(decorator.IsHit(new(-Size, -Size), 1)).IsFalse();
        decorator.IsVisible = false;
        await Assert.That(decorator.IsHit(center, 1)).IsFalse();
        decorator.IsVisible = true;
        decorator.Dispose();
        await Assert.That(decorator.IsHit(center, 1)).IsFalse();
        plot.RenderInMemory(Size, Size);
        await Assert.That(decorator.IsHit(center, 1)).IsFalse();
        await Assert.That(decorator.GetAxisLimits()).IsEqualTo(decorator.Source.GetAxisLimits());
        await Assert.That(decorator.LegendItems).IsNotNull();
    }

    /// <summary>Checks a drag moves every kind of plottable by the distance the mouse moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drags_MoveByTheMouseDistance()
    {
        using var plot = new Plot();
        using Image image = new(1, 1);
        IPlottable[] plottables =
        [
            plot.Add.Signal(_values),
            plot.Add.SignalXY(_values, _values),
            plot.Add.Scatter(_values, _values),
            plot.Add.DataLogger(),
            plot.Add.DataStreamer(1),
            plot.Add.Arrow(0, 0, 1, 1),
            plot.Add.Ellipse(0, 0, 1, 1),
            plot.Add.ImageMarker(Coordinates.Origin, image),
            plot.Add.Marker(0, 0),
            plot.Add.Text("text", 0, 0),
        ];
        ((DataLogger)plottables[Distance]).Add(0, 0);
        foreach (var plottable in plottables)
        {
            using DraggablePlottableDecorator decorator = new(plottable);
            var before = plottable.GetAxisLimits();
            decorator.StartDrag(new(1, 1));
            decorator.DragTo(new(0, 0));
            decorator.DragTo(new(1 + Distance, 1 - Distance));
            var after = plottable.GetAxisLimits();

            await Assert.That(after).IsEqualTo(before.WithPan(Distance, -Distance)).Because(plottable.ToString()!);
            decorator.StartDrag(Coordinates.Origin);
            decorator.DragTo(new(-Distance, Distance));
            await Assert.That(plottable.GetAxisLimits()).IsEqualTo(before);
        }

        await Assert.That(() => new DraggablePlottableDecorator(plot.Add.HorizontalLine(0))).Throws<ArgumentOutOfRangeException>();
    }
}
