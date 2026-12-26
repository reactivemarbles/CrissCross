// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows one row of a <see cref="TreeGrid"/>.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class TreeGridItem : Microsoft.UI.Xaml.Controls.ListViewItem
{
    /// <summary>Initializes a new instance of the <see cref="TreeGridItem"/> class.</summary>
    public TreeGridItem() => DefaultStyleKey = typeof(TreeGridItem);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => Content?.ToString() ?? GetType().Name;
}
