// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents ReactiveTreeViewModel.</summary>
/// <seealso cref="RxObject" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ReactiveTreeViewModel : RxObject
{
    /// <summary>Gets or sets the children.</summary>
    /// <value>
    /// The children.
    /// </value>
    public ReactiveList<ReactiveTreeItem> Children { get; } = [];

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
#if CRISSCROSS_WINUI
    private string DebuggerDisplay => $"{GetType().Name}, {Children.Count} root items";
#else
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif

    /// <summary>
    /// Releases all resources used by the current instance, including child components, and optionally disposes managed
    /// resources.
    /// </summary>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged
    /// resources.</param>
    /// <remarks>Overrides the base class implementation to ensure that child components are properly disposed
    /// when the instance is disposed.</remarks>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Children.Dispose();
        }

        base.Dispose(disposing);
    }
}
