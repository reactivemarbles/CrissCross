// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays notifications one at a time and queues items that are waiting to appear.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.ContentControl" />
[DebuggerDisplay("SnackbarPresenter: {Queue.Count} waiting")]
public partial class SnackbarPresenter : Microsoft.UI.Xaml.Controls.ContentControl, IDisposable
{
    /// <summary>Provides the time that a snackbar takes to leave the screen.</summary>
    private const int HideTransitionDurationMilliseconds = 320;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter()
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        Unloaded += UnloadedEvents.Create<SnackbarPresenter>(static element => element.OnUnloaded());
    }

    /// <summary>Updates the displayed state using the platform property system.</summary>
    /// <param name="snackbar">The snackbar to update.</param>
    /// <param name="shown">Whether the snackbar is shown.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetSnackbarShown(Snackbar snackbar, bool shown) =>
        snackbar.SetValue(Snackbar.IsShownProperty, shown);
}
