// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Converters;
#else
using CrissCross.WinUI.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Accepts an icon source element as the value of an icon property.</summary>
internal static class IconValue
{
    /// <summary>Replaces an icon source element with the icon that it describes.</summary>
    /// <param name="target">The control with the icon.</param>
    /// <param name="property">The icon property.</param>
    /// <param name="value">The new value of the property.</param>
    /// <returns>True if the property received another value; otherwise, false.</returns>
    internal static bool TryUnwrap(DependencyObject target, DependencyProperty property, object? value)
    {
        if (value is not Microsoft.UI.Xaml.Controls.IconSourceElement source)
        {
            return false;
        }

        target.SetValue(property, IconSourceElementConverter.ConvertToIconElement(target, source));
        return true;
    }

    /// <summary>Gives a glyph icon without a size of its own the size that a template chose for it.</summary>
    /// <param name="icon">The icon.</param>
    /// <param name="sizedIcon">The icon that already received a size this way. The method updates it.</param>
    /// <param name="size">The size in effective pixels.</param>
    /// <remarks>Glyph icons do not inherit the font size of the element around them.</remarks>
    internal static void ApplySize(IconElement? icon, ref Microsoft.UI.Xaml.Controls.FontIcon? sizedIcon, double size)
    {
        if (icon is not Microsoft.UI.Xaml.Controls.FontIcon fontIcon)
        {
            return;
        }

        if (!ReferenceEquals(fontIcon, sizedIcon)
            && fontIcon.ReadLocalValue(Microsoft.UI.Xaml.Controls.FontIcon.FontSizeProperty) != DependencyProperty.UnsetValue)
        {
            return;
        }

        sizedIcon = fontIcon;
        fontIcon.FontSize = size;
    }
}
