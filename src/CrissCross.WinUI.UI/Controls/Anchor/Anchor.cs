// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A link that looks like a normal button.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class Anchor : HyperlinkButton
{
    /// <summary>Initializes a new instance of the <see cref="Anchor"/> class.</summary>
    public Anchor() => DefaultStyleKey = typeof(Anchor);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
