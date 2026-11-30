// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Tests whether native mouse coordinates fall within a WPF element.</summary>
internal static class UiElementExtensions
{
    /// <summary>Adds hit testing for native window messages.</summary>
    /// <param name="element">The element whose rendered bounds are tested.</param>
    extension(UIElement element)
    {
        /// <summary>Tests whether a non-client mouse message points inside the element.</summary>
        /// <param name="messageParameter">The packed screen coordinates from WM_NCHITTEST, WM_NCLBUTTONUP, or WM_NCLBUTTONDOWN.</param>
        /// <returns><see langword="true"/> if the point is inside the rendered bounds; otherwise, <see langword="false"/>.</returns>
        internal bool IsMouseOverElement(IntPtr messageParameter)
        {
            // This method will be invoked very often and must be as simple as possible.
            if (messageParameter == IntPtr.Zero)
            {
                return false;
            }

            try
            {
                var mousePosScreen = new Point(Get_X_LParam(messageParameter), Get_Y_LParam(messageParameter));
                var bounds = new Rect(default, element.RenderSize);

                var mousePosRelative = element.PointFromScreen(mousePosScreen);

                return bounds.Contains(mousePosRelative);
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>Reads the horizontal screen coordinate from the low 16 bits.</summary>
    /// <param name="messageParameter">The packed mouse coordinates.</param>
    /// <returns>The signed horizontal coordinate in screen pixels.</returns>
    private static int Get_X_LParam(IntPtr messageParameter) => (short)(messageParameter.ToInt32() & 0xFFFF);

    /// <summary>Reads the vertical screen coordinate from bits 16 through 31.</summary>
    /// <param name="messageParameter">The packed mouse coordinates.</param>
    /// <returns>The signed vertical coordinate in screen pixels.</returns>
    private static int Get_Y_LParam(IntPtr messageParameter) => (short)(messageParameter.ToInt32() >> 16);
}
