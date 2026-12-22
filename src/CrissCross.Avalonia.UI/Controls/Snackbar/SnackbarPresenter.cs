// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Displays snackbars one at a time and keeps a queue of the snackbars that are waiting.</summary>
/// <seealso cref="ContentPresenter" />
[System.Diagnostics.DebuggerDisplay("SnackbarPresenter: {SnackbarContent}")]
public class SnackbarPresenter : ContentPresenter, IDisposable
{
    /// <summary>Identifies the <see cref="SnackbarContent"/> styled property. The default is <see langword="null"/>.</summary>
    public static readonly StyledProperty<Snackbar?> SnackbarContentProperty =
        AvaloniaProperty.Register<SnackbarPresenter, Snackbar?>(nameof(SnackbarContent));

    /// <summary>Delay that allows the hide animation to complete.</summary>
    private const int HideCompletionDelayMilliseconds = 300;

    /// <summary>The snackbar to show ahead of the queue.</summary>
    private Snackbar? _next;

    /// <summary>Whether snackbars are being shown one after another.</summary>
    private bool _isShowing;

    /// <summary>Finishes when there is nothing left to show.</summary>
    private Task _allShown = Task.CompletedTask;

    /// <summary>Finishes when the current snackbar has left the screen.</summary>
    private Task _currentHidden = Task.CompletedTask;

    /// <summary>Tracks whether owned resources have been released.</summary>
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter() => Unloaded += OnUnloadedHandler;

    /// <summary>Gets the snackbar that the presenter is showing.</summary>
    /// <value>
    /// The snackbar on screen, or <see langword="null"/> when no snackbar is shown.
    /// </value>
    public Snackbar? SnackbarContent
    {
        get => GetValue(SnackbarContentProperty);
        protected set => SetValue(SnackbarContentProperty, value);
    }

    /// <summary>Gets the snackbars that are waiting to be shown.</summary>
    /// <value>
    /// The waiting snackbars, in the order they were added.
    /// </value>
    protected Queue<Snackbar> Queue { get; } = new();

    /// <summary>Gets or sets the source of the cancellation token that ends the display time of the current snackbar early.</summary>
    /// <value>
    /// The cancellation token source in use. The presenter replaces it after a cancellation.
    /// </value>
    protected CancellationTokenSource CancellationTokenSource { get; set; } = new();

    /// <summary>Adds a snackbar to the queue. It is shown at once if nothing else is on screen.</summary>
    /// <param name="snackbar">The snackbar to add.</param>
    public virtual void AddToQueue(Snackbar snackbar)
    {
        ArgumentExceptionHelper.ThrowIfNull(snackbar);
        Queue.Enqueue(snackbar);
        if (_isShowing)
        {
            return;
        }

        _allShown = ShowQueuedSnackbarsAsync();
    }

    /// <summary>Hides the current snackbar and shows this one next, ahead of the queue. The queue then carries on.</summary>
    /// <param name="snackbar">The snackbar to show. A null value is ignored.</param>
    /// <returns>A task that finishes when this snackbar and the queue have been shown.</returns>
    public virtual async Task ImmediatelyDisplayAsync(Snackbar snackbar)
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
            _allShown = ShowQueuedSnackbarsAsync();
        }

        await _allShown;
    }

    /// <summary>Hides the current snackbar early. The next one in the queue then follows.</summary>
    /// <returns>A task that finishes when the snackbar has left the screen. It finishes at once when none is shown.</returns>
    public virtual async Task HideCurrentAsync()
    {
        if (SnackbarContent is null)
        {
            return;
        }

        EndCurrentDisplay();
        await _currentHidden;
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
        if (_disposed || SnackbarContent is not { } snackbar)
        {
            return;
        }

        snackbar.IsShown = false;
        SnackbarContent = null;
        Content = null;
        EndCurrentDisplay();
    }

    /// <summary>Cancels and disposes the cancellation token source that the presenter owns. Later calls do nothing.</summary>
    /// <param name="disposing"><c>true</c> when called from <see cref="Dispose()"/>; <c>false</c> releases nothing.</param>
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

    /// <summary>Disposes the current cancellation token source and replaces it with a new one.</summary>
    protected void ResetCancellationTokenSource()
    {
        CancellationTokenSource.Dispose();
        CancellationTokenSource = new();
    }

    /// <summary>Forwards the unloaded event to <see cref="OnUnloaded"/>.</summary>
    /// <param name="sender">The object that raised the event. Anything other than a presenter is ignored.</param>
    /// <param name="e">The event data.</param>
    private static void OnUnloadedHandler(object? sender, RoutedEventArgs e)
    {
        if (sender is not SnackbarPresenter self)
        {
            return;
        }

        self.OnUnloaded();
    }

    /// <summary>Ends the display time of the current snackbar, and gets ready for the next one.</summary>
    private void EndCurrentDisplay()
    {
        CancellationTokenSource.Cancel();
        ResetCancellationTokenSource();
    }

    /// <summary>Shows waiting snackbars one after another until none are left.</summary>
    /// <returns>A task that finishes when there is nothing left to show.</returns>
    private async Task ShowQueuedSnackbarsAsync()
    {
        _isShowing = true;
        try
        {
            while (!_disposed && TakeNext() is { } snackbar)
            {
                _currentHidden = ShowSnackbarAsync(snackbar);
                await _currentHidden;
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
    private async Task ShowSnackbarAsync(Snackbar snackbar)
    {
        var endOfDisplay = CancellationTokenSource.Token;
        SnackbarContent = snackbar;
        Content = snackbar;
        snackbar.IsShown = true;
        try
        {
            await Task.Delay(snackbar.Timeout, endOfDisplay);
        }
        catch (OperationCanceledException)
        {
            // The snackbar is hidden early in the same way.
        }

        snackbar.IsShown = false;
        await Task.Delay(HideCompletionDelayMilliseconds);
        SnackbarContent = null;
        Content = null;
    }
}
