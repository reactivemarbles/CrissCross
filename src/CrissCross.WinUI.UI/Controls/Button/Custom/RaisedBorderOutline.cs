// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A rounded rectangle inside a raised border.</summary>
/// <param name="Left">The left edge.</param>
/// <param name="Top">The top edge.</param>
/// <param name="Right">The right edge.</param>
/// <param name="Bottom">The bottom edge.</param>
/// <param name="Radii">The corner radii, reduced where two corners would overlap.</param>
internal readonly record struct RaisedBorderOutline(double Left, double Top, double Right, double Bottom, CornerRadius Radii)
{
    /// <summary>Adds the two border layers together.</summary>
    /// <param name="outer">The outer thickness.</param>
    /// <param name="inner">The inner thickness.</param>
    /// <returns>The sum of each edge, or zero where the sum is negative.</returns>
    internal static Thickness Combine(Thickness outer, Thickness inner) =>
        new(
            Math.Max(0D, outer.Left + inner.Left),
            Math.Max(0D, outer.Top + inner.Top),
            Math.Max(0D, outer.Right + inner.Right),
            Math.Max(0D, outer.Bottom + inner.Bottom));

    /// <summary>Creates an outline inside the bounds of a control.</summary>
    /// <param name="width">The width of the control.</param>
    /// <param name="height">The height of the control.</param>
    /// <param name="radii">The requested corner radii.</param>
    /// <param name="inset">The distance from each edge.</param>
    /// <returns>The outline.</returns>
    internal static RaisedBorderOutline Create(double width, double height, CornerRadius radii, Thickness inset)
    {
        var innerWidth = Math.Max(0D, width - inset.Left - inset.Right);
        var innerHeight = Math.Max(0D, height - inset.Top - inset.Bottom);
        return new(
            inset.Left,
            inset.Top,
            inset.Left + innerWidth,
            inset.Top + innerHeight,
            Fit(radii, innerWidth, innerHeight));
    }

    /// <summary>Scales the corner radii so that adjacent corners fit.</summary>
    /// <param name="radii">The requested radii.</param>
    /// <param name="width">The available width.</param>
    /// <param name="height">The available height.</param>
    /// <returns>The scaled radii, never below zero.</returns>
    internal static CornerRadius Fit(CornerRadius radii, double width, double height)
    {
        var scale = Math.Min(
            Math.Min(GetScale(width, radii.TopLeft + radii.TopRight), GetScale(width, radii.BottomLeft + radii.BottomRight)),
            Math.Min(GetScale(height, radii.TopLeft + radii.BottomLeft), GetScale(height, radii.TopRight + radii.BottomRight)));
        return new(
            Math.Max(0D, radii.TopLeft * scale),
            Math.Max(0D, radii.TopRight * scale),
            Math.Max(0D, radii.BottomRight * scale),
            Math.Max(0D, radii.BottomLeft * scale));
    }

    /// <summary>Gets the scale at which two corners fit along an edge.</summary>
    /// <param name="length">The length of the edge.</param>
    /// <param name="sum">The sum of the two radii.</param>
    /// <returns>The scale, at most 1.</returns>
    private static double GetScale(double length, double sum) => sum > 0D && sum > length ? length / sum : 1D;
}
