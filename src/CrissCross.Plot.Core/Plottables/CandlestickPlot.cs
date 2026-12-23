// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Plottables;

/// <summary>Plots OHLC data as candlestick symbols.</summary>
/// <param name="data">The OHLC data source.</param>
[System.Diagnostics.DebuggerDisplay("CandlestickPlot: {IsVisible}")]
public class CandlestickPlot(IOHLCSource data) : IPlottable
{
    /// <summary>The default candle line width in pixels.</summary>
    private const float DefaultLineWidth = 2;

    /// <summary>The tolerance for comparing candle positions in pixels.</summary>
    private const float PixelComparisonTolerance = 0.001F;

    /// <summary>Gets or sets the candle width as a fraction of its time span.</summary>
    public double SymbolWidth { get; set; } = .8;

    /// <summary>Gets or sets whether this plot is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to render and measure this plot.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the OHLC data source.</summary>
    public IOHLCSource Data { get; } = data;

    /// <summary>
    /// Gets or sets whether candle positions use sequential integer indices instead of the OHLC date and time.
    /// When enabled, positions ascend from zero without gaps.
    /// </summary>
    public bool Sequential { get; set; }

    /// <summary>Gets the line style for rising candles.</summary>
    public LineStyle RisingLineStyle { get; } = new() { Color = Color.FromHex("#089981"), Width = DefaultLineWidth, };

    /// <summary>Gets the line style for falling candles.</summary>
    public LineStyle FallingLineStyle { get; } = new() { Color = Color.FromHex("#f23645"), Width = DefaultLineWidth, };

    /// <summary>Gets the fill style for rising candles.</summary>
    public FillStyle RisingFillStyle { get; } = new() { Color = Color.FromHex("#089981"), };

    /// <summary>Gets the fill style for falling candles.</summary>
    public FillStyle FallingFillStyle { get; } = new() { Color = Color.FromHex("#f23645"), };

    /// <summary>Gets or sets the color used for rising candles.</summary>
    public Color RisingColor
    {
        get => RisingLineStyle.Color;
        set
        {
            RisingLineStyle.Color = value;
            RisingFillStyle.Color = value;
        }
    }

    /// <summary>Gets or sets the color used for falling candles.</summary>
    public Color FallingColor
    {
        get => FallingLineStyle.Color;
        set
        {
            FallingLineStyle.Color = value;
            FallingFillStyle.Color = value;
        }
    }

    /// <summary>Gets the legend items for this plot.</summary>
    public IEnumerable<LegendItem> LegendItems => [];

    /// <summary>Gets the axis limits occupied by the candle data.</summary>
    /// <returns>The axis limits containing the candle data.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => Data.GetItemLimits(Sequential);

    /// <summary>Gets the price range visible on the x-axis.</summary>
    /// <returns>The price range of the candles in view, or no limits when there are none.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetPriceRangeInView() => Data.GetPriceRange(new(Axes.XAxis.Min, Axes.XAxis.Max), Sequential);

    /// <summary>Gets the OHLC value nearest to the specified x-coordinate.</summary>
    /// <param name="x">The x-coordinate to inspect.</param>
    /// <returns>The matching index and OHLC value, or <see langword="null"/> when the coordinate is outside the data.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (int Index, OHLC Ohlc)? GetOhlcNearX(double x) => Data.GetNearestItem(x, Sequential);

    /// <summary>Renders the candle data.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        var ohlcs = Data.GetOHLCs();
        for (int i = 0; i < ohlcs.Count; i++)
        {
            RenderCandle(rp, ohlcs[i], i);
        }
    }

    /// <summary>Renders one OHLC candle when it intersects the visible plot area.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="ohlc">The OHLC candle to render.</param>
    /// <param name="index">The sequential index of the candle.</param>
    private void RenderCandle(RenderPack rp, OHLC ohlc, int index)
    {
        var isRising = ohlc.Close >= ohlc.Open;
        var lineStyle = isRising ? RisingLineStyle : FallingLineStyle;
        var fillStyle = isRising ? RisingFillStyle : FallingFillStyle;
        var top = Axes.GetPixelY(ohlc.High);
        var bottom = Axes.GetPixelY(ohlc.Low);

        var range = ohlc.GetItemRange(index, Sequential, SymbolWidth);
        PixelRangeX horizontalRange = new(Axes.GetPixelX(range.Value1), Axes.GetPixelX(range.Value2));
        if (horizontalRange.Right < rp.DataRect.Left || horizontalRange.Left > rp.DataRect.Right)
        {
            return;
        }

        var openY = Axes.GetPixelY(ohlc.Open);
        var closeY = Axes.GetPixelY(ohlc.Close);
        var center = Axes.GetPixelX(range.Center);
        PixelLine verticalLine = new(center, top, center, bottom);
        Drawing.DrawLine(rp.Canvas, rp.Paint, verticalLine, lineStyle);

        if (horizontalRange.Span <= 1)
        {
            return;
        }

        PixelRangeY verticalRange = new(Math.Min(openY, closeY), Math.Max(openY, closeY));
        PixelRect rect = new(horizontalRange, verticalRange);
        if (Math.Abs(openY - closeY) > PixelComparisonTolerance)
        {
            fillStyle.Render(rp.Canvas, rect, rp.Paint);
            return;
        }

        lineStyle.Render(rp.Canvas, rect.BottomLine, rp.Paint);
    }
}
