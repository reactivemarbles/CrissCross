// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects the common visual state for a control that wraps a text input.</summary>
internal static class InputStates
{
    /// <summary>The name of the visual state group.</summary>
    internal const string Group = "CommonStates";

    /// <summary>The state at rest.</summary>
    internal const string Normal = "Normal";

    /// <summary>The state while the pointer is over the control.</summary>
    internal const string PointerOver = "PointerOver";

    /// <summary>The state while the input has the focus.</summary>
    internal const string Focused = "Focused";

    /// <summary>The state while the control is disabled.</summary>
    internal const string Disabled = "Disabled";

    /// <summary>Gets the name of the state to show.</summary>
    /// <param name="isEnabled">True if the control is enabled.</param>
    /// <param name="isFocused">True if the input has the focus.</param>
    /// <param name="isPointerOver">True if the pointer is over the control.</param>
    /// <returns>The state name.</returns>
    internal static string GetState(bool isEnabled, bool isFocused, bool isPointerOver)
    {
        if (!isEnabled)
        {
            return Disabled;
        }

        if (isFocused)
        {
            return Focused;
        }

        return isPointerOver ? PointerOver : Normal;
    }
}
