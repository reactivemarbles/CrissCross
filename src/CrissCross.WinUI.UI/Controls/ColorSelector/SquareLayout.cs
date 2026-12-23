// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Fits a square in the space of a control.</summary>
internal static class SquareLayout
{
    /// <summary>The part of the free space that goes before the square.</summary>
    private const double Half = 0.5D;

    /// <summary>Limits the available space to a square.</summary>
    /// <param name="available">The available space. A dimension can be infinite.</param>
    /// <returns>A size with the shorter dimension on both sides.</returns>
    internal static Size Constrain(Size available)
    {
        var side = Math.Min(available.Width, available.Height);
        return new(side, side);
    }

    /// <summary>Centers the largest square in a control.</summary>
    /// <param name="final">The size of the control.</param>
    /// <returns>The square, relative to the control.</returns>
    internal static Rect Place(Size final)
    {
        var side = Math.Min(final.Width, final.Height);
        return new((final.Width - side) * Half, (final.Height - side) * Half, side, side);
    }

    /// <summary>Arranges the template of a control in a centered square.</summary>
    /// <param name="control">The control.</param>
    /// <param name="final">The size of the control.</param>
    /// <returns>The size that the control uses.</returns>
    internal static Size Arrange(Microsoft.UI.Xaml.Controls.Control control, Size final)
    {
        if (VisualTreeHelper.GetChildrenCount(control) > 0 && VisualTreeHelper.GetChild(control, 0) is UIElement root)
        {
            root.Arrange(Place(final));
        }

        return final;
    }
}
