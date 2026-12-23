// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>Wraps a plottable so that mouse actions can find it by the pixels it draws.</summary>
/// <param name="plottable">The plottable to wrap.</param>
[System.Diagnostics.DebuggerDisplay("HittablePlottableDecorator: {Source}")]
public class HittablePlottableDecorator(IPlottable plottable) : IPlottable, IDisposable
{
    /// <summary>The number of bytes in a pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The position of the alpha value in a pixel.</summary>
    private const int AlphaOffset = 3;

    /// <summary>The most recent render, which gives the size and layout to test against.</summary>
    private RenderPack? _lastRender;

    /// <summary>Whether this decorator has been disposed.</summary>
    private bool _isDisposed;

    /// <summary>Gets the wrapped plottable.</summary>
    public IPlottable Source { get; } = plottable;

    /// <summary>Gets or sets whether the wrapped plottable is visible.</summary>
    public bool IsVisible { get => Source.IsVisible; set => Source.IsVisible = value; }

    /// <summary>Gets or sets the axes used by the wrapped plottable.</summary>
    public IAxes Axes { get => Source.Axes; set => Source.Axes = value; }

    /// <summary>Gets the legend items of the wrapped plottable.</summary>
    public IEnumerable<LegendItem> LegendItems => Source.LegendItems;

    /// <summary>Gets the axis limits of the wrapped plottable.</summary>
    /// <returns>The wrapped plottable's axis limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => Source.GetAxisLimits();

    /// <summary>Determines whether the plottable draws anything within <paramref name="radius"/> pixels of <paramref name="pixel"/>.</summary>
    /// <param name="pixel">The pixel coordinate to test.</param>
    /// <param name="radius">The radius of the hit-test area in pixels.</param>
    /// <returns><see langword="true"/> when the area holds drawn content; otherwise, <see langword="false"/>. Nothing is hit before the first render.</returns>
    public bool IsHit(Pixel pixel, float radius)
    {
        if (_lastRender is null || !IsVisible)
        {
            return false;
        }

        var area = new PixelRect(pixel, radius).Intersect(_lastRender.FigureRect);
        if (!area.HasArea)
        {
            return false;
        }

        // Only the pixels in reach are drawn, so a test costs the same on a figure of any size.
        var left = (int)Math.Floor(area.Left);
        var top = (int)Math.Floor(area.Top);
        using SKBitmap bitmap = new((int)Math.Ceiling(area.Right) - left, (int)Math.Ceiling(area.Bottom) - top, SKColorType.Rgba8888, SKAlphaType.Premul);
        using SKCanvas canvas = new(bitmap);
        canvas.Clear(SKColors.Transparent);
        canvas.Translate(-left, -top);
        canvas.Scale(_lastRender.Plot.ScaleFactorF);
        using var pack = _lastRender.CopyTo(canvas);
        pack.CanvasState.Save();
        pack.CanvasState.Clip(pack.DataRect);
        Source.Render(pack);
        pack.CanvasState.Restore();
        canvas.Flush();
        return HasContent(bitmap, new(pixel.X - left, pixel.Y - top), radius);
    }

    /// <summary>Renders the wrapped plottable.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        Source.Render(rp);
        _lastRender = _isDisposed ? null : rp;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Stops hit testing.</summary>
    /// <param name="disposing">Whether the method was called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        _isDisposed = true;
        _lastRender = null;
    }

    /// <summary>Looks for a drawn pixel that a circle touches.</summary>
    /// <param name="bitmap">The bitmap.</param>
    /// <param name="center">The center of the circle.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <returns>Whether there is one.</returns>
    private static bool HasContent(SKBitmap bitmap, Pixel center, float radius)
    {
        var bytes = bitmap.GetPixelSpan();
        for (int row = 0; row < bitmap.Height; row++)
        {
            for (int column = 0; column < bitmap.Width; column++)
            {
                if (bytes[(row * bitmap.RowBytes) + (column * BytesPerPixel) + AlphaOffset] == 0)
                {
                    continue;
                }

                Pixel nearest = new(NumericConversion.Clamp(center.X, column, column + 1F), NumericConversion.Clamp(center.Y, row, row + 1F));
                if (nearest.DistanceFrom(center) <= radius)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
