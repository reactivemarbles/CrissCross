// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents SnackbarPresenter.</summary>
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

    /// <summary>Gets the queue.</summary>
    /// <value>
    /// The queue.
    /// </value>
    protected Queue<Snackbar> Queue { get; } = new();

    /// <summary>Gets or sets the cancellation token source.</summary>
    /// <value>
    /// The cancellation token source.
    /// </value>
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

    /// <summary>Adds to que.</summary>
    /// <param name="snackbar">The snackbar.</param>
    public virtual void AddToQue(Snackbar snackbar)
    {
        Queue.Enqueue(snackbar);

        if (CurrentSnackbar is not null)
        {
            return;
        }

        _ = ShowQueuedSnackbars(); // TODO: Fix detached process
    }

    /// <summary>Immediatelies the display.</summary>
    /// <param name="snackbar">The snackbar.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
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

    /// <summary>Hides the current.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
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

    /// <summary>Called when [unloaded].</summary>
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

    /// <summary>Provides the ImmediatelyHideCurrent member.</summary>
    private void ImmediatelyHideCurrent()
    {
        if (CurrentSnackbar is not { } snackbar)
        {
            return;
        }

        CancellationTokenSource.Cancel();
        ImmediatelyHidSnackbar(snackbar);
    }

    /// <summary>Provides the ImmediatelyHidSnackbar member.</summary>
    /// <param name="snackbar">The snackbar value.</param>
    private void ImmediatelyHidSnackbar(Snackbar snackbar)
    {
        snackbar.SetCurrentValue(Snackbar.IsShownProperty, false);
        CurrentSnackbar = null;
    }

    /// <summary>Provides the ShowQueuedSnackbars member.</summary>
    /// <returns>The result.</returns>
    private async Task ShowQueuedSnackbars()
    {
        while (Queue.Count > 0 && !CancellationTokenSource.IsCancellationRequested)
        {
            var snackbar = Queue.Dequeue();

            await ShowSnackbar(snackbar);
        }
    }

    /// <summary>Provides the ShowSnackbar member.</summary>
    /// <param name="snackbar">The snackbar value.</param>
    /// <returns>The result.</returns>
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

    /// <summary>Provides the HidSnackbar member.</summary>
    /// <param name="snackbar">The snackbar value.</param>
    /// <returns>The result.</returns>
    private async Task HidSnackbar(Snackbar snackbar)
    {
        snackbar.SetCurrentValue(Snackbar.IsShownProperty, false);

        await Task.Delay(HideTransitionDurationMilliseconds);

        CurrentSnackbar = null;
    }
}
