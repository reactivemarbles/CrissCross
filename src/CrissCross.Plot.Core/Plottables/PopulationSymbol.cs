// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.Plot.Plottables;

/// <summary>Renders summary statistics and sampled population values.</summary>
/// <param name="population">The population represented by the symbol.</param>
[System.Diagnostics.DebuggerDisplay("PopulationSymbol: {Population}")]
public class PopulationSymbol(Population population) : IPlottable
{
    /// <summary>The random position of each marker, as a fraction of the space for markers.</summary>
    private readonly List<double> _randomFractions = [];

    /// <summary>The label style used to hide labels on the summary bar.</summary>
    private readonly LabelStyle _emptyLabel = new() { IsVisible = false };

    /// <summary>The deterministic random-number generator used to place markers.</summary>
    private readonly RandomDataGenerator _rand = new(0);

    /// <summary>Gets or sets the fraction of their side of the symbol that the individual markers take.</summary>
    public double MarkerWidthFraction { get; set; } = 0.8;

    /// <summary>Gets or sets the fraction of their side of the symbol that the bar and box take.</summary>
    public double BarWidthFraction { get; set; } = 0.9;

    /// <summary>Gets the population represented by this symbol.</summary>
    public Population Population { get; } = population;

    /// <summary>Gets or sets whether this symbol is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position and render this symbol.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend items for this symbol.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.None;

    /// <summary>Gets or sets the horizontal center of this symbol.</summary>
    public double X { get; set; }

    /// <summary>Gets or sets the total width of this symbol.</summary>
    public double Width { get; set; } = 0.8;

    /// <summary>Gets or sets the horizontal alignment of the population markers.</summary>
    public HorizontalAlignment MarkerAlignment { get; set; } = HorizontalAlignment.Left;

    /// <summary>Gets or sets the horizontal alignment of the summary bar.</summary>
    public HorizontalAlignment BarAlignment { get; set; } = HorizontalAlignment.Right;

    /// <summary>Gets or sets the horizontal alignment of the box using the bar alignment.</summary>
    public HorizontalAlignment BoxAlignment { get => BarAlignment; set => BarAlignment = value; }

    /// <summary>Gets or sets the summary bar.</summary>
    public Bar Bar { get; set; } = new() { IsVisible = true };

    /// <summary>Gets or sets the summary box.</summary>
    public Box Box { get; set; } = new() { IsVisible = false };

    /// <summary>Gets or sets the marker style for individual population values.</summary>
    public Marker Marker { get; set; } = new() { Size = Constants.DefaultMarkerSize, Shape = MarkerShape.OpenCircle };

    /// <summary>Gets or sets the function that configures the summary box values.</summary>
    public Func<Box, Population, Population> BoxValueConfig { get; set; } = BoxValueConfigurator_MedianQuantileExtrema;

    /// <summary>Configures a box using the mean, standard error, and standard deviation.</summary>
    /// <param name="box">The box to populate.</param>
    /// <param name="pop">The source population.</param>
    /// <returns>The input population.</returns>
    public static Population BoxValueConfigurator_MeanStdErrStDev(Box box, Population pop)
    {
        box.BoxMiddle = pop.Mean;
        box.BoxMin = pop.Mean - pop.StandardError;
        box.BoxMax = pop.Mean + pop.StandardError;
        box.WhiskerMin = pop.Mean - pop.StandardDeviation;
        box.WhiskerMax = pop.Mean + pop.StandardDeviation;
        return pop;
    }

    /// <summary>Configures a box using the median, quartiles, and extrema.</summary>
    /// <param name="box">The box to populate.</param>
    /// <param name="pop">The source population.</param>
    /// <returns>The input population.</returns>
    public static Population BoxValueConfigurator_MedianQuantileExtrema(Box box, Population pop)
    {
        box.BoxMiddle = pop.Median;
        box.BoxMin = pop.GetPercentile(Constants.LowerQuartilePercentile);
        box.BoxMax = pop.GetPercentile(Constants.UpperQuartilePercentile);
        box.WhiskerMin = pop.Min;
        box.WhiskerMax = pop.Max;
        return pop;
    }

