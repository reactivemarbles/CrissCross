// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Arranges its children in one row or one column.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.StackPanel" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class StackPanel : Microsoft.UI.Xaml.Controls.StackPanel
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
