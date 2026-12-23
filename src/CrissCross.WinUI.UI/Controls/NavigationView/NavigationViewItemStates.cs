// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects the visual states of a <see cref="NavigationViewItem"/>.</summary>
internal static class NavigationViewItemStates
{
    /// <summary>The state of an item at rest.</summary>
    internal const string Normal = "Normal";

    /// <summary>The state under the pointer.</summary>
    internal const string PointerOver = "PointerOver";

    /// <summary>The state while the item is pressed.</summary>
    internal const string Pressed = "Pressed";

    /// <summary>The state of the active item at rest.</summary>
    internal const string Active = "Active";

    /// <summary>The state of the active item under the pointer.</summary>
    internal const string ActivePointerOver = "ActivePointerOver";

    /// <summary>The state of the active item while it is pressed.</summary>
    internal const string ActivePressed = "ActivePressed";

    /// <summary>The state of a disabled item.</summary>
    internal const string Disabled = "Disabled";

    /// <summary>The state with a hidden selection indicator.</summary>
    internal const string Unselected = "Unselected";

    /// <summary>The state with a visible selection indicator.</summary>
    internal const string Selected = "Selected";

    /// <summary>The state without an information badge.</summary>
    internal const string NoInfoBadge = "NoInfoBadge";

    /// <summary>The state with a badge beside the label.</summary>
    internal const string InfoBadgeInline = "InfoBadgeInline";

    /// <summary>The state with a badge over the icon.</summary>
    internal const string InfoBadgeOverIcon = "InfoBadgeOverIcon";

    /// <summary>The state without a child menu.</summary>
    internal const string NoMenuItems = "NoMenuItems";

    /// <summary>The state with a child menu.</summary>
    internal const string HasMenuItems = "HasMenuItems";

    /// <summary>The state with a closed child menu.</summary>
    internal const string Collapsed = "Collapsed";

    /// <summary>The state with an open child menu.</summary>
    internal const string Expanded = "Expanded";

    /// <summary>Gets the state for the pointer and the selection.</summary>
    /// <param name="isEnabled">True if the item accepts input.</param>
    /// <param name="isActive">True if the item is the current destination.</param>
    /// <param name="isPointerOver">True if the pointer is over the item.</param>
    /// <param name="isPressed">True if the item is pressed.</param>
    /// <returns>The state name.</returns>
    internal static string GetCommonState(bool isEnabled, bool isActive, bool isPointerOver, bool isPressed) =>
        (isEnabled, isPressed, isPointerOver, isActive) switch
        {
            (false, _, _, _) => Disabled,
            (_, true, _, true) => ActivePressed,
            (_, true, _, _) => Pressed,
            (_, _, true, true) => ActivePointerOver,
            (_, _, true, _) => PointerOver,
            (_, _, _, true) => Active,
            _ => Normal,
        };

    /// <summary>Gets the state for the information badge.</summary>
    /// <param name="hasInfoBadge">True if the item has a badge.</param>
    /// <param name="isPaneOpen">True if the pane shows the labels.</param>
    /// <returns>The state name.</returns>
    internal static string GetInfoBadgeState(bool hasInfoBadge, bool isPaneOpen)
    {
        if (!hasInfoBadge)
        {
            return NoInfoBadge;
        }

        return isPaneOpen ? InfoBadgeInline : InfoBadgeOverIcon;
    }

    /// <summary>Gets the tag of an item that has none.</summary>
    /// <param name="content">The item content.</param>
    /// <returns>A text content without changes, other content as trimmed lower-case text, or an empty string.</returns>
    internal static string GetDefaultTag(object? content) =>
        content as string ?? content?.ToString()?.ToLowerInvariant().Trim() ?? string.Empty;
}
