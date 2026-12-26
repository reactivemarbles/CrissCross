// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Calculates the common focus outline used by themed buttons.</summary>
internal static class ButtonBorderGeometry
{
    /// <summary>The amount removed from each edge when the outline has room for an inset.</summary>
    private const double FocusInset = 2D;

    /// <summary>Calculates the focus outline from the configured hover outline.</summary>
    /// <param name="hoverThickness">The thickness of the hover outline.</param>
    /// <returns>The inset focus outline, with a minimum of one on each edge.</returns>
    internal static Thickness GetFocusThickness(Thickness hoverThickness) =>
        new(
            GetFocusEdge(hoverThickness.Left),
            GetFocusEdge(hoverThickness.Top),
            GetFocusEdge(hoverThickness.Right),
            GetFocusEdge(hoverThickness.Bottom));

    /// <summary>Calculates the inset of one edge.</summary>
    /// <param name="edge">The hover thickness.</param>
    /// <returns>The hover thickness minus two when greater than two; otherwise, one.</returns>
    private static double GetFocusEdge(double edge) => edge <= FocusInset ? 1D : edge - FocusInset;
}
