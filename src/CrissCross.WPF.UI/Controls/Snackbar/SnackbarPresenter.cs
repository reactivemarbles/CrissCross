// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays notifications one at a time and queues items that are waiting to appear.</summary>
/// <seealso cref="System.Windows.Controls.ContentPresenter" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class SnackbarPresenter : System.Windows.Controls.ContentPresenter, IDisposable
{
    /// <summary>Provides the duration of the snackbar hide transition.</summary>
    private const int HideTransitionDurationMilliseconds = 300;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter() =>
        Unloaded += static (sender, _) =>
        {
            ((SnackbarPresenter)sender).OnUnloaded();
        };

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Updates the displayed state using the platform property system.</summary>
    /// <param name="snackbar">The snackbar to update.</param>
    /// <param name="shown">Whether the snackbar is shown.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetSnackbarShown(Snackbar snackbar, bool shown) =>
        snackbar.SetCurrentValue(Snackbar.IsShownProperty, shown);
}
