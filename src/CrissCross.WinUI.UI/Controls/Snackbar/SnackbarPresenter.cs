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

    /// <summary>Tracks whether owned resources have been released.</summary>
    private bool _disposed;

    /// <summary>The snackbar to show ahead of the queue.</summary>
    private Snackbar? _next;

    /// <summary>Whether snackbars are being shown one after another.</summary>
    private bool _isShowing;

    /// <summary>Finishes when there is nothing left to show.</summary>
    private Task _allShown = Task.CompletedTask;

    /// <summary>Finishes when the current snackbar has left the screen.</summary>
    private Task _currentHidden = Task.CompletedTask;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter()
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        Unloaded += UnloadedEvents.Create<SnackbarPresenter>(static element => element.OnUnloaded());
    }

    /// <summary>Gets the notifications waiting to be shown, in display order.</summary>
    protected Queue<Snackbar> Queue { get; } = new();

    /// <summary>Gets or sets the cancellation source used to interrupt the current display wait.</summary>
    protected CancellationTokenSource CancellationTokenSource { get; set; } = new();

    /// <summary>Gets or sets the currently displayed snackbar.</summary>
    private Snackbar? CurrentSnackbar
    {
        get => GetValue(ContentProperty) as Snackbar;
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Adds a snackbar to the queue. It is shown at once if nothing else is on screen.</summary>
    /// <param name="snackbar">The snackbar to add.</param>
    public virtual void AddToQue(Snackbar snackbar)
    {
        ArgumentExceptionHelper.ThrowIfNull(snackbar);
        Queue.Enqueue(snackbar);
        if (_isShowing)
        {
            return;
        }

        _allShown = ShowQueuedSnackbars();
    }

    /// <summary>Hides the current snackbar and shows this one next, ahead of the queue. The queue then carries on.</summary>
    /// <param name="snackbar">The snackbar to show. A null value is ignored.</param>
    /// <returns>A task that finishes when this snackbar and the queue have been shown.</returns>
    public virtual async Task ImmediatelyDisplay(Snackbar snackbar)
    {
        if (snackbar is null)
        {
            return;
        }

        _next = snackbar;
        if (_isShowing)
        {
            EndCurrentDisplay();
        }
        else
        {
            _allShown = ShowQueuedSnackbars();
        }

        await _allShown.ConfigureAwait(true);
    }

    /// <summary>Hides the current snackbar early. The next one in the queue then follows.</summary>
    /// <returns>A task that finishes when the snackbar has left the screen. It finishes at once when none is shown.</returns>
    public virtual async Task HideCurrent()
    {
        if (CurrentSnackbar is null)
        {
            return;
        }

        EndCurrentDisplay();
        await _currentHidden.ConfigureAwait(true);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Hides the current snackbar at once when the presenter leaves the screen.</summary>
    protected virtual void OnUnloaded()
    {
        if (_disposed || CurrentSnackbar is not { } snackbar)
        {
            return;
        }

        snackbar.SetValue(Snackbar.IsShownProperty, false);
        CurrentSnackbar = null;
        EndCurrentDisplay();
    }

    /// <summary>Releases resources owned by the presenter.</summary>
    /// <param name="disposing">Whether the call originates from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _disposed)
        {
            return;
        }

        _disposed = true;
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();
    }

    /// <summary>Resets the cancellation token source.</summary>
    protected void ResetCancellationTokenSource()
    {
        CancellationTokenSource.Dispose();
        CancellationTokenSource = new();
    }

    /// <summary>Ends the display time of the current snackbar, and gets ready for the next one.</summary>
    private void EndCurrentDisplay()
    {
        CancellationTokenSource.Cancel();
        ResetCancellationTokenSource();
    }

    /// <summary>Shows waiting snackbars one after another until none are left.</summary>
    /// <returns>A task that finishes when there is nothing left to show.</returns>
    private async Task ShowQueuedSnackbars()
    {
        _isShowing = true;
        try
        {
            while (!_disposed && TakeNext() is { } snackbar)
            {
                _currentHidden = ShowSnackbar(snackbar);
                await _currentHidden.ConfigureAwait(true);
            }
        }
        finally
        {
            _isShowing = false;
        }
    }

    /// <summary>Takes the snackbar to show next.</summary>
    /// <returns>The snackbar, or <see langword="null"/> when none are waiting.</returns>
    private Snackbar? TakeNext()
    {
        var snackbar = _next ?? (Queue.Count > 0 ? Queue.Dequeue() : null);
        _next = null;
        return snackbar;
    }

    /// <summary>Shows a snackbar for its display time and hides it again.</summary>
    /// <param name="snackbar">The snackbar to show.</param>
    /// <returns>A task that finishes when the snackbar has left the screen.</returns>
    private async Task ShowSnackbar(Snackbar snackbar)
    {
        var endOfDisplay = CancellationTokenSource.Token;
        CurrentSnackbar = snackbar;
        snackbar.SetValue(Snackbar.IsShownProperty, true);
        try
        {
            await Task.Delay(snackbar.Timeout, endOfDisplay).ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            // The snackbar is hidden early in the same way.
        }

        snackbar.SetValue(Snackbar.IsShownProperty, false);
        await Task.Delay(HideTransitionDurationMilliseconds, CancellationToken.None).ConfigureAwait(true);
        CurrentSnackbar = null;
    }
}
