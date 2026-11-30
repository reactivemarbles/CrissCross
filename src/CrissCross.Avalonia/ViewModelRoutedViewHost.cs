// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Avalonia;
using Avalonia.Layout;
using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Hosts routed view model navigation content.</summary>
/// <remarks>
/// A navigation request resolves a view for a view model and publishes it under the host name.
/// Call <see cref="Setup"/> so that the host handles the results. A listener may cancel a request before the host completes it.
/// The host keeps a history of view model types for back navigation.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHost: {ViewLocator}")]
public class ViewModelRoutedViewHost : ReactiveTransitioningContentControl, IResolvedViewModelRoutedViewHost
{
    /// <summary>Identifies the <see cref="CanNavigateBack"/> styled property.</summary>
    public static readonly StyledProperty<bool?> CanNavigateBackProperty = AvaloniaProperty.Register<
        ViewModelRoutedViewHost,
        bool?
    >(nameof(CanNavigateBack));

    /// <summary>Identifies the <see cref="HostName"/> styled property.</summary>
    public static readonly StyledProperty<string?> HostNameProperty = AvaloniaProperty.Register<
        ViewModelRoutedViewHost,
        string?
    >(nameof(HostName));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> styled property.</summary>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = AvaloniaProperty.Register<
        ViewModelRoutedViewHost,
        bool?
    >(nameof(NavigateBackIsEnabled));

    /// <summary>The offset from the end of the stack to the previous entry.</summary>
    private const int PreviousEntryOffset = 2;

    /// <summary>Publishes changes to whether back navigation is possible.</summary>
    private readonly Signal<bool?> _canNavigateBackSubject = new();

    /// <summary>Stores the resolved views in the same order as the public navigation stack.</summary>
    private readonly List<IViewFor?> _navigationViews = [];

    /// <summary>Publishes each view model that becomes current.</summary>
    private readonly Signal<INotifiyRoutableViewModel> _currentViewModel = new();

    /// <summary>The view model that the latest forward navigation made active.</summary>
    private IRxObject? _activeViewModel;

    /// <summary>The view for the current or pending navigation.</summary>
    private IViewFor? _currentView;

    /// <summary>The view that was current before the latest forward navigation request.</summary>
    private IViewFor? _lastView;

    /// <summary>Whether the pending navigation goes back.</summary>
    private bool _navigateBack;

    /// <summary>Whether the pending navigation clears the history.</summary>
    private bool _resetStack;

    /// <summary>The target view model of the latest navigation request.</summary>
    private IRxObject? _toViewModel;

    /// <summary>Stores the navigation result subscription.</summary>
    private IDisposable? _navigationResultSubscription;

