// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>Enables dragging supported plottables by updating their data offsets.</summary>
[System.Diagnostics.DebuggerDisplay("DraggablePlottableDecorator: {_dragFrom}")]
public class DraggablePlottableDecorator : HittablePlottableDecorator
{
    /// <summary>Reads the position of the wrapped plottable.</summary>
    private readonly Func<Coordinates> _getPosition;

    /// <summary>Moves the wrapped plottable.</summary>
    private readonly Action<Coordinates> _setPosition;

    /// <summary>The coordinate where the active drag began.</summary>
    private Coordinates _dragFrom;

    /// <summary>The plottable's position before the active drag began.</summary>
    private Coordinates _beforeDrag;

    /// <summary>Initializes a new instance of the <see cref="DraggablePlottableDecorator"/> class.</summary>
    /// <param name="plottable">The supported plottable to wrap.</param>
    /// <exception cref="ArgumentOutOfRangeException">The plottable cannot be dragged.</exception>
    public DraggablePlottableDecorator(IPlottable plottable)
        : base(plottable) =>
        (_getPosition, _setPosition) = GetDataPosition(plottable) ?? GetShapePosition(plottable)
            ?? throw new ArgumentOutOfRangeException(nameof(plottable), plottable, $"Unsupported plottable to drag: {plottable}");

    /// <summary>Starts dragging at the specified coordinate.</summary>
    /// <param name="start">The initial drag coordinate.</param>
    public void StartDrag(Coordinates start)
    {
        _dragFrom = start;
        _beforeDrag = _getPosition();
    }

    /// <summary>Moves the wrapped plottable to the specified coordinate.</summary>
    /// <param name="to">The current drag coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DragTo(Coordinates to) => _setPosition(_beforeDrag.WithDelta(to.X - _dragFrom.X, to.Y - _dragFrom.Y));

    /// <summary>Finds how to read and change the offset of a plottable that shows a list of data.</summary>
    /// <param name="plottable">The plottable.</param>
    /// <returns>The two actions, or null for another kind of plottable.</returns>
    private static (Func<Coordinates> Get, Action<Coordinates> Set)? GetDataPosition(IPlottable plottable) => plottable switch
    {
        Signal signal => (
            () => new(signal.Data.XOffset, signal.Data.YOffset),
            to => (signal.Data.XOffset, signal.Data.YOffset) = (to.X, to.Y)),
        SignalXY signal => (
            () => new(signal.Data.XOffset, signal.Data.YOffset),
            to => (signal.Data.XOffset, signal.Data.YOffset) = (to.X, to.Y)),
        DataLogger logger => (
            () => new(logger.Data.XOffset, logger.Data.YOffset),
            to => (logger.Data.XOffset, logger.Data.YOffset) = (to.X, to.Y)),
        DataStreamer streamer => (
            () => new(streamer.Data.OffsetX, streamer.Data.OffsetY),
            to => (streamer.Data.OffsetX, streamer.Data.OffsetY) = (to.X, to.Y)),
        Scatter scatter => (
            () => new(scatter.OffsetX, scatter.OffsetY),
            to => (scatter.OffsetX, scatter.OffsetY) = (to.X, to.Y)),
        _ => null,
    };

    /// <summary>Finds how to read and change the position of a plottable that shows one shape.</summary>
    /// <param name="plottable">The plottable.</param>
    /// <returns>The two actions, or null for another kind of plottable.</returns>
    private static (Func<Coordinates> Get, Action<Coordinates> Set)? GetShapePosition(IPlottable plottable) => plottable switch
    {
        Arrow arrow => (
            () => arrow.Base,
            to => (arrow.Base, arrow.Tip) = (to, to.WithDelta(arrow.Tip.X - arrow.Base.X, arrow.Tip.Y - arrow.Base.Y))),
        Ellipse ellipse => (() => ellipse.Center, to => ellipse.Center = to),
        ImageMarker marker => (() => marker.Location, to => marker.Location = to),
        Marker marker => (() => new(marker.X, marker.Y), to => (marker.X, marker.Y) = (to.X, to.Y)),
        Text text => (() => text.Location, to => text.Location = to),
        _ => null,
    };
}
