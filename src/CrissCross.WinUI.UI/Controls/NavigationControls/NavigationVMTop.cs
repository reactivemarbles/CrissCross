// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows navigation items in a row.</summary>
public partial class NavigationVMTop : NavigationVMBase
{
    /// <summary>Initializes a new instance of the <see cref="NavigationVMTop"/> class.</summary>
    public NavigationVMTop() => DefaultStyleKey = typeof(NavigationVMTop);
}
