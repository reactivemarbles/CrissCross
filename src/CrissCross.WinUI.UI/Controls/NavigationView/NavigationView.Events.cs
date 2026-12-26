// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Raises the events of the view.</summary>
public partial class NavigationView
{
    /// <inheritdoc/>
    public event EventHandler<RoutedEventArgs>? PaneOpened;

    /// <inheritdoc/>
    public event EventHandler<RoutedEventArgs>? PaneClosed;

    /// <inheritdoc/>
    public event EventHandler<RoutedEventArgs>? SelectionChanged;

    /// <inheritdoc/>
    public event EventHandler<RoutedEventArgs>? ItemInvoked;

    /// <inheritdoc/>
    public event EventHandler<RoutedEventArgs>? BackRequested;

    /// <inheritdoc/>
    public event EventHandler<NavigatingCancelEventArgs>? Navigating;

    /// <inheritdoc/>
    public event EventHandler<NavigatedEventArgs>? Navigated;

    /// <summary>Raises the pane opened event.</summary>
    protected virtual void OnPaneOpened() => PaneOpened?.Invoke(this, new());

    /// <summary>Raises the pane closed event.</summary>
    protected virtual void OnPaneClosed() => PaneClosed?.Invoke(this, new());

    /// <summary>Raises the selection changed event.</summary>
    protected virtual void OnSelectionChanged() => SelectionChanged?.Invoke(this, new());

    /// <summary>Raises the item invoked event.</summary>
    protected virtual void OnItemInvoked() => ItemInvoked?.Invoke(this, new());

    /// <summary>Raises the back requested event.</summary>
    protected virtual void OnBackRequested() => BackRequested?.Invoke(this, new());

    /// <summary>Raises the navigating requested event.</summary>
    /// <param name="sourcePage">The source page.</param>
    /// <returns>True if a handler cancelled the request; otherwise, false.</returns>
    protected virtual bool OnNavigating(object sourcePage)
    {
        var eventArgs = new NavigatingCancelEventArgs { Page = sourcePage };

        Navigating?.Invoke(this, eventArgs);

        return eventArgs.Cancel;
    }

    /// <summary>Raises the navigated requested event.</summary>
    /// <param name="page">The page.</param>
    protected virtual void OnNavigated(object page) => Navigated?.Invoke(this, new() { Page = page });
}
