// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A vertical line between the items of a <see cref="StatusBar"/>.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class StatusBarSeparator : Control
{
    /// <summary>Initializes a new instance of the <see cref="StatusBarSeparator"/> class.</summary>
    public StatusBarSeparator() => DefaultStyleKey = typeof(StatusBarSeparator);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
