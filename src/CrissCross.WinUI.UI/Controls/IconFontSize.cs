// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Gives a font icon the size that its place in a template asks for.</summary>
/// <remarks>A WinUI font icon does not inherit the font size of its parent.</remarks>
internal static class IconFontSize
{
    /// <summary>Copies the font size of the presenter to its icon, unless the icon has a size of its own.</summary>
    /// <param name="presenter">The template part that shows the icon.</param>
    /// <param name="icon">The icon.</param>
    internal static void Inherit(ContentPresenter? presenter, IconElement? icon)
    {
        if (presenter is null
            || icon is not Microsoft.UI.Xaml.Controls.FontIcon fontIcon
            || fontIcon.ReadLocalValue(Microsoft.UI.Xaml.Controls.FontIcon.FontSizeProperty) != DependencyProperty.UnsetValue)
        {
            return;
        }

        fontIcon.FontSize = presenter.FontSize;
    }
}
