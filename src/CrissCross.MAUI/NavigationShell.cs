// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.MAUI;
#else
namespace CrissCross.MAUI;
#endif

/// <summary>Hosts MAUI shell navigation for routed view models.</summary>
/// <seealso cref="Shell" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IViewModelRoutedViewHost" />
/// <seealso cref="IUseNavigation" />
[System.Diagnostics.DebuggerDisplay("NavigationShell: {CanNavigateBack}")]
public partial class NavigationShell
    : Shell,
        ISetNavigation,
        IResolvedViewModelRoutedViewHost,
        IUseNavigation,
        IDisposable
{
    /// <summary>Identifies the <see cref="CanNavigateBack"/> bindable property. Its default value is <c>false</c>.</summary>
    public static readonly BindableProperty CanNavigateBackProperty = BindableProperty.Create(
        nameof(CanNavigateBack),
        typeof(bool?),
        typeof(NavigationShell),
        false);

    /// <summary>Identifies the <see cref="Name"/> bindable property. A change registers this shell as a navigation host.</summary>
    public static readonly BindableProperty NameProperty = BindableProperty.Create(
        nameof(Name),
        typeof(string),
        typeof(NavigationShell),
        string.Empty,
        BindingMode.Default,
        propertyChanged: static (bindable, _, _) => NameChanged(bindable));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> bindable property. Its default value is <c>true</c>.</summary>
    public static readonly BindableProperty NavigateBackIsEnabledProperty = BindableProperty.Create(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationShell),
        true);

    /// <summary>Offset from the current navigation stack count to the previous view model entry.</summary>
    private const int PreviousViewModelStackOffset = 2;

    /// <summary>Sends each new back navigation state to subscribers of <see cref="CanNavigateBackObservable"/>.</summary>
    private readonly Signal<bool?> _canNavigateBackSubject = new();

    /// <summary>Stores resolved views in the same order as the view model navigation stack.</summary>
    private readonly List<IViewFor?> _navigationViews = [];

    /// <summary>Stores event and routed navigation subscriptions created by this shell.</summary>
    private readonly List<IDisposable> _subscriptions = [];

    /// <summary>Source of the <see cref="CurrentViewModel"/> observable.</summary>
    private readonly Signal<INotifiyRoutableViewModel> _currentViewModel = new();

    /// <summary>The view model that the shell most recently recorded as active.</summary>
    private IRxObject? _activeViewModel;

    /// <summary>The view chosen by the most recent navigation request.</summary>
    private IViewFor? _currentView;

    /// <summary>The view that was current before the most recent navigation request.</summary>
    private IViewFor? _lastView;

    /// <summary>Whether the navigation in progress goes back.</summary>
    private bool _navigateBack;

    /// <summary>Records that a caller asked to reset the history.</summary>
    private bool _resetStack;

    /// <summary>The view model that the most recent navigation request targets.</summary>
    private IRxObject? _toViewModel;

    /// <summary>Whether a caller has asked this shell to navigate.</summary>
    private bool _userInstigated;

    /// <summary>Set to a value other than zero once disposal starts.</summary>
    private int _disposedValue;

    /// <summary>Stores whether routed shell subscriptions have been initialized.</summary>
    private int _isSetup;

    /// <summary>Initializes a new instance of the <see cref="NavigationShell"/> class.
    /// It gets the view locator from the application locator and starts to watch for view model changes.</summary>
    public NavigationShell()
    {
        ViewLocator = AppLocator.Current.GetService<IViewLocator>();
        _subscriptions.Add(CurrentViewModel
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(vm =>
            {
                if (vm is IRxObject rxo && _userInstigated)
                {
                    _activeViewModel = rxo;
                    if (!_navigateBack)
                    {
                        NavigationStack.Add(_activeViewModel?.GetType());
                        _navigationViews.Add(_currentView);
                    }
                    else if (NavigationStack?.Count > 1)
                    {
                        NavigationStack.RemoveAt(NavigationStack.Count - 1);
                        if (_navigationViews.Count > 1)
                        {
                            _navigationViews.RemoveAt(_navigationViews.Count - 1);
                        }
                    }
                }

                if (_currentView is not null)
                {
                    _ = GotoPageAsync();
                }

                _navigateBack = false;

                CanNavigateBack = NavigationStack?.Count > 1;
                _canNavigateBackSubject.OnNext(CanNavigateBack);
            }));
    }

    /// <summary>Gets or sets a value indicating whether the history holds an earlier view model to go back to.</summary>
    /// <value><c>true</c> if the shell can navigate back; otherwise, <c>false</c>. The shell updates the value after navigation.</value>
    public bool? CanNavigateBack
    {
        get => (bool?)GetValue(CanNavigateBackProperty);
        set => SetValue(CanNavigateBackProperty, value);
    }

    /// <summary>Gets an observable that reports whether the shell can navigate back.</summary>
    /// <value>
    /// An observable that sends the value of <see cref="CanNavigateBack"/> after each update by the shell.
    /// </value>
    public IObservable<bool?> CanNavigateBackObservable => _canNavigateBackSubject;

    /// <summary>Gets an observable that reports the current view model.</summary>
    /// <value>
    /// An observable of view models. The shell updates its history and shows the page when this observable sends a value.
    /// </value>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => _currentViewModel.Publish().RefCount();

    /// <summary>Gets or sets the name of the navigation host.</summary>
    /// <value>
    /// The name that navigation requests use to find this shell. The default is an empty string. A change registers the shell as a host.
    /// </value>
    public string Name
    {
        get => (string)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    /// <summary>Gets or sets the host name used for navigation.</summary>
    /// <value>
    /// The same value as <see cref="Name"/>. Setting this property sets <see cref="Name"/>.
    /// </value>
    public string HostName
    {
        get => Name;
        set => Name = value;
    }

    /// <summary>Gets or sets a value indicating whether back navigation is allowed.</summary>
    /// <value>
    ///   <c>true</c> if <see cref="NavigateBack"/> may go back; otherwise, <c>false</c> or null. The default is <c>true</c>.
    ///   When the value is <c>false</c>, <see cref="Refresh"/> also removes older history entries.
    /// </value>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the navigation history as a list of view model types.</summary>
    /// <value>
    /// The view model types, oldest first. The last entry is the most recent.
    /// </value>
    public ObservableCollection<Type?> NavigationStack { get; } = [];

    /// <summary>Gets a value indicating whether the shell still needs its navigation setup.</summary>
    /// <value>
    ///   <c>true</c> if the routed shell subscriptions are not marked as set up; otherwise, <c>false</c>.
    /// </value>
    public bool RequiresSetup => Volatile.Read(ref _isSetup) == 0;

    /// <summary>Gets or sets the view locator that finds the view for a view model.</summary>
    /// <value>
    /// The view locator. The constructor takes it from the application locator. When it is null, the shell cannot resolve a view.
    /// </value>
    public IViewLocator? ViewLocator { get; set; }

    /// <summary>Removes every entry from the navigation history and the stored views.</summary>
    public void ClearHistory()
    {
        NavigationStack.Clear();
        _navigationViews.Clear();
    }

    /// <summary>Navigates a view model instance whose type is known at compile time.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    /// <exception cref="KeyNotFoundException">No navigating signal is registered for <see cref="Name"/>, and the view does not handle navigating itself.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject => InternalNavigateTyped(viewModel, contract, parameter);

    /// <summary>Navigates a view model instance whose view is found from its runtime type.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    /// <exception cref="KeyNotFoundException">No navigating signal is registered for <see cref="Name"/>, and the view does not handle navigating itself.</exception>
#if NET8_0_OR_GREATER
    [RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) =>
        InternalNavigate(viewModel, contract, parameter);

    /// <summary>Navigates to a view model and view that are already resolved. The view receives the view model.</summary>
    /// <param name="resolution">The view model, view and navigation parameter to use.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    /// <exception cref="KeyNotFoundException">No navigating signal is registered for <see cref="Name"/>, and the view does not handle navigating itself.</exception>
    public void Navigate(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        InternalNavigate(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Navigates a view model instance whose type is known at compile time and asks for a history reset.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    /// <exception cref="KeyNotFoundException">No navigating signal is registered for <see cref="Name"/>, and the view does not handle navigating itself.</exception>
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject
    {
        _resetStack = true;
        InternalNavigateTyped(viewModel, contract, parameter);
    }

    /// <summary>Navigates a view model instance, found by its runtime type, and asks for a history reset.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    /// <exception cref="KeyNotFoundException">No navigating signal is registered for <see cref="Name"/>, and the view does not handle navigating itself.</exception>
#if NET8_0_OR_GREATER
    [RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter)
    {
        _resetStack = true;
        InternalNavigate(viewModel, contract, parameter);
    }

    /// <summary>Navigates to a view model and view that are already resolved, and asks for a history reset.</summary>
    /// <param name="resolution">The view model, view and navigation parameter to use.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    /// <exception cref="KeyNotFoundException">No navigating signal is registered for <see cref="Name"/>, and the view does not handle navigating itself.</exception>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        _resetStack = true;
        InternalNavigate(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Navigates back to the previous view model in the history.</summary>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    /// <returns>
    /// The target view model, which the application locator supplies. If back navigation is disabled or not possible,
    /// the method returns the target of the most recent request, which may be null.
    /// </returns>
    /// <exception cref="KeyNotFoundException">No navigating signal is registered for <see cref="Name"/>, and the view does not handle navigating itself.</exception>
    public IRxObject? NavigateBack(object? parameter = null)
    {
        if (NavigateBackIsEnabled == true && CanNavigateBack == true && NavigationStack.Count > 1)
        {
            _userInstigated = true;
            _navigateBack = true;
            var vm = AppLocator.Current.GetService(NavigationStack[NavigationStack.Count - PreviousViewModelStackOffset]);
            _toViewModel = vm as IRxObject;

            var ea = new ViewModelNavigatingEventArgs(
                _activeViewModel,
                _toViewModel,
                NavigationType.Back,
                _lastView,
                Name,
                parameter);
            if (_currentView is INotifiyNavigation { ISetupNavigating: true })
            {
                ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
            }
            else
            {
                ViewModelRoutedViewHostMixins.ResultNavigating[Name].OnNext(ea);
            }
        }

        CanNavigateBack = NavigationStack.Count > 1;
        _canNavigateBackSubject.OnNext(CanNavigateBack);
        return _toViewModel;
    }

    /// <summary>Shows the current view if no page is shown. When back navigation is disabled, it also keeps only the latest history entry.</summary>
    public void Refresh()
    {
        // Keep existing view
        if (CurrentPage is null && _currentView is not null)
        {
            _ = GotoPageAsync();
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

    /// <summary>Removes this shell from the navigation hosts and releases its subscriptions.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Treats an object as a MAUI page.</summary>
    /// <param name="item">The object to convert.</param>
    /// <returns>The object as a <see cref="Page"/>, or null if it is not a page.</returns>
    protected static Page? ToPage(object item) => item as Page;

    /// <summary>Releases the resources of the shell. Only the first call has any effect.</summary>
    /// <param name="disposing"><c>true</c> to unregister the host and release managed resources; <c>false</c> to release nothing.</param>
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

        UnregisterNavigationHost();

        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        _canNavigateBackSubject.Dispose();
        _currentViewModel.Dispose();
    }

    /// <summary>Registers a shell as a navigation host after its name changes.</summary>
    /// <param name="bindable">The object whose name changed. The method ignores objects that are not a <see cref="NavigationShell"/>.</param>
    private static void NameChanged(BindableObject bindable)
    {
        if (bindable is not NavigationShell ns)
        {
            return;
        }

        ns.SetMainNavigationHost(ns);
    }

    /// <summary>Recognizes local and legacy animation markers without constructing external attributes.</summary>
    /// <param name="pageType">The page type to inspect.</param>
    /// <returns>Whether this page or a base page requests navigation without animation.</returns>
    private static bool HasDisabledAnimation(Type pageType)
    {
        for (Type? type = pageType; type is not null; type = type.BaseType)
        {
            foreach (var attribute in type.GetCustomAttributesData())
            {
                if (attribute.AttributeType == typeof(DisableAnimationAttribute)
                    || attribute.AttributeType.FullName is "ReactiveUI.Maui.DisableAnimationAttribute"
                        or "ReactiveUI.Reactive.Maui.DisableAnimationAttribute")
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Removes shared navigation registrations that still point to this shell.</summary>
    private void UnregisterNavigationHost()
    {
        var hostNames = new List<string>();
        foreach (var pair in ViewModelRoutedViewHostMixins.NavigationHost)
        {
            if (ReferenceEquals(pair.Value, this))
            {
                hostNames.Add(pair.Key);
            }
        }

        foreach (var hostName in hostNames)
        {
            _ = ViewModelRoutedViewHostMixins.NavigationHost.Remove(hostName);
            if (ViewModelRoutedViewHostMixins.CurrentViewDisposable.Remove(hostName, out var disposable))
            {
                disposable.Dispose();
            }

            if (ViewModelRoutedViewHostMixins.ResultNavigating.Remove(hostName, out var resultNavigating))
            {
                resultNavigating.Dispose();
            }

            _ = ViewModelRoutedViewHostMixins.WhenSetupSubjects.Remove(hostName);
        }
    }

    /// <summary>Shows the current view as a page by popping to the root, popping, or pushing, then assigns the active view model.</summary>
    /// <returns>A task that completes when navigation finishes.</returns>
    private async Task GotoPageAsync()
    {
        var page = ToPage(_currentView!);
        var animated = true;
        if (HasDisabledAnimation(page!.GetType()))
        {
            animated = false;
        }

        if (NavigationStack.Count == 1)
        {
            await Navigation.PopToRootAsync(animated);
        }
        else if (_navigateBack)
        {
            await Navigation.PopAsync(animated);
        }
        else
        {
            await Navigation.PushAsync(page, animated);
        }

        if (
            CurrentPage is not IViewFor p
            || _activeViewModel is null
            || p.ViewModel?.GetType() != _activeViewModel.GetType())
        {
            return;
        }

        // don't replace view model if vm is null or an incompatible type.
        p.ViewModel = _activeViewModel;
    }

    /// <summary>Runs typed navigation for a supplied view model instance.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show. When it is null, the view is found from the type alone.</param>
    /// <param name="contract">The optional navigation contract.</param>
    /// <param name="parameter">The optional navigation parameter.</param>
    private void InternalNavigateTyped<T>(T? viewModel, string? contract, object? parameter)
        where T : class, IRxObject
    {
        _userInstigated = true;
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
            Name,
            parameter);
        if (_currentView is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
        }
        else
        {
            ViewModelRoutedViewHostMixins.ResultNavigating[Name].OnNext(ea);
        }
    }

    /// <summary>Resolves a view from the runtime type of the view model and raises the navigating event.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The optional navigation contract.</param>
    /// <param name="parameter">The optional navigation parameter.</param>
    [RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    private void InternalNavigate(IRxObject viewModel, string? contract, object? parameter)
    {
        _userInstigated = true;
        _toViewModel = viewModel;
        _lastView = _currentView;

        // NOTE: This gets a new instance of the View
        _currentView = ViewLocator?.ResolveView(_toViewModel, contract);

        var ea = new ViewModelNavigatingEventArgs(
            _activeViewModel,
            _toViewModel,
            NavigationType.New,
            _currentView,
            Name,
            parameter);
        if (_currentView is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
        }
        else
        {
            ViewModelRoutedViewHostMixins.ResultNavigating[Name].OnNext(ea);
        }
    }

    /// <summary>Raises the navigating event for a view model and view that are already resolved.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="view">The resolved view, which receives the view model.</param>
    /// <param name="parameter">The navigation parameter.</param>
    private void InternalNavigate(IRxObject viewModel, IViewFor view, object? parameter)
    {
        _userInstigated = true;
        _toViewModel = viewModel;
        _lastView = _currentView;
        _currentView = view;
        _currentView.ViewModel = viewModel;

        var ea = new ViewModelNavigatingEventArgs(
            _activeViewModel,
            _toViewModel,
            NavigationType.New,
            _currentView,
            Name,
            parameter);
        if (_currentView is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(ea);
        }
        else
        {
            ViewModelRoutedViewHostMixins.ResultNavigating[Name].OnNext(ea);
        }
    }
}
