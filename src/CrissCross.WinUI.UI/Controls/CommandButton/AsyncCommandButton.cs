// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A command button for work that runs in the background.</summary>
/// <seealso cref="CommandButton" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class AsyncCommandButton : CommandButton
{
    /// <summary>Initializes a new instance of the <see cref="AsyncCommandButton"/> class.</summary>
    public AsyncCommandButton() => DefaultStyleKey = typeof(AsyncCommandButton);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
