// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects the visual state for a text input with an icon at one of its sides.</summary>
internal static class IconPlacementStates
{
    /// <summary>The state without an icon.</summary>
    internal const string None = "IconCollapsed";

    /// <summary>The state with the icon before the text.</summary>
    internal const string Left = "IconLeft";

    /// <summary>The state with the icon after the text.</summary>
    internal const string Right = "IconRight";

    /// <summary>Gets the state name for an icon and its side.</summary>
    /// <param name="icon">The icon.</param>
    /// <param name="placement">The side of the icon.</param>
    /// <returns>The state name.</returns>
    internal static string GetState(object? icon, ElementPlacement placement)
    {
        if (icon is null)
        {
            return None;
        }

        return placement == ElementPlacement.Right ? Right : Left;
    }

    /// <summary>Moves a control to the state of its icon.</summary>
    /// <param name="control">The control with an icon.</param>
    /// <param name="icon">The icon.</param>
    /// <param name="placement">The side of the icon.</param>
    internal static void Update(Microsoft.UI.Xaml.Controls.Control control, object? icon, ElementPlacement placement) =>
        _ = VisualStateManager.GoToState(control, GetState(icon, placement), false);
}
