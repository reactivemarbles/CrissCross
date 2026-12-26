// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Extended <see cref="Microsoft.UI.Xaml.Controls.Page"/>.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.Page" />
public partial class Page : Microsoft.UI.Xaml.Controls.Page
{
    /// <summary>Initializes a new instance of the <see cref="Page"/> class.</summary>
    public Page() => DefaultStyleKey = typeof(Page);
}
