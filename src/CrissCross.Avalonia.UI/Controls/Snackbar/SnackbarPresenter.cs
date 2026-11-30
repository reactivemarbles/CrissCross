// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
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

    /// <summary>Tracks whether owned resources have been released.</summary>
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="SnackbarPresenter"/> class.</summary>
    public SnackbarPresenter() => Unloaded += OnUnloadedHandler;

    /// <summary>Gets or sets the snackbar that the presenter is showing. Only the presenter and derived classes can set it.</summary>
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

    /// <summary>Adds a snackbar to the queue. If no snackbar is on screen, the presenter starts showing the queue.</summary>
    /// <param name="snackbar">The snackbar to show in its turn.</param>
    public virtual void AddToQueue(Snackbar snackbar)
    {
        Queue.Enqueue(snackbar);

        if (SnackbarContent is not null)
        {
            return;
        }

        _ = ShowQueuedSnackbarsAsync();
    }

    /// <summary>Hides the current snackbar and shows the given one ahead of the queue. The queued snackbars follow it.</summary>
    /// <param name="snackbar">The snackbar to show at once. Nothing happens when it is <see langword="null"/>.</param>
    /// <returns>A task that completes after the snackbar, and any queued snackbars shown by this call, have finished.</returns>
    public virtual async Task ImmediatelyDisplayAsync(Snackbar snackbar)
    {
        if (snackbar is null)
        {
            return;
        }

        await HideCurrentAsync();
        await ShowSnackbarAsync(snackbar);

        await ShowQueuedSnackbarsAsync();
    }

    /// <summary>Hides the current snackbar before its display time ends. Nothing happens when no snackbar is shown.</summary>
    /// <returns>A task that completes when the snackbar is removed, after a 300 millisecond wait for the hide animation.</returns>
    public virtual async Task HideCurrentAsync()
    {
        if (SnackbarContent is null)
        {
            return;
        }

        await CancellationTokenSource.CancelAsync();
        await HideSnackbarAsync(SnackbarContent);
        ResetCancellationTokenSource();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Runs when the presenter is unloaded. It removes the current snackbar at once, without the hide animation wait.</summary>
    /// <remarks>It does nothing if the current cancellation token source is already cancelled. The queue is not cleared.</remarks>
    protected virtual void OnUnloaded()
    {
        if (CancellationTokenSource.IsCancellationRequested)
        {
            return;
        }

        ImmediatelyHideCurrent();
        ResetCancellationTokenSource();
    }

    /// <summary>Cancels and disposes the cancellation token source that the presenter owns. Later calls do nothing.</summary>
    /// <param name="disposing"><c>true</c> when called from <see cref="Dispose()"/>; <c>false</c> releases nothing.</param>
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

    /// <summary>Cancels the display time and removes the current snackbar without waiting.</summary>
    private void ImmediatelyHideCurrent()
    {
        if (SnackbarContent is null)
        {
            return;
        }

        CancellationTokenSource.Cancel();
        ImmediatelyHideSnackbar(SnackbarContent);
    }

    /// <summary>Marks a snackbar as hidden and clears the presenter content without waiting.</summary>
    /// <param name="snackbar">The snackbar to hide.</param>
    private void ImmediatelyHideSnackbar(Snackbar snackbar)
    {
        snackbar.IsShown = false;
        SnackbarContent = null;
        Content = null;
    }

    /// <summary>Shows queued snackbars one after another until the queue is empty or cancellation is requested.</summary>
    /// <returns>A task that completes when the loop stops.</returns>
    private async Task ShowQueuedSnackbarsAsync()
    {
        while (Queue.Count > 0 && !CancellationTokenSource.IsCancellationRequested)
        {
            var snackbar = Queue.Dequeue();

            await ShowSnackbarAsync(snackbar);
        }
    }

    /// <summary>Shows a snackbar for its timeout and then hides it. A cancellation ends the wait without hiding it here.</summary>
    /// <param name="snackbar">The snackbar to show.</param>
    /// <returns>A task that completes when the snackbar is hidden or the wait is cancelled.</returns>
    private async Task ShowSnackbarAsync(Snackbar snackbar)
    {
        SnackbarContent = snackbar;
        Content = snackbar;

        snackbar.IsShown = true;

        try
        {
            await Task.Delay(snackbar.Timeout, CancellationTokenSource.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        await HideSnackbarAsync(snackbar);
    }

    /// <summary>Marks a snackbar as hidden, waits for the hide animation, and clears the presenter content.</summary>
    /// <param name="snackbar">The snackbar to hide.</param>
    /// <returns>A task that completes when the content is cleared.</returns>
    private async Task HideSnackbarAsync(Snackbar snackbar)
    {
        snackbar.IsShown = false;

        await Task.Delay(HideCompletionDelayMilliseconds);

        SnackbarContent = null;
        Content = null;
    }
}
