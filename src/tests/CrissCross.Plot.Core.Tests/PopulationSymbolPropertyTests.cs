// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the bar, box and markers of a population stay in their own part of its width.</summary>
public sealed class PopulationSymbolPropertyTests
{
    /// <summary>The largest position, width and value.</summary>
    private const int Maximum = 20;

    /// <summary>Halves a width.</summary>
    private const double Half = 0.5;

    /// <summary>The largest rounding error allowed, in coordinates.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>The largest rounding error allowed in pixels.</summary>
    private const float PixelTolerance = 0.01F;

    /// <summary>Makes a position, a width, and the part of the width that is used.</summary>
    private static readonly Gen<(int X, double Width, double Fraction, HorizontalAlignment Alignment)> _layouts =
        Gen.Select(Gen.Int[-Maximum, Maximum], Gen.Double[0.05, Maximum], Gen.Double[0.05, 1], Gen.Enum<HorizontalAlignment>());

    /// <summary>Checks the bar and box take their fraction of the space for their side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BarAndBox_FillTheirSpace() =>
        await Assert.That(static () => Gen.Select(_layouts, Gen.Double[0, Maximum].Array[1, Maximum]).Sample(static (layout, values) =>
        {
            using var plot = new Plot();
            var symbol = plot.Add.Population(values, layout.X);
            (symbol.Width, symbol.BarWidthFraction, symbol.BarAlignment, symbol.Box.IsVisible) = (layout.Width, layout.Fraction, layout.Alignment, true);
            plot.DrawLayout();
            var space = GetSpace(layout.X, layout.Width, layout.Alignment);
            return Math.Abs(symbol.Bar.Size - (space.Span * layout.Fraction)) < Tolerance
                && Math.Abs(symbol.Bar.Position - space.Center) < Tolerance
                && Math.Abs(symbol.Box.Width - symbol.Bar.Size) < Tolerance
                && Math.Abs(symbol.Box.Position - space.Center) < Tolerance
                && Math.Abs(symbol.Bar.Value - symbol.Population.Mean) < Tolerance;
        })).ThrowsNothing();

    /// <summary>Checks the markers stay in their space, and follow the symbol when it is moved, resized and aligned again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_FollowTheSymbol() =>
        await Assert.That(static () => Gen.Select(_layouts, _layouts, Gen.Double[0, Maximum].Array[1, Maximum]).Sample(static (before, after, values) =>
        {
            using var plot = new Plot();
            var symbol = plot.Add.Population(values);
            var recorder = new MarkerRecorder();
            symbol.Marker.MarkerStyle.CustomRenderer = recorder;
            foreach (var layout in new[] { before, after })
            {
                (symbol.X, symbol.Width, symbol.MarkerWidthFraction, symbol.MarkerAlignment) = (layout.X, layout.Width, layout.Fraction, layout.Alignment);
                recorder.Centers.Clear();
                plot.Axes.AutoScale();
                plot.DrawLayout();
                var space = GetSpace(layout.X, layout.Width, layout.Alignment);
                var reach = space.Span * layout.Fraction * Half;
                var (left, right) = (plot.GetPixel(new(space.Center - reach, 0)).X, plot.GetPixel(new(space.Center + reach, 0)).X);

                // A plot draws again when its limits change, so only the last drawing uses the final layout.
                var centers = recorder.Centers[^values.Length..];
                if (recorder.Centers.Count % values.Length != 0 || !centers.TrueForAll(center => center.X >= left - PixelTolerance && center.X <= right + PixelTolerance))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();

    /// <summary>Checks the box shows the chosen statistics.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Box_ShowsTheChosenStatistics()
    {
        var population = new Population([1, 0, Maximum]);
        var box = new Box();
        _ = PopulationSymbol.BoxValueConfigurator_MeanStdErrStDev(box, population);
        await Assert.That(box.BoxMiddle).IsEqualTo(population.Mean);
        await Assert.That(Math.Abs(box.BoxMax - box.BoxMin - (population.StandardError / Half))).IsLessThan(Tolerance);
        await Assert.That(box.WhiskerMin).IsEqualTo(population.Mean - population.StandardDeviation);
        await Assert.That(box.WhiskerMax).IsEqualTo(population.Mean + population.StandardDeviation);

        _ = PopulationSymbol.BoxValueConfigurator_MedianQuantileExtrema(box, population);
        await Assert.That(box.BoxMiddle).IsEqualTo(1D);
        await Assert.That(box.WhiskerMin).IsEqualTo(0D);
        await Assert.That(box.WhiskerMax).IsEqualTo((double)Maximum);
    }

    /// <summary>Checks unknown alignments are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownAlignment_IsRefused()
    {
        foreach (var change in new Action<PopulationSymbol>[] { static symbol => symbol.MarkerAlignment = (HorizontalAlignment)(-1), static symbol => symbol.BoxAlignment = (HorizontalAlignment)(-1) })
        {
            using var plot = new Plot();
            change(plot.Add.Population([1]));
            await Assert.That(() => plot.DrawLayout()).Throws<ArgumentOutOfRangeException>();
        }
    }

    /// <summary>Gets the space for one side of a symbol.</summary>
    /// <param name="x">The center of the symbol.</param>
    /// <param name="width">The width of the symbol.</param>
    /// <param name="alignment">The side.</param>
    /// <returns>The space.</returns>
    private static CoordinateRange GetSpace(double x, double width, HorizontalAlignment alignment) => new(
        alignment is HorizontalAlignment.Right ? x : x - (width * Half),
        alignment is HorizontalAlignment.Left ? x : x + (width * Half));

    /// <summary>Records where markers are drawn.</summary>
    private sealed class MarkerRecorder : IMarker
    {
        /// <summary>Gets the center of each marker.</summary>
        internal List<Pixel> Centers { get; } = [];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle) => Centers.Add(center);
    }
}
