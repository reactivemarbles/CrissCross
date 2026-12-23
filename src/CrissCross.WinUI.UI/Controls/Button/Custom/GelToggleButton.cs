// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A round, glossy toggle button.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class GelToggleButton : CommonToggleButtonBase
{
    /// <summary>Initializes a new instance of the <see cref="GelToggleButton"/> class.</summary>
    public GelToggleButton() => DefaultStyleKey = typeof(GelToggleButton);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
