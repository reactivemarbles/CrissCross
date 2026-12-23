// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Plottables;

/// <summary>Renders open-high-low-close data as financial bars.</summary>
/// <param name="data">The OHLC data source.</param>
[System.Diagnostics.DebuggerDisplay("OhlcPlot: {IsVisible}")]
public class OhlcPlot(IOHLCSource data) : IPlottable
{
    /// <summary>Gets or sets the fractional width of an OHLC symbol relative to its time span.</summary>
    public double SymbolWidth { get; set; } = Constants.DefaultSymbolWidth;

    /// <summary>Gets or sets whether this plot is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to render and measure this plot.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets or sets whether symbols use sequential integer x positions rather than their dates.</summary>
    public bool Sequential { get; set; }

    /// <summary>Gets the line style for rising OHLC values.</summary>
    public LineStyle RisingStyle { get; } = new() { Color = Color.FromHex("#089981"), Width = Constants.DefaultLineWidth };

    /// <summary>Gets the line style for falling OHLC values.</summary>
    public LineStyle FallingStyle { get; } = new() { Color = Color.FromHex("#f23645"), Width = Constants.DefaultLineWidth };

    /// <summary>Gets the legend items for this plot.</summary>
    public IEnumerable<LegendItem> LegendItems => [];

    /// <summary>Gets the axis limits occupied by the OHLC data.</summary>
    /// <returns>The axis limits of the data.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => data.GetItemLimits(Sequential);

    /// <summary>Renders the OHLC bars.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        using SKPathBuilder risingBuilder = new();
        using SKPathBuilder fallingBuilder = new();
        var ohlcs = data.GetOHLCs();
        for (int i = 0; i < ohlcs.Count; i++)
        {
            var ohlc = ohlcs[i];
            var path = (ohlc.Close >= ohlc.Open) ? risingBuilder : fallingBuilder;
            var top = Axes.GetPixelY(ohlc.High);
            var bottom = Axes.GetPixelY(ohlc.Low);
            var range = ohlc.GetItemRange(i, Sequential, SymbolWidth);
            var center = Axes.GetPixelX(range.Center);
            var left = Axes.GetPixelX(range.Value1);
            var right = Axes.GetPixelX(range.Value2);
            var open = Axes.GetPixelY(ohlc.Open);
            var close = Axes.GetPixelY(ohlc.Close);
            if (Math.Max(left, right) < rp.DataRect.Left || Math.Min(left, right) > rp.DataRect.Right)
            {
                continue;
            }

            path.MoveTo(center, top);
            path.LineTo(center, bottom);
            path.MoveTo(left, open);
            path.LineTo(center, open);
            path.MoveTo(center, close);
            path.LineTo(right, close);
        }

        using var risingPath = risingBuilder.Detach();
        using var fallingPath = fallingBuilder.Detach();
        Drawing.DrawPath(rp.Canvas, rp.Paint, risingPath, RisingStyle);
        Drawing.DrawPath(rp.Canvas, rp.Paint, fallingPath, FallingStyle);
    }

    /// <summary>Contains internal constants used when rendering OHLC bars.</summary>
    internal static class Constants
    {
        /// <summary>The default fractional width of an OHLC symbol.</summary>
        internal const double DefaultSymbolWidth = 0.8;

        /// <summary>The default line width of rising and falling bars.</summary>
        internal const float DefaultLineWidth = 2;
    }
}
