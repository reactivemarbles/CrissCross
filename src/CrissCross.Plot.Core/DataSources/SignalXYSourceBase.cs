// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Plot.DataSources;

/// <summary>Searches and draws paired X and Y values. Each class that derives from this one stores the values in its own way.</summary>
[System.Diagnostics.DebuggerDisplay("SignalXYSourceBase: {Count}")]
public abstract class SignalXYSourceBase : ISignalXYSource, IDataSource, IGetNearest
{
    /// <summary>The most pixels that one line needs.</summary>
    private const int PixelsPerLine = 4;

    /// <summary>Initializes a new instance of the <see cref="SignalXYSourceBase"/> class.</summary>
    private protected SignalXYSourceBase()
    {
    }

    /// <summary>Gets the number of points.</summary>
    public abstract int Count { get; }

    /// <summary>Gets or sets whether X values run up the vertical axis.</summary>
    public bool Rotated { get; set; }

    /// <summary>Gets or sets the offset added to each X value after scaling.</summary>
    public double XOffset { get; set; }

    /// <summary>Gets or sets the offset added to each Y value after scaling.</summary>
    public double YOffset { get; set; }

    /// <summary>Gets or sets the scale of the Y values.</summary>
    public double YScale { get; set; } = 1;

    /// <summary>Gets or sets the scale of the X values.</summary>
    public double XScale { get; set; } = 1;

    /// <summary>Gets or sets the index of the first point to show.</summary>
    public int MinimumIndex { get; set; }

    /// <summary>Gets or sets the index of the last point to show. It is never past the last point.</summary>
    public int MaximumIndex
    {
        get => Math.Min(field, Count - 1);
        set;
    } = int.MaxValue;

    /// <inheritdoc/>
    bool IDataSource.PreferCoordinates => false;

    /// <inheritdoc/>
    int IDataSource.Length => Count;

    /// <inheritdoc/>
    int IDataSource.MinRenderIndex => MinimumIndex;

    /// <inheritdoc/>
    int IDataSource.MaxRenderIndex => MaximumIndex;

    /// <summary>Gets the indexes of the points to show.</summary>
    private IndexRange Shown => new(MinimumIndex, MaximumIndex);

    /// <summary>Gets the signal with its current scale and offset.</summary>
    private ISortedSignal Signal => CreateSignal(Shown, new(XScale, YScale), new(XOffset, YOffset));

    /// <summary>Gets the area the shown points cover.</summary>
    /// <returns>The limits, or <see cref="AxisLimits.NoLimits"/> when there are no points.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => Signal.GetLimits();

    /// <summary>Gets the pixels that draw the signal the way it is turned.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    /// <exception cref="InvalidDataException">The visible X values are not in ascending order.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<Pixel> GetPixelsToDraw(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        Signal.GetPixels(rp.DataRect, axes, connectStyle, Rotated);

    /// <summary>Gets the pixels that draw the signal from left to right.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    /// <exception cref="InvalidDataException">The visible X values are not in ascending order.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel[] GetPixelsToDrawHorizontally(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        Signal.GetPixels(rp.DataRect, axes, connectStyle, rotated: false);

    /// <summary>Gets the pixels that draw the signal from bottom to top.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    /// <exception cref="InvalidDataException">The visible X values are not in ascending order.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel[] GetPixelsToDrawVertically(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        Signal.GetPixels(rp.DataRect, axes, connectStyle, rotated: true);

    /// <summary>Gets the lowest and highest Y values between two points.</summary>
    /// <param name="index1">The index of one end.</param>
    /// <param name="index2">The index of the other end. Both ends are included.</param>
    /// <returns>The range, scaled and offset.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetRangeY(int index1, int index2) => Signal.GetRangeY(index1, index2);

    /// <summary>Finds the shown point at an X value, or the next one.</summary>
    /// <param name="x">The X value.</param>
    /// <returns>The index, which is the last one shown when every point is smaller.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x) => GetIndex(x, Shown);

    /// <summary>Finds the point at an X value, or the next one, within a range.</summary>
    /// <param name="x">The X value.</param>
    /// <param name="indexRange">The indexes to search.</param>
    /// <returns>The index, which is the last one in the range when every point is smaller.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x, IndexRange indexRange) => Signal.FindIndex(x, indexRange);

    /// <summary>Gets the pixels that show the points behind one column.</summary>
    /// <param name="pixelColumnIndex">The column, counted from the left.</param>
    /// <param name="rng">The indexes to look at.</param>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <returns>No pixels, or the first and last points with the extremes between them.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<Pixel> GetColumnPixelsX(int pixelColumnIndex, IndexRange rng, RenderPack rp, IAxes axes) =>
        GetLinePixels(pixelColumnIndex, rng, rp, axes, rotated: false);

