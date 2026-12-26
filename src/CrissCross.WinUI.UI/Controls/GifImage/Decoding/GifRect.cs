// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
namespace CrissCross.WinUI.UI.Controls.Decoding;
#endif

/// <summary>Describes an area of the GIF canvas in pixels.</summary>
/// <param name="X">The distance from the left edge of the canvas.</param>
/// <param name="Y">The distance from the top edge of the canvas.</param>
/// <param name="Width">The width of the area.</param>
/// <param name="Height">The height of the area.</param>
internal readonly record struct GifRect(int X, int Y, int Width, int Height)
{
    /// <summary>Gets a value indicating whether the area holds no pixels.</summary>
    internal bool IsEmpty => Width <= 0 || Height <= 0;

    /// <summary>Limits a frame's area to the part that lies on the canvas.</summary>
    /// <param name="frame">The area that the frame declares.</param>
    /// <param name="canvasWidth">The width of the canvas.</param>
    /// <param name="canvasHeight">The height of the canvas.</param>
    /// <returns>The visible part, or an empty area for a frame that lies outside the canvas.</returns>
    internal static GifRect Clip(GifRect frame, int canvasWidth, int canvasHeight) =>
        frame with
        {
            Width = Math.Max(0, Math.Min(frame.Width, canvasWidth - frame.X)),
            Height = Math.Max(0, Math.Min(frame.Height, canvasHeight - frame.Y)),
        };

    /// <summary>Finds the smallest area that covers both areas.</summary>
    /// <param name="other">The other area.</param>
    /// <returns>The common area. An empty area does not count.</returns>
    internal GifRect Union(GifRect other)
    {
        if (IsEmpty)
        {
            return other;
        }

        if (other.IsEmpty)
        {
            return this;
        }

        var left = Math.Min(X, other.X);
        var top = Math.Min(Y, other.Y);
        return new(
            left,
            top,
            Math.Max(X + Width, other.X + other.Width) - left,
            Math.Max(Y + Height, other.Y + other.Height) - top);
    }
}
