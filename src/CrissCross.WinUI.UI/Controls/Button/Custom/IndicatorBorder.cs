// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Calculates the outline that the gel and bezel buttons show for hover and focus.</summary>
internal static class IndicatorBorder
{
    /// <summary>The name of the template border that shows the outline.</summary>
    internal const string PartName = "PART_UserHintBorder";

    /// <summary>The difference between the hover and the focus outline.</summary>
    private const double FocusInset = 2D;

    /// <summary>The thinnest focus outline.</summary>
    private const double MinimumFocusThickness = 1D;

    /// <summary>Applies the outline to the template border.</summary>
    /// <param name="border">The template border.</param>
    /// <param name="isPointerOver">Whether the pointer is over the button.</param>
    /// <param name="isFocused">Whether the button has focus.</param>
    /// <param name="hoverThickness">The outline thickness for hover.</param>
    /// <param name="isInset">Whether a thin focus outline moves inside the edge of the button.</param>
    internal static void Update(Microsoft.UI.Xaml.Controls.Border border, bool isPointerOver, bool isFocused, Thickness hoverThickness, bool isInset)
    {
        var thickness = GetThickness(isPointerOver, isFocused, hoverThickness);
        border.BorderThickness = thickness;
        border.Margin = isInset && !isPointerOver && isFocused && DoubleComparison.AreClose(thickness.Left, MinimumFocusThickness)
            ? new(MinimumFocusThickness)
            : default;
    }

    /// <summary>Gets the outline thickness of a state.</summary>
    /// <param name="isPointerOver">Whether the pointer is over the button.</param>
    /// <param name="isFocused">Whether the button has focus.</param>
    /// <param name="hoverThickness">The outline thickness for hover.</param>
    /// <returns>The hover thickness, a thinner focus thickness, or zero at rest.</returns>
    internal static Thickness GetThickness(bool isPointerOver, bool isFocused, Thickness hoverThickness)
    {
        if (isPointerOver)
        {
            return hoverThickness;
        }

        return isFocused
            ? new(
                GetFocusEdge(hoverThickness.Left),
                GetFocusEdge(hoverThickness.Top),
                GetFocusEdge(hoverThickness.Right),
                GetFocusEdge(hoverThickness.Bottom))
            : default;
    }

    /// <summary>Gets the focus thickness of one edge.</summary>
    /// <param name="edge">The hover thickness of the edge.</param>
    /// <returns>The hover thickness minus 2 if it exceeds 2; otherwise, 1.</returns>
    private static double GetFocusEdge(double edge) => edge <= FocusInset ? MinimumFocusThickness : edge - FocusInset;
}