    /// <summary>Gets the pixels that show the points behind one row.</summary>
    /// <param name="pixelColumnIndex">The row, counted from the bottom.</param>
    /// <param name="rng">The indexes to look at.</param>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <returns>No pixels, or the first and last points with the extremes between them.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<Pixel> GetColumnPixelsY(int pixelColumnIndex, IndexRange rng, RenderPack rp, IAxes axes) =>
        GetLinePixels(pixelColumnIndex, rng, rp, axes, rotated: true);

    /// <summary>Gets the shown point nearest a location.</summary>
    /// <param name="location">The location.</param>
    /// <param name="renderInfo">The last render, which supplies the pixel scale.</param>
    /// <param name="maxDistance">The furthest distance to accept, in pixels.</param>
    /// <returns>The point, or <see cref="DataPoint.None"/> when all are too far.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) =>
        DataSourceUtilities.GetNearestFast(this, location, renderInfo, maxDistance);

    /// <summary>Gets the shown point whose X value is nearest a location.</summary>
    /// <param name="location">The location.</param>
    /// <param name="renderInfo">The last render, which supplies the pixel scale.</param>
    /// <param name="maxDistance">The furthest distance to accept, in pixels.</param>
    /// <returns>The point, or <see cref="DataPoint.None"/> when all are too far.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) =>
        DataSourceUtilities.GetNearestXFast(this, location, renderInfo, maxDistance);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int IDataSource.GetXClosestIndex(Coordinates mouseLocation) => GetIndex(Rotated ? mouseLocation.Y : mouseLocation.X);

    /// <inheritdoc/>
    Coordinates IDataSource.GetCoordinate(int index) => new(GetXValue(index), GetYValue(index));

    /// <inheritdoc/>
    Coordinates IDataSource.GetCoordinateScaled(int index) => new(GetScaledX(index), GetScaledY(index));

    /// <inheritdoc/>
    double IDataSource.GetX(int index) => Rotated ? GetYValue(index) : GetXValue(index);

    /// <inheritdoc/>
    double IDataSource.GetXScaled(int index) => Rotated ? GetScaledY(index) : GetScaledX(index);

    /// <inheritdoc/>
    double IDataSource.GetY(int index) => Rotated ? GetXValue(index) : GetYValue(index);

    /// <inheritdoc/>
    double IDataSource.GetYScaled(int index) => Rotated ? GetScaledX(index) : GetScaledY(index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IDataSource.IsSorted() => true;

    /// <summary>Checks two lists pair up.</summary>
    /// <param name="horizontalCount">The number of X values.</param>
    /// <param name="verticalCount">The number of Y values.</param>
    /// <exception cref="ArgumentException">The counts differ.</exception>
    private protected static void ThrowIfUnpaired(int horizontalCount, int verticalCount)
    {
        if (horizontalCount == verticalCount)
        {
            return;
        }

        throw new ArgumentException("xs and ys must have equal length");
    }

    /// <summary>Creates the signal over the stored values.</summary>
    /// <param name="shown">The indexes of the points to show.</param>
    /// <param name="scale">The scale of the X and Y values.</param>
    /// <param name="offset">The offset added after scaling.</param>
    /// <returns>The signal.</returns>
    private protected abstract ISortedSignal CreateSignal(IndexRange shown, Coordinates scale, Coordinates offset);

    /// <summary>Gets a stored X value.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    private protected abstract double GetXValue(int index);

    /// <summary>Gets a stored Y value.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    private protected abstract double GetYValue(int index);

    /// <summary>Gets an X value with its scale and offset.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    private double GetScaledX(int index) => (GetXValue(index) * XScale) + XOffset;

    /// <summary>Gets a Y value with its scale and offset.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    private double GetScaledY(int index) => (GetYValue(index) * YScale) + YOffset;

    /// <summary>Gets the pixels that show the points behind one column or row.</summary>
    /// <param name="line">The column or row.</param>
    /// <param name="indexes">The indexes to look at.</param>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>The pixels.</returns>
    private Pixel[] GetLinePixels(int line, IndexRange indexes, RenderPack rp, IAxes axes, bool rotated)
    {
        Span<Pixel> pixels = new Pixel[PixelsPerLine];
        var count = Signal.AddLine(pixels, line, indexes, rp.DataRect, axes, rotated);
        return pixels[..count].ToArray();
    }
}
