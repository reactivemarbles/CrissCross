// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows navigation items in a column.</summary>
public partial class NavigationVMLeft : NavigationVMBase
{
    /// <summary>Initializes a new instance of the <see cref="NavigationVMLeft"/> class.</summary>
    public NavigationVMLeft() => DefaultStyleKey = typeof(NavigationVMLeft);
}
