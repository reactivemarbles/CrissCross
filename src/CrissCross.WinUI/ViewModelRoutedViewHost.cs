// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Displays the WinUI view for the active route and preserves resolved views for back navigation.</summary>
/// <remarks>Register the host with <c>SetMainNavigationHost</c> and use it on its UI thread.</remarks>
[DebuggerDisplay("ViewModelRoutedViewHost: {HostName}")]
public partial class ViewModelRoutedViewHost : ContentControl, IResolvedViewModelRoutedViewHost, IDisposable
{
    /// <summary>Identifies the <see cref="CanNavigateBack"/> dependency property.</summary>
    public static readonly DependencyProperty CanNavigateBackProperty = DependencyProperty.Register(
        nameof(CanNavigateBack),
        typeof(bool?),
        typeof(ViewModelRoutedViewHost),
        new(false));

    /// <summary>Identifies the <see cref="HostName"/> dependency property.</summary>
    public static readonly DependencyProperty HostNameProperty = DependencyProperty.Register(
        nameof(HostName),
        typeof(string),
        typeof(ViewModelRoutedViewHost),
        new(string.Empty));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(ViewModelRoutedViewHost),
        new(true, static (host, _) => ((ViewModelRoutedViewHost)host).UpdateBackState()));

    /// <summary>Identifies the <see cref="NavigationTransitions"/> dependency property.</summary>
    public static readonly DependencyProperty NavigationTransitionsProperty = DependencyProperty.Register(
        nameof(NavigationTransitions),
        typeof(TransitionCollection),
        typeof(ViewModelRoutedViewHost),
        new(null));

    /// <summary>Explains the limitations of dynamic ReactiveUI lookup.</summary>
    private const string RuntimeLookupMessage = "Runtime view lookup may require members removed by trimming or native AOT.";

    /// <summary>Counts both the current entry and the nearest previous entry.</summary>
    private const int PreviousEntryOffset = 2;

    /// <summary>Publishes the availability of back navigation.</summary>
    private readonly Signal<bool?> _canNavigateBack = new();

    /// <summary>Publishes the view model after navigation commits.</summary>
    private readonly Signal<INotifiyRoutableViewModel> _currentViewModel = new();

    /// <summary>Stores the resolved route entries in journal order.</summary>
    private readonly List<NavigationEntry> _history = [];

    /// <summary>Subscribes to the current registration's navigation responses.</summary>
    private IDisposable? _resultSubscription;

    /// <summary>Publishes navigation responses when the outgoing view handles them directly.</summary>
    private Signal<IViewModelNavigatingEventArgs>? _navigationResults;

    /// <summary>Tracks the visible entry even when the journal has been cleared.</summary>
    private NavigationEntry? _current;

    /// <summary>Identifies the request that can currently commit.</summary>
    private ViewModelNavigatingEventArgs? _pending;

    /// <summary>Indicates whether the pending request will replace the journal.</summary>
    private bool _resetHistory;

    /// <summary>Indicates whether a navigation request is currently being published.</summary>
    private bool _isNavigating;

    /// <summary>Indicates whether the host has released its resources.</summary>
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    public ViewModelRoutedViewHost()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        SetValue(NavigationTransitionsProperty, new TransitionCollection { new EntranceThemeTransition() });
    }

    /// <summary>Gets or sets the locator for requests that supply a view model without a resolved view.</summary>
    public IViewLocator? ViewLocator { get; set; } = AppLocator.Current.GetService<IViewLocator>();

    /// <inheritdoc/>
    public bool? CanNavigateBack
    {
        get => (bool?)GetValue(CanNavigateBackProperty);
        set => SetValue(CanNavigateBackProperty, value);
    }

    /// <inheritdoc/>
    public IObservable<bool?> CanNavigateBackObservable => _canNavigateBack;

    /// <inheritdoc/>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => _currentViewModel;

    /// <inheritdoc/>
    public string HostName
    {
        get => (string)GetValue(HostNameProperty);
        set => SetValue(HostNameProperty, value);
    }

    /// <inheritdoc/>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the observable list of view model types in the route history.</summary>
    /// <remarks>Use the host navigation and history methods to update the journal.</remarks>
    public ObservableCollection<Type?> NavigationStack { get; } = [];

    /// <summary>Gets the WinUI transitions used for routed content. The default is an entrance transition.</summary>
    public TransitionCollection? NavigationTransitions => (TransitionCollection?)GetValue(NavigationTransitionsProperty);

    /// <inheritdoc/>
    public bool RequiresSetup => !_disposed;

    /// <inheritdoc/>
    public void Setup()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(HostName);

        _resultSubscription?.Dispose();
        _ = ViewModelRoutedViewHostMixins.ResultNavigating.TryGetValue(HostName, out _navigationResults);
        _resultSubscription = _navigationResults?.Subscribe(CompleteNavigation);
    }

    /// <inheritdoc/>
    public void ClearHistory()
    {
        _history.Clear();
        NavigationStack.Clear();
        UpdateBackState();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => NavigateTyped(viewModel, contract, parameter, resetHistory: false);

    /// <inheritdoc/>
    [RequiresDynamicCode(RuntimeLookupMessage)]
    [RequiresUnreferencedCode(RuntimeLookupMessage)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateUntyped(viewModel, contract, parameter, resetHistory: false);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(NavigationResolution resolution) => NavigateResolved(resolution, resetHistory: false);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => NavigateTyped(viewModel, contract, parameter, resetHistory: true);

    /// <inheritdoc/>
    [RequiresDynamicCode(RuntimeLookupMessage)]
    [RequiresUnreferencedCode(RuntimeLookupMessage)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateUntyped(viewModel, contract, parameter, resetHistory: true);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(NavigationResolution resolution) => NavigateResolved(resolution, resetHistory: true);

    /// <inheritdoc/>
    public IRxObject? NavigateBack(object? parameter = null)
    {
        if (NavigateBackIsEnabled != true || _history.Count < PreviousEntryOffset)
        {
            return null;
        }

        var previous = _history[^PreviousEntryOffset];
        if (_isNavigating)
        {
            _ = DispatcherQueue.TryEnqueue(() => NavigateBack(parameter));
        }
        else
        {
            NavigateCore(previous.ViewModel, previous.View, NavigationType.Back, parameter, resetHistory: false);
        }

        return previous.ViewModel;
    }

    /// <inheritdoc/>
    public void Refresh()
    {
        if (_disposed)
        {
            return;
        }

        if (Content is null && _current is { } current)
        {
            Content = current.View;
        }

        if (NavigateBackIsEnabled != false)
        {
            return;
        }

        while (_history.Count > 1)
        {
            _history.RemoveAt(0);
            NavigationStack.RemoveAt(0);
        }
    }

    /// <summary>Unregisters the host and releases the navigation journal and subscriptions.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Disconnects the route without disposing the visible view or its history.</summary>
    internal void Unregister()
    {
        _resultSubscription?.Dispose();
        _resultSubscription = null;
        _navigationResults = null;
        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(this);
    }

    /// <summary>Releases the host's navigation resources.</summary>
    /// <param name="disposing">Whether managed resources should be disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _disposed)
        {
            return;
        }

        _disposed = true;
        Unregister();
        _canNavigateBack.Dispose();
        _currentViewModel.Dispose();
        _history.Clear();
        NavigationStack.Clear();
        _current = null;
        Content = null;
    }

    /// <summary>Delivers committed route notifications through the CrissCross lifecycle.</summary>
    /// <param name="args">The committed route.</param>
    /// <param name="previous">The outgoing view.</param>
    private static void NotifyNavigation(ViewModelNavigationEventArgs args, IViewFor? previous)
    {
        var viewHandlesFrom = previous is INotifiyNavigation { ISetupNavigatedFrom: true };
        var viewHandlesTo = args.View is INotifiyNavigation { ISetupNavigatedTo: true };
        if (viewHandlesFrom || viewHandlesTo)
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(args);
        }

        if (!viewHandlesFrom)
        {
            args.From?.WhenNavigatedFrom(args);
        }

        if (viewHandlesTo)
        {
            return;
        }

        args.To?.WhenNavigatedTo(args, ViewModelRoutedViewHostMixins.GetCurrentViewDisposable(args));
    }

    /// <summary>Resolves a view from a statically known view model type.</summary>
    /// <typeparam name="TViewModel">The concrete view model type.</typeparam>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The registered view contract.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    private void NavigateTyped<TViewModel>(TViewModel viewModel, string? contract, object? parameter, bool resetHistory)
        where TViewModel : class, IRxObject
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        NavigateCore(viewModel, ViewLocator?.ResolveView(viewModel, contract), NavigationType.New, parameter, resetHistory);
    }

    /// <summary>Resolves a view using the runtime type of a supplied view model.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The registered view contract.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    [RequiresDynamicCode(RuntimeLookupMessage)]
    [RequiresUnreferencedCode(RuntimeLookupMessage)]
    private void NavigateUntyped(IRxObject viewModel, string? contract, object? parameter, bool resetHistory)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        NavigateCore(viewModel, ViewLocator?.ResolveView((object)viewModel, contract), NavigationType.New, parameter, resetHistory);
    }

    /// <summary>Starts a request that already contains a resolved WinUI view.</summary>
    /// <param name="resolution">The resolved view model and view.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    private void NavigateResolved(NavigationResolution resolution, bool resetHistory)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        NavigateCore(resolution.ViewModel, resolution.View, NavigationType.New, resolution.Parameter, resetHistory);
    }

    /// <summary>Publishes a pending request and serializes navigation initiated by notification handlers.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="view">The resolved view.</param>
    /// <param name="type">The direction of navigation.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    /// <exception cref="ArgumentException">The resolved view is not a WinUI element.</exception>
    private void NavigateCore(IRxObject viewModel, IViewFor? view, NavigationType type, object? parameter, bool resetHistory)
    {
        if (_disposed || _navigationResults is null || view is null)
        {
            return;
        }

        if (view is not UIElement)
        {
            throw new ArgumentException("The resolved view must be a WinUI UIElement.", nameof(view));
        }

        if (_isNavigating)
        {
            _ = DispatcherQueue.TryEnqueue(() => NavigateCore(viewModel, view, type, parameter, resetHistory));
            return;
        }

        var request = new ViewModelNavigatingEventArgs(_current?.ViewModel, viewModel, type, view, HostName, parameter);
        _isNavigating = true;
        _pending = request;
        _resetHistory = resetHistory;
        try
        {
            PublishNavigating(request);
        }
        finally
        {
            _pending = null;
            _isNavigating = false;
        }
    }

    /// <summary>Delivers the pending request through the outgoing view or its view model.</summary>
    /// <param name="request">The pending request.</param>
    private void PublishNavigating(ViewModelNavigatingEventArgs request)
    {
        if (_current?.View is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(request);
            return;
        }

        _current?.ViewModel.WhenNavigating(request);
        _navigationResults?.OnNext(request);
    }

    /// <summary>Commits the display and history only after a request has been accepted.</summary>
    /// <param name="request">The result of the pending request.</param>
    private void CompleteNavigation(IViewModelNavigatingEventArgs request)
    {
        if (!ReferenceEquals(request, _pending) || request.Cancel || request.To is not IRxObject target || request.View is not UIElement)
        {
            return;
        }

        _pending = null;
        var previous = _current;
        var type = request.NavigationType;
        if (type == NavigationType.Back && _history.Count < PreviousEntryOffset)
        {
            return;
        }

        var entry = new NavigationEntry(target, request.View);
        DisplayEntry(entry);
        _current = entry;
        UpdateHistory(entry, type);
        UpdateBackState();
        _currentViewModel.OnNext(target);
        NotifyNavigation(new(previous?.ViewModel, target, type, entry.View, HostName, request.NavigationParameter), previous?.View);
    }

    /// <summary>Binds and displays the resolved view using its transition preference.</summary>
    /// <param name="entry">The route to display.</param>
    private void DisplayEntry(NavigationEntry entry)
    {
        entry.View.ViewModel = entry.ViewModel;
        ContentTransitions = Attribute.IsDefined(entry.View.GetType(), typeof(DisableAnimationAttribute)) ? null : NavigationTransitions;
        Content = entry.View;
    }

    /// <summary>Applies the committed change to the route journal and its public type projection.</summary>
    /// <param name="entry">The displayed route.</param>
    /// <param name="type">The direction in which the journal moved.</param>
    private void UpdateHistory(NavigationEntry entry, NavigationType type)
    {
        if (type == NavigationType.Back)
        {
            _history.RemoveAt(_history.Count - 1);
            NavigationStack.RemoveAt(NavigationStack.Count - 1);
            return;
        }

        if (_resetHistory)
        {
            _history.Clear();
            NavigationStack.Clear();
        }

        _history.Add(entry);
        NavigationStack.Add(entry.ViewModel.GetType());
    }

    /// <summary>Publishes the enabled back state when its value changes.</summary>
    private void UpdateBackState()
    {
        if (_disposed)
        {
            return;
        }

        var canNavigateBack = NavigateBackIsEnabled == true && _history.Count > 1;
        if (CanNavigateBack == canNavigateBack)
        {
            return;
        }

        CanNavigateBack = canNavigateBack;
        _canNavigateBack.OnNext(canNavigateBack);
    }

    /// <summary>Stores the exact view and view model selected for a journal entry.</summary>
    /// <param name="ViewModel">The routed view model.</param>
    /// <param name="View">The resolved WinUI view.</param>
    private sealed record NavigationEntry(IRxObject ViewModel, IViewFor View);
}