    /// <summary>Gets the axis limits occupied by this symbol.</summary>
    /// <returns>The axis limits of the symbol.</returns>
    public AxisLimits GetAxisLimits() => new(GetRect());

    /// <summary>Renders this population symbol.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        RenderBar(rp);
        RenderBox(rp);
        RenderMarkers(rp);
    }

    /// <summary>Gets the full coordinate rectangle occupied by this symbol.</summary>
    /// <returns>The coordinate rectangle of the symbol.</returns>
    private CoordinateRect GetRect()
    {
        var left = X - (Width / Constants.HalfWidthDivisor);
        var right = X + (Width / Constants.HalfWidthDivisor);
        var minimum = Population.Min;
        var maximum = Population.Max;
        if (Bar.IsVisible)
        {
            minimum = Math.Min(Bar.ValueBase, minimum);
            maximum = Math.Max(Bar.ValueBase, maximum);
        }

        return new(left, right, minimum, maximum);
    }

    /// <summary>Gets the part of this symbol's width for one of its items.</summary>
    /// <param name="alignment">The side of the symbol that the item is on.</param>
    /// <param name="fraction">The fraction of that side that the item takes.</param>
    /// <returns>The horizontal range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The alignment is not supported.</exception>
    private CoordinateRange GetItemRange(HorizontalAlignment alignment, double fraction)
    {
        var rect = GetRect();
        (double left, double right) = alignment switch
        {
            HorizontalAlignment.Left => (rect.Left, rect.HorizontalCenter),
            HorizontalAlignment.Center => (rect.Left, rect.Right),
            HorizontalAlignment.Right => (rect.HorizontalCenter, rect.Right),
            _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, "The alignment is not supported."),
        };

        var padding = (right - left) * (1 - fraction) / Constants.HalfWidthDivisor;
        return new(left + padding, right - padding);
    }

    /// <summary>Renders the individual population markers.</summary>
    /// <param name="rp">The render context.</param>
    private void RenderMarkers(RenderPack rp)
    {
        if (!Marker.IsVisible)
        {
            return;
        }

        var range = GetItemRange(MarkerAlignment, MarkerWidthFraction);
        if (_randomFractions.Count < Population.Count)
        {
            _randomFractions.AddRange(_rand.RandomSample(Population.Count - _randomFractions.Count));
        }

        for (int i = 0; i < Population.Count; i++)
        {
            Coordinates location = new(range.Min + (range.Span * _randomFractions[i]), Population.Values[i]);
            var pixel = Axes.GetPixel(location);
            Drawing.DrawMarker(rp.Canvas, rp.Paint, pixel, Marker.MarkerStyle);
        }
    }

    /// <summary>Renders the population summary bar.</summary>
    /// <param name="rp">The render context.</param>
    private void RenderBar(RenderPack rp)
    {
        if (!Bar.IsVisible)
        {
            return;
        }

        var range = GetItemRange(BarAlignment, BarWidthFraction);
        Bar.Position = range.Center;
        Bar.Size = range.Span;
        Bar.Value = Population.Mean;
        Bar.Error = Population.StandardError;
        Bar.Render(rp, Axes, _emptyLabel);
    }

    /// <summary>Renders the population summary box.</summary>
    /// <param name="rp">The render context.</param>
    private void RenderBox(RenderPack rp)
    {
        if (!Box.IsVisible)
        {
            return;
        }

        var range = GetItemRange(BarAlignment, BarWidthFraction);
        Box.Position = range.Center;
        Box.Width = range.Span;
        _ = BoxValueConfig.Invoke(Box, Population);
        Box.Render(rp, Axes);
    }

    /// <summary>Contains constants used by population symbols.</summary>
    internal static class Constants
    {
        /// <summary>The default marker size.</summary>
        internal const float DefaultMarkerSize = 10;

        /// <summary>The divisor used to compute half-widths and padding.</summary>
        internal const double HalfWidthDivisor = 2;

        /// <summary>The lower quartile percentile.</summary>
        internal const double LowerQuartilePercentile = 25;

        /// <summary>The upper quartile percentile.</summary>
        internal const double UpperQuartilePercentile = 75;
    }
}
