// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a line that separates menu items in a NavigationMenu.</summary>
public partial class NavigationViewItemSeparator : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Initializes a new instance of the <see cref="NavigationViewItemSeparator"/> class.</summary>
    public NavigationViewItemSeparator()
    {
        DefaultStyleKey = typeof(NavigationViewItemSeparator);
        IsTabStop = false;
    }
}
