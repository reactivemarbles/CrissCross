// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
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
public class SnackbarPresenter : System.Windows.Controls.ContentPresenter, IDisposable
{
    /// <summary>Provides the duration of the snackbar hide transition.</summary>
    private const int HideTransitionDurationMilliseconds = 300;

    /// <summary>Tracks whether owned resources have been released.</summary>
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter() =>
        Unloaded += static (sender, _) =>
        {
            ((SnackbarPresenter)sender).OnUnloaded();
        };

    /// <summary>Gets the notifications waiting to be shown, in display order.</summary>
    protected Queue<Snackbar> Queue { get; } = new();

    /// <summary>Gets or sets the cancellation source used to interrupt the current display wait.</summary>
    protected CancellationTokenSource CancellationTokenSource { get; set; } = new();

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Gets or sets the currently displayed snackbar.</summary>
    private Snackbar? CurrentSnackbar
    {
        get => GetValue(ContentProperty) as Snackbar;
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Adds the notification to the queue and starts processing if none is on screen.</summary>
    /// <param name="snackbar">The notification to display after any items already waiting.</param>
    public virtual void AddToQue(Snackbar snackbar)
    {
        Queue.Enqueue(snackbar);

        if (CurrentSnackbar is not null)
        {
            return;
        }

        _ = ShowQueuedSnackbars(); // TODO: Fix detached process
    }

    /// <summary>Hides the current item, displays the supplied notification and resumes the queue.</summary>
    /// <param name="snackbar">The notification to show first. A null item changes nothing.</param>
    /// <returns>A task that includes display of the supplied item and subsequent queue processing.</returns>
    public virtual async Task ImmediatelyDisplay(Snackbar snackbar)
    {
        if (snackbar is null)
        {
            return;
        }

        await HideCurrent();
        await ShowSnackbar(snackbar);

        await ShowQueuedSnackbars();
    }

    /// <summary>Interrupts the current display wait, hides the notification and resets cancellation.</summary>
    /// <returns>A task that ends after the hide transition, or immediately if there is no current notification.</returns>
    public virtual async Task HideCurrent()
    {
        if (CurrentSnackbar is not { } snackbar)
        {
            return;
        }

        await CancelCurrentAsync();
        await HidSnackbar(snackbar);
        ResetCancellationTokenSource();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Hides the current item without an animation when the presenter unloads.</summary>
    protected virtual void OnUnloaded()
    {
        if (CancellationTokenSource.IsCancellationRequested)
        {
            return;
        }

        ImmediatelyHideCurrent();
        ResetCancellationTokenSource();
    }

    /// <summary>Releases resources owned by the presenter.</summary>
    /// <param name="disposing">Whether the call originates from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _disposed)
        {
            return;
        }

        if (!CancellationTokenSource.IsCancellationRequested)
        {
            CancellationTokenSource.Cancel();
        }

        CancellationTokenSource.Dispose();
        _disposed = true;
    }

    /// <summary>Resets the cancellation token source.</summary>
    protected void ResetCancellationTokenSource()
    {
        CancellationTokenSource.Dispose();
        CancellationTokenSource = new();
    }

    /// <summary>Cancels the current token source.</summary>
    /// <returns>A task representing the cancellation operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Task CancelCurrentAsync() => CancellationTokenSource.CancelAsync();

    /// <summary>Cancels the display wait and clears the current notification without a delay.</summary>
    private void ImmediatelyHideCurrent()
    {
        if (CurrentSnackbar is not { } snackbar)
        {
            return;
        }

        CancellationTokenSource.Cancel();
        ImmediatelyHidSnackbar(snackbar);
    }

    /// <summary>Marks the notification hidden and removes the presenter's current content.</summary>
    /// <param name="snackbar">The notification to hide without waiting for an animation.</param>
    private void ImmediatelyHidSnackbar(Snackbar snackbar)
    {
        snackbar.SetCurrentValue(Snackbar.IsShownProperty, false);
        CurrentSnackbar = null;
    }

    /// <summary>Displays queued items in order until the queue is empty or cancellation is requested.</summary>
    /// <returns>A task that ends when the presenter stops processing the queue.</returns>
    private async Task ShowQueuedSnackbars()
    {
        while (Queue.Count > 0 && !CancellationTokenSource.IsCancellationRequested)
        {
            var snackbar = Queue.Dequeue();

            await ShowSnackbar(snackbar);
        }
    }

    /// <summary>Shows a notification for its configured time unless the wait ends early.</summary>
    /// <param name="snackbar">The notification that becomes the current content.</param>
    /// <returns>A task that ends after the hide transition or when the display wait is interrupted.</returns>
    private async Task ShowSnackbar(Snackbar snackbar)
    {
        CurrentSnackbar = snackbar;

        snackbar.SetCurrentValue(Snackbar.IsShownProperty, true);

        try
        {
            await Task.Delay(snackbar.Timeout, CancellationTokenSource.Token);
        }
        catch
        {
            return;
        }

        await HidSnackbar(snackbar);
    }

    /// <summary>Hides the notification, then removes the content after the hide transition.</summary>
    /// <param name="snackbar">The notification that should begin hiding.</param>
    /// <returns>A task that ends after the 300 millisecond transition delay.</returns>
    private async Task HidSnackbar(Snackbar snackbar)
    {
        snackbar.SetCurrentValue(Snackbar.IsShownProperty, false);

        await Task.Delay(HideTransitionDurationMilliseconds);

        CurrentSnackbar = null;
    }
}
