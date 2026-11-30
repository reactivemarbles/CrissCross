// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Switches between regular list styling and grid styling based on the current WPF view.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ListView : System.Windows.Controls.ListView, IDisposable
{
    /// <summary>Dependency property backing <see cref="ViewState"/>.</summary>
    public static readonly DependencyProperty ViewStateProperty = DependencyProperty.Register(
        nameof(ViewState),
        typeof(ListViewViewState),
        typeof(ListView),
        new FrameworkPropertyMetadata(ListViewViewState.Default, OnViewStateChanged));

    /// <summary>Holds the subscription to the first unload event.</summary>
    private readonly SerialDisposable _unloadedDisposable = new();

    /// <summary>The property descriptor used to listen for changes to the WPF view.</summary>
    private DependencyPropertyDescriptor? _descriptor;

    /// <summary>Prevents cleanup from running more than once.</summary>
    private int _disposed;

    /// <summary>Initializes static members of the <see cref="ListView"/> class.</summary>
    static ListView() =>
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ListView), new FrameworkPropertyMetadata(typeof(ListView)));

    /// <summary>Initializes a new instance of the <see cref="ListView"/> class.</summary>
    /// <remarks>The list starts tracking its view on first load and removes the listener on first unload.</remarks>
    public ListView() => _ = Observable
            .FromEventPattern<RoutedEventHandler, RoutedEventArgs>(h => Loaded += h, h => Loaded -= h)
            .Take(1)
            .Subscribe(_ => OnLoadedReactive());

    /// <summary>Gets or sets the current visual state of the list (Default or GridView).</summary>
    public ListViewViewState ViewState
    {
        get => (ListViewViewState)GetValue(ViewStateProperty);
        set => SetValue(ViewStateProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Removes the view change and unload listeners.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Lets a derived list respond when the visual state changes.</summary>
    /// <param name="e">The old and new visual states.</param>
    protected virtual void OnViewStateChanged(DependencyPropertyChangedEventArgs e) { }

    /// <summary>Releases view tracking when the list is explicitly disposed.</summary>
    /// <param name="disposing">True to remove the managed subscriptions. False leaves them untouched.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        _unloadedDisposable.Dispose();
        _descriptor?.RemoveValueChanged(this, OnViewPropertyChanged);
        _descriptor = null;
    }

    /// <summary>Passes a visual state change to a list's override.</summary>
    /// <param name="d">The object whose visual state changed.</param>
    /// <param name="e">The change data passed to the list.</param>
    private static void OnViewStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ListView lv)
        {
            return;
        }

        lv.OnViewStateChanged(e);
    }

    /// <summary>Starts tracking view changes and selects the initial visual state on first load.</summary>
    private void OnLoadedReactive()
    {
        _descriptor = DependencyPropertyDescriptor.FromProperty(
            System.Windows.Controls.ListView.ViewProperty,
            typeof(System.Windows.Controls.ListView));
        _descriptor?.AddValueChanged(this, OnViewPropertyChanged);

        _unloadedDisposable.Disposable = Observable
            .FromEventPattern<RoutedEventHandler, RoutedEventArgs>(h => Unloaded += h, h => Unloaded -= h)
            .Take(1)
            .Subscribe(_ => OnUnloadedReactive());

        UpdateViewState();
    }

    /// <summary>Stops tracking the view and releases the unload subscription.</summary>
    private void OnUnloadedReactive()
    {
        _descriptor?.RemoveValueChanged(this, OnViewPropertyChanged);
        _descriptor = null;
        _unloadedDisposable.Disposable = null;
    }

    /// <summary>Refreshes the visual state when the assigned WPF view changes.</summary>
    /// <param name="sender">The object that reported the change. The handler reads its own view.</param>
    /// <param name="e">The event data, which the handler does not read.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnViewPropertyChanged(object? sender, EventArgs e) => UpdateViewState();

    /// <summary>Selects grid styling for a grid view and default styling for any other view.</summary>
    private void UpdateViewState()
    {
        var viewState =
            View is System.Windows.Controls.GridView ? ListViewViewState.GridView : ListViewViewState.Default;
        SetCurrentValue(ViewStateProperty, viewState);
    }
}