    /// <summary>Set to 1 after disposal starts, so that disposal runs only once.</summary>
    private int _disposedValue;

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
                _navigationViews.Add(_currentView);
            }

            if (_currentView is not null)
            {
                Content = _currentView;
            }

            CanNavigateBack = NavigationStack?.Count > 1;
            _canNavigateBackSubject.OnNext(CanNavigateBack);
        });
    }

    /// <summary>Gets or sets the view locator, which finds the view for a view model.</summary>
    /// <value>
    /// The view locator. It starts as the one registered with the application locator, or <see langword="null"/> if none is registered.
    /// </value>
    public IViewLocator? ViewLocator { get; set; }

    /// <summary>Gets or sets a value indicating whether the history holds an earlier entry to go back to.</summary>
    /// <value><c>true</c> if the history has more than one entry; otherwise, <c>false</c> or <see langword="null"/>. The host updates it during navigation.</value>
    public bool? CanNavigateBack
    {
        get => GetValue(CanNavigateBackProperty)!;
        set => SetValue(CanNavigateBackProperty, value);
    }

    /// <summary>Gets a stream that reports whether back navigation is possible.</summary>
    /// <value>
    /// A stream that sends a value when the host updates <see cref="CanNavigateBack"/> during navigation.
    /// </value>
    public IObservable<bool?> CanNavigateBackObservable => _canNavigateBackSubject;

    /// <summary>Gets a stream of the view models that become current.</summary>
    /// <value>
    /// A shared stream that sends each view model that becomes current.
    /// </value>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => _currentViewModel.Publish().RefCount();

    /// <summary>Gets or sets the name of the host, which identifies it for navigation.</summary>
    /// <value>
    /// The name of the host, or an empty string when none is set. Navigation uses <see cref="Name"/> when this value is blank.
    /// </value>
    public string HostName
    {
        get => GetValue(HostNameProperty) ?? string.Empty;
        set => SetValue(HostNameProperty, value);
    }

    /// <summary>Gets or sets the name of the styled element.</summary>
    /// <remarks>
    /// An element's name is used to uniquely identify an element within the element's name
    /// scope. Once the element is added to a logical tree, its name cannot be changed.
    /// </remarks>
    public new string Name
    {
        get => base.Name!;
        set => base.Name = value;
    }

    /// <summary>Gets or sets a value indicating whether back navigation is enabled.</summary>
    /// <value>
    ///   <c>true</c> if back navigation is enabled; otherwise, <c>false</c> or <see langword="null"/>. The default is <see langword="null"/>.
    ///   <see cref="NavigateBack"/> requires <c>true</c>. <see cref="Refresh"/> trims the history only when the value is <c>false</c>.
    /// </value>
    public bool? NavigateBackIsEnabled
    {
        get => GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the navigation stack, which is the history of visited view models.</summary>
    /// <value>
    /// The view model types in visit order. The last entry is the newest.
    /// </value>
    public ObservableCollection<Type?> NavigationStack { get; } = [];

    /// <summary>Gets a value indicating whether the host needs a call to <see cref="Setup"/>.</summary>
    /// <value>
    /// Always <c>true</c>.
    /// </value>
    public bool RequiresSetup => true;

    /// <summary>Gets the type by which the element is styled.</summary>
    /// <remarks>
    /// Usually controls are styled by their own type, but there are instances where you want
    /// an element to be styled by its base type, e.g. creating SpecialButton that
    /// derives from Button and adds extra functionality but is still styled as a regular
    /// Button. Override this property to change the style for a control class, returning the
    /// type that you wish the elements to be styled as.
    /// </remarks>
    protected override Type StyleKeyOverride => typeof(ReactiveTransitioningContentControl);

    /// <summary>Clears the navigation history. The view on screen does not change, and no back navigation notice is sent.</summary>
    public void ClearHistory()
    {
        NavigationStack.Clear();
        _navigationViews.Clear();
    }

    /// <summary>Navigates a view model instance whose type is known at compile time.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The name that picks one of several views for the view model, or <see langword="null"/> for the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject => NavigateTyped(viewModel, contract, parameter);

    /// <summary>Navigates to a view model instance, finding its view from its runtime type.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The name that picks one of several views for the view model, or <see langword="null"/> for the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateRuntime(viewModel, contract, parameter);

    /// <summary>Navigates to a view model and view pair that has already been resolved.</summary>
    /// <param name="resolution">The resolved view model, view and navigation parameter.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    public void Navigate(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        NavigateResolved(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Navigates a view model instance whose type is known at compile time and resets history.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The name that picks one of several views for the view model, or <see langword="null"/> for the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject
    {
        _resetStack = true;
        NavigateTyped(viewModel, contract, parameter);
    }

    /// <summary>Navigates to a view model instance by its runtime type and resets history.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The name that picks one of several views for the view model, or <see langword="null"/> for the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    [RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter)
    {
        _resetStack = true;
        NavigateRuntime(viewModel, contract, parameter);
    }

    /// <summary>Navigates to a view model and view pair that has already been resolved, and resets history.</summary>
    /// <param name="resolution">The resolved view model, view and navigation parameter.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        _resetStack = true;
        NavigateResolved(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Requests navigation to the previous entry in the history.</summary>
    /// <remarks>
    /// The request happens only when <see cref="NavigateBackIsEnabled"/> and <see cref="CanNavigateBack"/> are <c>true</c> and the history has more than one entry.
    /// The previous view model comes from the application locator.
    /// </remarks>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <returns>
    /// The target view model. When no request is made, it is the target of the latest earlier request. It is <see langword="null"/> when there is no target.
    /// </returns>
    /// <exception cref="ArgumentException">A request is made and neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    public IRxObject? NavigateBack(object? parameter = null)
    {
        if (NavigateBackIsEnabled == true && CanNavigateBack == true && NavigationStack.Count > 1)
        {
            var hostName = ResolveHostName();
            _navigateBack = true;

            // Get the previous View
            var count = NavigationStack.Count - PreviousEntryOffset;
            _toViewModel = AppLocator.Current.GetService(NavigationStack[count]) as IRxObject;

            var ea = new ViewModelNavigatingEventArgs(
                _activeViewModel,
                _toViewModel,
                NavigationType.Back,
                _lastView,
                hostName,
                parameter);
            if (_currentView is INotifiyNavigation { ISetupNavigating: true })
            {
                ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
            }
            else if (ViewModelRoutedViewHostMixins.ResultNavigating.TryGetValue(hostName, out var resultNavigating))
            {
                resultNavigating.OnNext(ea);
            }
        }

        CanNavigateBack = NavigationStack.Count > 1;
        _canNavigateBackSubject.OnNext(CanNavigateBack);
        return _toViewModel;
    }

    /// <summary>Shows the current view again if the content is empty. If back navigation is disabled, it keeps only the newest history entry.</summary>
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
            if (_navigationViews.Count > 1)
            {
                _navigationViews.RemoveAt(0);
            }
        }
    }

    /// <summary>
    /// Starts handling navigation results for this host name on the main thread. A repeat call replaces the earlier subscription.
    /// Nothing is subscribed if no result stream is registered for the name.
    /// </summary>
    /// <exception cref="ArgumentException">The navigation host name is not set, because both <see cref="HostName"/> and <see cref="Name"/> are blank.</exception>
    public void Setup()
    {
        var hostName = ResolveHostName();

        // requested should return result here
        if (!ViewModelRoutedViewHostMixins.ResultNavigating.TryGetValue(hostName, out var resultNavigating))
        {
            return;
        }

        _navigationResultSubscription?.Dispose();

        _navigationResultSubscription = resultNavigating
            .DistinctUntilChanged()
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(e => HandleNavigationResult(e, hostName));
    }

    /// <summary>Releases unmanaged and - optionally - managed resources. It also unregisters this navigation host. Later calls do nothing.</summary>
    /// <param name="disposing">Whether managed resources should also be released.</param>
    protected override void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        base.Dispose(disposing);
        if (!disposing)
        {
            return;
        }

        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(this);
        _navigationResultSubscription?.Dispose();
        _canNavigateBackSubject.Dispose();
        _currentViewModel.Dispose();
        _navigationViews.Clear();
    }

    /// <summary>Refreshes navigation hosts other than the active host.</summary>
    /// <param name="hostName">The active navigation host name.</param>
    private static void RefreshOtherHosts(string hostName)
    {
        foreach (var host in ViewModelRoutedViewHostMixins.NavigationHost.Values)
        {
            if (host.Name == hostName)
            {
                continue;
            }

            host.Refresh();
        }
    }

    /// <summary>Completes a navigation result received from the configured host.</summary>
    /// <param name="e">The navigation result.</param>
    /// <param name="hostName">The navigation host name.</param>
    private void HandleNavigationResult(IViewModelNavigatingEventArgs e, string hostName)
    {
        var fromView = _currentView as INotifiyNavigation;
        if (fromView?.ISetupNavigating != true)
        {
            _activeViewModel?.WhenNavigating(e);
        }

        if (!e.Cancel)
        {
            CompleteNavigation(e, fromView, hostName);
        }

        CanNavigateBack = NavigationStack?.Count > 1;
        _canNavigateBackSubject.OnNext(CanNavigateBack);
        _resetStack = false;
        _navigateBack = false;
    }

    /// <summary>Updates the host and sends completed-navigation notifications.</summary>
    /// <param name="e">The navigation result.</param>
    /// <param name="fromView">The view being left.</param>
    /// <param name="hostName">The navigation host name.</param>
    private void CompleteNavigation(IViewModelNavigatingEventArgs e, INotifiyNavigation? fromView, string hostName)
    {
        var navigationEvent = new ViewModelNavigationEventArgs(
            _activeViewModel,
            _toViewModel,
            _navigateBack ? NavigationType.Back : NavigationType.New,
            e.View,
            hostName,
            e.NavigationParameter);
        var toView = e.View as INotifiyNavigation;
        var callViewModelNavigatedTo = toView?.ISetupNavigatedTo != true;
        var callViewModelNavigatedFrom = fromView?.ISetupNavigatedTo != true;
        var previousViewModel = _activeViewModel;
        _toViewModel ??= e.View?.ViewModel as IRxObject;

        UpdateNavigationState(hostName);

        if (toView?.ISetupNavigatedTo == true || fromView?.ISetupNavigatedFrom == true)
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(navigationEvent);
        }

        NotifyViewModels(
            navigationEvent,
            previousViewModel,
            callViewModelNavigatedTo,
            callViewModelNavigatedFrom,
            hostName);
    }

    /// <summary>Updates navigation history and the active view model.</summary>
    /// <param name="hostName">The navigation host name.</param>
    private void UpdateNavigationState(string hostName)
    {
        if (_navigateBack && _toViewModel is not null)
        {
            RemoveCurrentNavigationEntry();
            _currentView = _navigationViews.Count > 0 ? _navigationViews[^1] : null;
            if (_currentView is not null)
            {
                _currentView.ViewModel = _toViewModel;
            }

            _currentViewModel.OnNext(_toViewModel);
            RefreshOtherHosts(hostName);
        }
        else if (_toViewModel is not null && _resetStack)
        {
            NavigationStack.Clear();
            _navigationViews.Clear();
            _currentViewModel.OnNext(_toViewModel);
        }
        else if (_toViewModel is not null && _currentView is not null)
        {
            _currentViewModel.OnNext(_toViewModel);
        }
    }

    /// <summary>Removes the active entry from both navigation collections.</summary>
    private void RemoveCurrentNavigationEntry()
    {
        var currentIndex = NavigationStack.Count - 1;
        NavigationStack.RemoveAt(currentIndex);
        if (_navigationViews.Count <= currentIndex)
        {
            return;
        }

        _navigationViews.RemoveAt(currentIndex);
    }

    /// <summary>Sends navigation completion callbacks to view models when views do not handle them.</summary>
    /// <param name="navigationEvent">The completed navigation event.</param>
    /// <param name="previousViewModel">The view model being left.</param>
    /// <param name="callNavigatedTo">Whether the destination view model should be notified.</param>
    /// <param name="callNavigatedFrom">Whether the source view model should be notified.</param>
    /// <param name="hostName">The navigation host name.</param>
    private void NotifyViewModels(
        ViewModelNavigationEventArgs navigationEvent,
        IRxObject? previousViewModel,
        bool callNavigatedTo,
        bool callNavigatedFrom,
        string hostName)
    {
        if (callNavigatedTo)
        {
            ref var disposable = ref CollectionsMarshal.GetValueRefOrAddDefault(
                ViewModelRoutedViewHostMixins.CurrentViewDisposable,
                hostName,
                out var exists);
            if (!exists)
            {
                disposable = [];
            }

            _toViewModel?.WhenNavigatedTo(navigationEvent, disposable!);
        }

        if (!callNavigatedFrom)
        {
            return;
        }

        previousViewModel?.WhenNavigatedFrom(navigationEvent);
    }

    /// <summary>Runs AOT-compatible typed navigation for a supplied view model instance.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The optional navigation contract.</param>
    /// <param name="parameter">The optional navigation parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void NavigateTyped<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject =>
        NavigateCore(viewModel, ViewLocator?.ResolveView<T>(viewModel, contract), parameter);

    /// <summary>Runs runtime-resolved navigation, creating a new view instance.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The optional navigation contract.</param>
    /// <param name="parameter">The optional navigation parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    private void NavigateRuntime(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateCore(viewModel, ViewLocator?.ResolveView(viewModel, contract), parameter);

    /// <summary>Starts navigation for an already resolved view model and view pair.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="view">The resolved view.</param>
    /// <param name="parameter">The navigation parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void NavigateResolved(IRxObject viewModel, IViewFor view, object? parameter) =>
        NavigateCore(viewModel, view, parameter);

    /// <summary>Updates the pending navigation target and raises the navigation event.</summary>
    /// <param name="viewModel">The target view model.</param>
    /// <param name="view">The resolved target view.</param>
    /// <param name="parameter">The navigation parameter.</param>
    private void NavigateCore(IRxObject viewModel, IViewFor? view, object? parameter)
    {
        _toViewModel = viewModel;
        _lastView = _currentView;
        var hostName = ResolveHostName();
        _currentView = view;
        if (_currentView is not null)
        {
            _currentView.ViewModel = viewModel;
        }

        var ea = new ViewModelNavigatingEventArgs(
            _activeViewModel,
            _toViewModel,
            NavigationType.New,
            _currentView,
            hostName,
            parameter);
        if (_currentView is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
        }
        else if (ViewModelRoutedViewHostMixins.ResultNavigating.TryGetValue(hostName, out var resultNavigating))
        {
            resultNavigating.OnNext(ea);
        }
    }

    /// <summary>Returns the host name, first copying <see cref="Name"/> into <see cref="HostName"/> when it is blank.</summary>
    /// <returns>The resolved host name.</returns>
    /// <exception cref="ArgumentException">Both names are blank.</exception>
    private string ResolveHostName()
    {
        if (string.IsNullOrWhiteSpace(HostName))
        {
            HostName = Name;
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(HostName);

        return HostName!;
    }
}
