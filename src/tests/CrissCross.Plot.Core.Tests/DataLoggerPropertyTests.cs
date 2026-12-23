// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisLimitManagers;
using CrissCross.Plot.Plottables;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a data logger keeps what is added to it, draws it and keeps it in view.</summary>
public sealed class DataLoggerPropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 200;

    /// <summary>The far end of the axes.</summary>
    private const int Far = 10;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Makes a range, which can be empty.</summary>
    private static readonly Gen<CoordinateRange> _ranges =
        Gen.Select(Gen.Int[-Far, Far], Gen.Int[0, Far], static (start, length) => new CoordinateRange(start, start + length));

    /// <summary>Checks the full view always holds the data, and is never much larger than it needs to be.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FullView_FitsTheData() =>
        await Assert.That(static () => Gen.Select(_ranges, _ranges).Sample(static (view, data) =>
        {
            var manager = new Full();
            var x = manager.GetRangeX(view, data);
            var y = manager.GetRangeY(view, data);
            return x == new CoordinateRange(data.Min, x.Max)
                && x.Max >= data.Max && x.Max <= data.Max + data.Span
                && y.Max >= data.Max && y.Max <= data.Max + data.Span
                && y.Min <= data.Min && y.Min >= data.Min - data.Span;
        })).ThrowsNothing();

    /// <summary>Checks a view that is close enough to the data stays still.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FullView_StaysStillWhileTheDataFits() =>
        await Assert.That(static () => Gen.Select(_ranges, Gen.Double.Unit, Gen.Double.Unit).Sample(static (data, below, above) =>
        {
            var view = new CoordinateRange(data.Min - (data.Span * below), data.Max + (data.Span * above));
            var manager = new Full();
            return manager.GetRangeY(view, data) == view && manager.GetRangeX(view, data) == new CoordinateRange(data.Min, view.Max);
        })).ThrowsNothing();

    /// <summary>Checks a sliding view keeps its width and holds the newest point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SlidingView_KeepsItsWidth() =>
        await Assert.That(static () => Gen.Select(_ranges, _ranges, Gen.Double.Unit, Gen.Int[1, Far]).Sample(static (view, data, padding, width) =>
        {
            var manager = new Slide { Width = width, PaddingFractionX = padding };
            var x = manager.GetRangeX(view, data);
            var y = manager.GetRangeY(view, data);
            return x.Contains(data.Max) && (x == view || Math.Abs(x.Span - width) < Tolerance) && y.Contains(data.Min) && y.Contains(data.Max);
        })).ThrowsNothing();

    /// <summary>Checks values are given positions one period apart, after the last one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_ArePlacedByThePeriod()
    {
        const double Period = 0.5;
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Period = Period;
        logger.Add([1D, 1D]);
        logger.Add(1, 1);
        logger.Add(1D);
        logger.Add([Far], [1D]);
        logger.Add([new Coordinates(Far, Far)]);

        await Assert.That(logger.Data.Coordinates.ConvertAll(static point => point.X)).IsEquivalentTo([0, Period, 1, 1 + Period, Far, Far]);
        logger.Clear();
        await Assert.That(logger.Data.Coordinates).IsEmpty();
        await Assert.That(logger.HasNewData).IsTrue();
    }

    /// <summary>Checks invalid values are refused with a message that names them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidValues_AreRefused()
    {
        var logger = new DataLogger();
        logger.Add(1, 1);
        double[] none = [];

        await Assert.That(() => logger.Add(0, 1)).Throws<ArgumentException>();
        await Assert.That(() => logger.Add(null!, none)).Throws<ArgumentException>();
        await Assert.That(() => logger.Add(none, null!)).Throws<ArgumentException>();
        await Assert.That((await Assert.That(() => logger.Add(none, [1])).Throws<ArgumentException>())!.Message).Contains("ys");
        await Assert.That((await Assert.That(() => logger.Add((Coordinates[])null!)).Throws<ArgumentException>())!.Message).Contains("coordinates");
        await Assert.That(logger.Data.Coordinates.Count).IsEqualTo(1);
    }

    /// <summary>Checks each view holds the newest point as data arrives, turned and reversed.</summary>
    /// <param name="isRotated">Whether positions run up the vertical axis.</param>
    /// <param name="isReversed">Whether both axes are reversed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Views_HoldTheNewestPoint([Matrix(true, false)] bool isRotated, [Matrix(true, false)] bool isReversed)
    {
        foreach (var setView in new Action<DataLogger>[] { static logger => logger.ViewFull(), static logger => logger.ViewJump(Far), static logger => logger.ViewSlide(Far) })
        {
            using var plot = new Plot();
            var logger = plot.Add.DataLogger();
            (logger.Rotated, logger.InvertX, logger.InvertY) = (isRotated, isReversed, isReversed);
            logger.Add(1D);
            setView(logger);
            for (var i = 0; i < Far * Far; i++)
            {
                logger.Add((double)i * i);
                plot.DrawLayout();
                var newest = logger.Data.Coordinates[^1];
                var limits = plot.Axes.GetLimits();
                await Assert.That(limits.Rect.XRange.Rectified().Contains(isRotated ? newest.Y : newest.X)).IsTrue();
                await Assert.That(limits.Rect.YRange.Rectified().Contains(isRotated ? newest.X : newest.Y)).IsTrue();
                await Assert.That(limits.Left > limits.Right).IsEqualTo(isReversed);
                await Assert.That(limits.Bottom > limits.Top).IsEqualTo(isReversed);
            }

            await Assert.That(logger.HasNewData).IsFalse();
        }
    }

    /// <summary>Checks a single point is in view and can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SinglePoint_IsInView()
    {
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Add(Far, Far);
        plot.DrawLayout();
        var pixel = plot.GetPixel(new(Far, Far));

        await Assert.That(plot.LastRender.DataRect.Contains(pixel)).IsTrue();
    }

    /// <summary>Checks steps turn at the corner that their style says.</summary>
    /// <param name="style">The way that points are joined.</param>
    /// <param name="x">The horizontal position of the corner.</param>
    /// <param name="y">The vertical position of the corner.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ConnectStyle.Straight, 5, 5)]
    [Arguments(ConnectStyle.StepHorizontal, 10, 0)]
    [Arguments(ConnectStyle.StepVertical, 0, 10)]
    public async Task Steps_TurnAtTheirCorner(ConnectStyle style, int x, int y)
    {
        const float Width = 6;
        const int Halfway = 5;
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Add([0D, Far], [0D, Far]);
        (logger.ConnectStyle, logger.Color, logger.LineWidth, logger.ManageAxisLimits) = (style, Colors.Red, Width, false);
        plot.HideGrid();
        plot.Axes.SetLimits(-1, Far + 1, -1, Far + 1);
        using var picture = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(picture);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        foreach (var corner in new Coordinates[] { new(Halfway, Halfway), new(Far, 0), new(0, Far) })
        {
            var pixel = plot.GetPixel(corner);
            await Assert.That(picture.GetPixel((int)pixel.X, (int)pixel.Y) == SKColors.Red).IsEqualTo(corner == new Coordinates(x, y));
        }
    }
}
