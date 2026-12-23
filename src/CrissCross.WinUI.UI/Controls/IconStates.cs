// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects the visual state for a control with an icon beside its content.</summary>
internal static class IconStates
{
    /// <summary>The state with an icon and content.</summary>
    internal const string IconAndContent = "IconAndContent";

    /// <summary>The state with only an icon, which then needs no margin.</summary>
    internal const string IconOnly = "IconOnly";

    /// <summary>The state without an icon.</summary>
    internal const string NoIcon = "NoIcon";

    /// <summary>Gets the state name for an icon and its content.</summary>
    /// <param name="icon">The icon.</param>
    /// <param name="content">The content.</param>
    /// <returns>The state name.</returns>
    internal static string GetState(object? icon, object? content)
    {
        if (icon is null)
        {
            return NoIcon;
        }

        return content is null or "" ? IconOnly : IconAndContent;
    }

    /// <summary>Moves a control to the state of its icon and content.</summary>
    /// <param name="control">The control with an icon.</param>
    /// <param name="icon">The icon.</param>
    /// <param name="content">The content.</param>
    internal static void Update(Microsoft.UI.Xaml.Controls.Control control, object? icon, object? content) =>
        _ = VisualStateManager.GoToState(control, GetState(icon, content), false);
}
