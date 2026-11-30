// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Resolves and displays views for routed view models and keeps a history for backward navigation.</summary>
/// <seealso cref="RoutedViewHost" />
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHost: {ViewLocator}")]
public class ViewModelRoutedViewHost : TransitioningContentControl, IResolvedViewModelRoutedViewHost, IDisposable
{
    /// <summary>The dependency property for <see cref="CanNavigateBack"/>.</summary>
    public static readonly DependencyProperty CanNavigateBackProperty = DependencyProperty.Register(
        nameof(CanNavigateBack),
        typeof(bool?),
        typeof(ViewModelRoutedViewHost),
        new(false));

    /// <summary>The dependency property for <see cref="HostName"/>.</summary>
    public static readonly DependencyProperty HostNameProperty = DependencyProperty.Register(
        nameof(HostName),
        typeof(string),
        typeof(ViewModelRoutedViewHost),
        new(string.Empty));

    /// <summary>The dependency property for <see cref="NavigateBackIsEnabled"/>.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(ViewModelRoutedViewHost),
        new(true));

    /// <summary>The offset from the end of the stack to the previous entry.</summary>
    private const int PreviousEntryOffset = 2;

    /// <summary>Publishes changes in whether the history contains a previous entry.</summary>
    private readonly Signal<bool?> _canNavigateBackSubject = new();

    /// <summary>Publishes the view model selected when navigation completes.</summary>
    private readonly Signal<INotifiyRoutableViewModel> _currentViewModel = new();

    /// <summary>Holds the active view model used when sending navigation notifications.</summary>
    private IRxObject? _activeViewModel;

    /// <summary>Holds the resolved view to display when navigation completes.</summary>
    private IViewFor? _currentView;

    /// <summary>Holds the view in place before the latest forward navigation.</summary>
    private IViewFor? _lastView;

    /// <summary>Tracks whether the pending request navigates back instead of adding a history entry.</summary>
    private bool _navigateBack;

    /// <summary>Tracks whether to clear the history when the pending request completes.</summary>
    private bool _resetStack;

    /// <summary>Holds the destination view model for the current navigation request.</summary>
    private IRxObject? _toViewModel;

    /// <summary>Records whether disposal has started so cleanup runs only once.</summary>
    private int _disposedValue;

    /// <summary>Stores the navigation result subscription.</summary>
    private IDisposable? _navigationResultSubscription;

    /// <summary>Initializes a new instance of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    public ViewModelRoutedViewHost()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        ViewLocator = AppLocator.Current.GetService<IViewLocator>();
        _ = CurrentViewModel.Subscribe(vm =>
        {
            if (vm is IRxObject && !_navigateBack)
            {
                _activeViewModel = vm as IRxObject;
                NavigationStack.Add(_activeViewModel?.GetType());
            }

            if (_currentView is not null)
            {
                Content = _currentView;
            }

            CanNavigateBack = NavigationStack?.Count > 1;
            _canNavigateBackSubject.OnNext(CanNavigateBack);
        });
    }

    /// <summary>Gets or sets the view  AppLocator.</summary>
    /// <value>
    /// The view  AppLocator.
    /// </value>
    public IViewLocator? ViewLocator { get; set; }

    /// <summary>Gets or sets a value indicating whether the history has a previous entry.</summary>
    public bool? CanNavigateBack
    {
        get => (bool?)GetValue(CanNavigateBackProperty);
        set => SetValue(CanNavigateBackProperty, value);
    }

    /// <summary>Gets an observable that reports whether the history has a previous entry.</summary>
    public IObservable<bool?> CanNavigateBackObservable => _canNavigateBackSubject;

    /// <summary>Gets an observable that publishes the view model selected by navigation.</summary>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => _currentViewModel.Publish().RefCount();

    /// <summary>Gets or sets the name of the host.</summary>
    /// <value>
    /// The name of the host.
    /// </value>
    public string HostName
    {
        get => (string)GetValue(HostNameProperty);
        set => SetValue(HostNameProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the host permits backward navigation.</summary>
    /// <value>True to permit backward navigation, or false or null to block it. The default is true.</value>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the observable collection of view model types in the navigation history.</summary>
    public ObservableCollection<Type?> NavigationStack { get; } = [];

    /// <summary>Gets a value indicating whether this host requires setup before it can receive requests.</summary>
    /// <value>Always true.</value>
    public bool RequiresSetup => true;

    /// <summary>Clears the history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => NavigationStack.Clear();

    /// <summary>Navigates to a view model resolved by type, using the request's view contract and parameter.</summary>
    /// <typeparam name="T">The view model type to resolve.</typeparam>
    /// <param name="request">The typed navigation request.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(NavigationKeyRequest<T> request)
        where T : class, IRxObject => InternalNavigate<T>(request.Options.Contract, request.Options.Parameter);

    /// <summary>Navigates a view model instance whose type is known at compile time.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel)
        where T : class, IRxObject => Navigate((IRxObject)viewModel);

    /// <summary>Navigates a view model instance with request options.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model.</param>
    /// <param name="options">The navigation options.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, NavigationRequestOptions options)
        where T : class, IRxObject => Navigate((IRxObject)viewModel, options);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject => Navigate((IRxObject)viewModel, contract, parameter);

    /// <summary>Navigates the ViewModel contract.</summary>
    /// <param name="viewModel">The view model.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel) => Navigate(viewModel, null, null);

    /// <summary>Navigates the supplied view model with request options.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="options">The navigation options.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, NavigationRequestOptions options) =>
        Navigate(viewModel, options.Contract, options.Parameter);

    /// <inheritdoc />
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) =>
        InternalNavigate(viewModel, contract, parameter);

    /// <summary>Navigates the resolved ViewModel/View pair.</summary>
    /// <param name="resolution">The resolved navigation pair.</param>
    public void Navigate(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        InternalNavigate(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Navigates to a view model resolved by type and clears the history when navigation completes.</summary>
    /// <typeparam name="T">The view model type to resolve.</typeparam>
    /// <param name="request">The typed navigation request.</param>
    public void NavigateAndReset<T>(NavigationKeyRequest<T> request)
        where T : class, IRxObject
    {
        _resetStack = true;
        InternalNavigate<T>(request.Options.Contract, request.Options.Parameter);
    }

    /// <summary>Navigates a view model instance whose type is known at compile time and resets history.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<T>(T viewModel)
        where T : class, IRxObject => NavigateAndReset((IRxObject)viewModel);

    /// <summary>Navigates a view model instance with request options and resets history.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model.</param>
    /// <param name="options">The navigation options.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<T>(T viewModel, NavigationRequestOptions options)
        where T : class, IRxObject => NavigateAndReset((IRxObject)viewModel, options);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject => NavigateAndReset((IRxObject)viewModel, contract, parameter);

    /// <summary>Navigates to the supplied view model using its default view and clears the history.</summary>
    /// <param name="viewModel">The view model.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel) => NavigateAndReset(viewModel, null, null);

    /// <summary>Navigates the supplied view model with request options and resets history.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="options">The navigation options.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, NavigationRequestOptions options) =>
        NavigateAndReset(viewModel, options.Contract, options.Parameter);

    /// <inheritdoc />
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter)
    {
        _resetStack = true;
        InternalNavigate(viewModel, contract, parameter);
    }

    /// <summary>Navigates the resolved ViewModel/View pair and resets history.</summary>
    /// <param name="resolution">The resolved navigation pair.</param>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        _resetStack = true;
        InternalNavigate(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Requests navigation to the previous history entry when backward navigation is enabled and available.</summary>
    /// <param name="parameter">Optional data passed to the destination view model in the navigation notification.</param>
    /// <returns>The view model resolved for the previous entry, or the existing destination if no request was made. May be null.</returns>
    public IRxObject? NavigateBack(object? parameter = null)
    {
        if (NavigateBackIsEnabled == true && CanNavigateBack == true && NavigationStack.Count > 1)
        {
            _navigateBack = true;

            // Get the previous View
            var count = NavigationStack.Count - PreviousEntryOffset;
            _toViewModel = AppLocator.Current.GetService(NavigationStack[count]) as IRxObject;

            var ea = new ViewModelNavigatingEventArgs(
                _activeViewModel,
                _toViewModel,
                NavigationType.Back,
                _lastView,
                HostName,
                parameter);
            if (_currentView is INotifiyNavigation { ISetupNavigating: true })
            {
                ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
            }
            else
            {
                PublishNavigating(ea);
            }
        }

        CanNavigateBack = NavigationStack.Count > 1;
        _canNavigateBackSubject.OnNext(CanNavigateBack);
        return _toViewModel;
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        Setup();
        base.OnApplyTemplate();
    }

    /// <summary>Refreshes this instance.</summary>
    public void Refresh()
    {
        // Keep existing view
        if (Content is null && _currentView is not null)
        {
            Content = _currentView;
        }

        if (NavigateBackIsEnabled != false)
        {
            return;
        }

        // cleanup while Navigation Back is disabled
        while (NavigationStack.Count > 1)
        {
            NavigationStack.RemoveAt(0);
        }
    }

    /// <summary>Setups this instance.</summary>
    /// <exception cref="ArgumentNullException">Navigation Host Name not set.</exception>
    /// <exception cref="ArgumentException">Thrown when <c>string.IsNullOrWhiteSpace(HostName)</c>.</exception>
    public void Setup()
    {
#if NET8_0_OR_GREATER
        ArgumentException.ThrowIfNullOrWhiteSpace(HostName);
#else
        if (string.IsNullOrWhiteSpace(HostName))
        {
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(HostName));
        }
#endif

        if (!ViewModelRoutedViewHostMixins.ResultNavigating.TryGetValue(HostName, out var resultNavigating))
        {
            return;
        }

        _navigationResultSubscription?.Dispose();

        // requested should return result here
        _navigationResultSubscription = resultNavigating
            .DistinctUntilChanged()
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(HandleNavigating);
    }

    /// <summary>Unregisters the host and releases its navigation subscriptions and signals.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Marks the host as disposed and releases its navigation resources on explicit disposal.</summary>
    /// <param name="disposing">True to unregister the host and release its navigation resources; otherwise, false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(this);
        _navigationResultSubscription?.Dispose();
        _canNavigateBackSubject.Dispose();
        _currentViewModel.Dispose();
    }

    /// <summary>Handles a navigation result.</summary>
    /// <param name="args">The navigation arguments.</param>
    private void HandleNavigating(IViewModelNavigatingEventArgs args)
    {
        var fromView = _currentView as INotifiyNavigation;
        if (fromView?.ISetupNavigating == false || fromView?.ISetupNavigating is null)
        {
            _activeViewModel?.WhenNavigating(args);
        }

        if (!args.Cancel)
        {
            CompleteNavigation(args, fromView);
        }

        CanNavigateBack = NavigationStack.Count > 1;
        _canNavigateBackSubject.OnNext(CanNavigateBack);
        _resetStack = false;
        _navigateBack = false;
    }

    /// <summary>Completes a navigation that was not canceled.</summary>
    /// <param name="args">The navigation arguments.</param>
    /// <param name="fromView">The view being navigated from.</param>
    private void CompleteNavigation(IViewModelNavigatingEventArgs args, INotifiyNavigation? fromView)
    {
        var eventArgs = new ViewModelNavigationEventArgs(
            _activeViewModel,
            _toViewModel,
            _navigateBack ? NavigationType.Back : NavigationType.New,
            args.View,
            HostName,
            args.NavigationParameter);
        var toView = args.View as INotifiyNavigation;
        var currentViewModel = _activeViewModel;
        _toViewModel ??= args.View?.ViewModel as IRxObject;
        var targetViewModel = _toViewModel;

        UpdateNavigationStack();
        NotifyNavigation(eventArgs, toView, fromView, currentViewModel, targetViewModel);
    }

    /// <summary>Notifies views and view models about completed navigation.</summary>
    /// <param name="eventArgs">The completed navigation event.</param>
    /// <param name="toView">The target view.</param>
    /// <param name="fromView">The source view.</param>
    /// <param name="currentViewModel">The source view model.</param>
    /// <param name="targetViewModel">The target view model.</param>
    private void NotifyNavigation(
        ViewModelNavigationEventArgs eventArgs,
        INotifiyNavigation? toView,
        INotifiyNavigation? fromView,
        IRxObject? currentViewModel,
        IRxObject? targetViewModel)
    {
        NavigationNotification.NotifyViews(eventArgs, toView, fromView);
        NotifyNavigatedTo(eventArgs, toView, targetViewModel);
        NavigationNotification.NotifyFrom(eventArgs, fromView, currentViewModel);
    }

    /// <summary>Notifies the target view model when the target view does not handle navigation.</summary>
    /// <param name="eventArgs">The completed navigation event.</param>
    /// <param name="toView">The target view.</param>
    /// <param name="targetViewModel">The target view model.</param>
    private void NotifyNavigatedTo(
        ViewModelNavigationEventArgs eventArgs,
        INotifiyNavigation? toView,
        IRxObject? targetViewModel)
    {
        if (toView?.ISetupNavigatedTo == true)
        {
            return;
        }

        targetViewModel?.WhenNavigatedTo(eventArgs, GetCurrentViewDisposable());
    }

    /// <summary>Updates the navigation stack and active view model.</summary>
    private void UpdateNavigationStack()
    {
        if (_navigateBack)
        {
            NavigateBackInStack();
            return;
        }

        if (_toViewModel is not null && _resetStack)
        {
            NavigationStack.Clear();
            _currentViewModel.OnNext(_toViewModel);
            return;
        }

        if (_toViewModel is null || _currentView is null)
        {
            return;
        }

        _currentViewModel.OnNext(_toViewModel);
    }

    /// <summary>Updates the navigation stack after backward navigation.</summary>
    private void NavigateBackInStack()
    {
        NavigationStack.RemoveAt(NavigationStack.Count - 1);
        if (_toViewModel is null)
        {
            return;
        }

        _currentView = ViewLocator?.ResolveView(_toViewModel);
        _currentViewModel.OnNext(_toViewModel);
        foreach (var host in ViewModelRoutedViewHostMixins.NavigationHost)
        {
            if (host.Key != HostName)
            {
                host.Value.Refresh();
            }
        }
    }

    /// <summary>Resolves a registered view model by type and contract and starts navigation.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="contract">The navigation contract.</param>
    /// <param name="parameter">The navigation parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void InternalNavigate<T>(string? contract, object? parameter)
        where T : class, IRxObject => InternalNavigate(AppLocator.Current.GetService<T>(contract), contract, parameter);

    /// <summary>Runs typed navigation for a supplied view model instance.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The navigation contract.</param>
    /// <param name="parameter">The navigation parameter.</param>
    private void InternalNavigate<T>(T? viewModel, string? contract, object? parameter)
        where T : class, IRxObject
    {
        _toViewModel = viewModel;
        _lastView = _currentView;

        _currentView = viewModel is null
            ? ViewLocator?.ResolveView<T>(contract)
            : ViewLocator?.ResolveView<T>(viewModel, contract);
        if (_currentView is not null)
        {
            _currentView.ViewModel = _toViewModel;
        }

        var ea = new ViewModelNavigatingEventArgs(
            _activeViewModel,
            _toViewModel,
            NavigationType.New,
            _currentView,
            HostName,
            parameter);

        if (_currentView is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
        }
        else
        {
            PublishNavigating(ea);
        }
    }

    /// <summary>Resolves a view for the supplied view model and sends the navigating notification.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The navigation contract.</param>
    /// <param name="parameter">The navigation parameter.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    private void InternalNavigate(IRxObject viewModel, string? contract, object? parameter)
    {
        _toViewModel = viewModel;
        _lastView = _currentView;

        _currentView = ViewLocator?.ResolveView(_toViewModel, contract);

        var ea = new ViewModelNavigatingEventArgs(
            _activeViewModel,
            _toViewModel,
            NavigationType.New,
            _currentView,
            HostName,
            parameter);

        if (_currentView is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
        }
        else
        {
            PublishNavigating(ea);
        }
    }

    /// <summary>Sets the view model on an already resolved view and sends the navigating notification.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="view">The resolved view.</param>
    /// <param name="parameter">The navigation parameter.</param>
    private void InternalNavigate(IRxObject viewModel, IViewFor view, object? parameter)
    {
        _toViewModel = viewModel;
        _lastView = _currentView;
        _currentView = view;
        _currentView.ViewModel = viewModel;

        var ea = new ViewModelNavigatingEventArgs(
            _activeViewModel,
            _toViewModel,
            NavigationType.New,
            _currentView,
            HostName,
            parameter);

        if (_currentView is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
        }
        else
        {
            PublishNavigating(ea);
        }
    }

    /// <summary>Gets the disposable collection for this navigation host.</summary>
    /// <returns>The host disposable collection.</returns>
    private CompositeDisposable GetCurrentViewDisposable()
    {
        if (ViewModelRoutedViewHostMixins.CurrentViewDisposable.TryGetValue(HostName, out var disposable))
        {
            return disposable;
        }

        disposable = [];
        ViewModelRoutedViewHostMixins.CurrentViewDisposable[HostName] = disposable;
        return disposable;
    }

    /// <summary>Publishes pending navigation when this host has been registered.</summary>
    /// <param name="eventArgs">The pending navigation event.</param>
    private void PublishNavigating(IViewModelNavigatingEventArgs eventArgs)
    {
        if (!ViewModelRoutedViewHostMixins.ResultNavigating.TryGetValue(HostName, out var resultNavigating))
        {
            return;
        }

        resultNavigating.OnNext(eventArgs);
    }
}
