// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Stores and prepares ordered coordinates for rendering as a data logger.</summary>
/// <param name="coordinates">The mutable coordinate collection to store and render.</param>
[System.Diagnostics.DebuggerDisplay("DataLoggerSource: {Coordinates}")]
public class DataLoggerSource(List<Coordinates> coordinates)
{
    /// <summary>Indicates whether the source has changed since its last render.</summary>
    private volatile bool _hasNewData;

    /// <summary>Indicates whether the source has been rendered.</summary>
    private volatile bool _wasRendered;

    /// <summary>Gets the mutable coordinates stored by this source.</summary>
    public List<Coordinates> Coordinates { get; } = coordinates;

    /// <summary>Gets or sets the horizontal offset applied during rendering.</summary>
    public double XOffset { get; set; }

    /// <summary>Gets or sets the vertical offset applied during rendering.</summary>
    public double YOffset { get; set; }

    /// <summary>Gets or sets the scale applied to vertical coordinate values.</summary>
    public double YScale { get; set; } = 1;

    /// <summary>Gets or sets whether coordinates have changed since the last render.</summary>
    public bool HasNewData
    {
        get => _hasNewData;
        set => _hasNewData = value;
    }

    /// <summary>Gets or sets whether this source has been rendered.</summary>
    public bool WasRendered
    {
        get => _wasRendered;
        set => _wasRendered = value;
    }

    /// <summary>Gets the final coordinate index, or -1 when the source is empty.</summary>
    private int LastIndex => Coordinates.Count - 1;

    /// <summary>Adds a coordinate, requiring its X value to be no less than the previous value.</summary>
    /// <param name="coordinates">The coordinate to append.</param>
    /// <exception cref="ArgumentException">The coordinate's X value is less than the previous X value.</exception>
    public void Add(Coordinates coordinates)
    {
        // Check that X coordinates are in ascending order
        if (Coordinates.Count > 0 && coordinates.X < Coordinates[LastIndex].X)
        {
            throw new ArgumentException("X coordinates must be in ascending order", nameof(coordinates));
        }

        Coordinates.Add(coordinates);

        HasNewData = true;
    }

    /// <summary>Removes all coordinates and marks the source as changed.</summary>
    public void Clear()
    {
        Coordinates.Clear();
        HasNewData = true;
    }

    /// <summary>Marks this source as rendered and clears its changed state.</summary>
    public void OnRendered()
    {
        HasNewData = false;
        WasRendered = true;
    }

    /// <summary>Gets the range of X values, including the horizontal offset.</summary>
    /// <returns>The range of X values, or <see cref="CoordinateRange.NoLimits"/> when no coordinates are stored.</returns>
    /// <remarks>This remains a method to preserve the established public API.</remarks>
    [SuppressMessage(
        "Design",
        "CA1024:Use properties where appropriate",
        Justification = "Changing this established public method to a property would break source and binary compatibility.")]
    public CoordinateRange GetRangeX() => Coordinates.Count == 0
        ? CoordinateRange.NoLimits
        : new CoordinateRange(Coordinates[0].X + XOffset, Coordinates[^1].X + XOffset);

    /// <summary>Gets the vertical range of the points between two X values.</summary>
    /// <param name="newRangeX">The X values.</param>
    /// <returns>The scaled and offset range, or <see cref="CoordinateRange.NoLimits"/> when there are no points.</returns>
    public CoordinateRange GetRangeY(CoordinateRange newRangeX) => Coordinates.Count == 0
        ? CoordinateRange.NoLimits
        : CreateSignal().GetRangeY(GetIndex(newRangeX.Min), GetIndex(newRangeX.Max));

    /// <summary>Gets the pixels that draw the points from left to right.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel[] GetPixelsToDrawHorizontally(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        CreateSignal().GetPixels(rp.DataRect, axes, connectStyle, rotated: false);

    /// <summary>Gets the pixels that draw the points from bottom to top.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel[] GetPixelsToDrawVertically(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        CreateSignal().GetPixels(rp.DataRect, axes, connectStyle, rotated: true);

    /// <summary>Finds the point at an X value, or the next one.</summary>
    /// <param name="x">The X value.</param>
    /// <returns>The index, which is the last one when every point is smaller.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x) => CreateSignal().FindIndex(x, new(0, LastIndex));

    /// <summary>Creates the signal over the stored points.</summary>
    /// <returns>The signal.</returns>
    private SortedSignal<CoordinateListPoints> CreateSignal() => new(new(Coordinates), new(0, LastIndex), new(1, YScale), new(XOffset, YOffset));
}
