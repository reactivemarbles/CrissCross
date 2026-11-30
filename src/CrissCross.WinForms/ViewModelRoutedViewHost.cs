// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <summary>Hosts routed view model navigation content.</summary>
/// <seealso cref="UserControl" />
/// <seealso cref="IViewModelRoutedViewHost" />
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHost: {ViewLocator}")]
public partial class ViewModelRoutedViewHost : UserControl, IResolvedViewModelRoutedViewHost
{
    /// <summary>The offset from the end of the stack to the previous entry.</summary>
    private const int PreviousEntryOffset = 2;

    /// <summary>Publishes changes to whether the history contains an earlier entry.</summary>
    private readonly Signal<bool?> _canNavigateBackSubject = new();

    /// <summary>Stores the resolved views in the same order as the public navigation stack.</summary>
    private readonly List<IViewFor?> _navigationViews = [];

    /// <summary>Publishes view models as navigation activates them.</summary>
    private readonly Signal<INotifiyRoutableViewModel> _currentViewModel = new();

    /// <summary>Stores the active view model used as the source of new navigation requests.</summary>
    private IRxObject? _activeViewModel;

    /// <summary>Stores the view selected for display or for the pending navigation.</summary>
    private IViewFor? _currentView;

    /// <summary>Stores the view that was current before the latest forward request.</summary>
    private IViewFor? _lastView;

    /// <summary>Tracks whether the pending request returns to an earlier entry.</summary>
    private bool _navigateBack;

    /// <summary>Tracks whether accepting the pending request clears history first.</summary>
    private bool _resetStack;

    /// <summary>Stores the destination view model for the pending request.</summary>
    private IRxObject? _toViewModel;

    /// <summary>Stores the control currently attached to the host.</summary>
    private Control? _content;

    /// <summary>Stores the navigation result subscription.</summary>
    private IDisposable? _navigationResultSubscription;

    /// <summary>Tracks whether the host has released its resources.</summary>
    private bool _disposedValue;

    /// <summary>Initializes static members of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    static ViewModelRoutedViewHost() => _ = RxState.DefaultExceptionHandler;

    /// <summary>Initializes a new instance of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    public ViewModelRoutedViewHost()
    {
        InitializeComponent();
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
                Content = (Control)_currentView;
            }

            CanNavigateBack = NavigationStack?.Count > 1;
            _canNavigateBackSubject.OnNext(CanNavigateBack);
        });
    }

    /// <summary>Gets or sets the locator used to resolve a WinForms view for a view model.</summary>
    /// <value>The locator. The constructor starts with the locator registered in the application service locator.</value>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public IViewLocator? ViewLocator { get; set; }

    /// <summary>Gets or sets a value indicating whether the host can return to an earlier history entry.</summary>
    /// <value><see langword="true"/> when there is an earlier entry. This does not enable back navigation.</value>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public bool? CanNavigateBack { get; set; }

    /// <summary>Gets the stream that emits back availability after navigation or a back request.</summary>
    public IObservable<bool?> CanNavigateBackObservable => _canNavigateBackSubject;

    /// <summary>Gets the stream of view models as navigation activates them.</summary>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => _currentViewModel.Publish().RefCount();

    /// <summary>Gets or sets the logical name used to route requests to this host.</summary>
    /// <value>The name under which this host is registered. Set it before calling <see cref="Setup"/>.</value>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public string HostName { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the host accepts back requests.</summary>
    /// <value>Only <see langword="true"/> allows a back request. A value of <see langword="false"/> also trims history when the host refreshes.</value>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public bool? NavigateBackIsEnabled { get; set; }

    /// <summary>Gets or sets the control shown by the host.</summary>
    /// <value>The control to dock so it fills the host, or <see langword="null"/> to clear the displayed controls.</value>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public Control? Content
    {
        get => _content;
        set
        {
            SuspendLayout();
            Controls.Clear();
            _content = value;
            if (_content is not null)
            {
                _content.Dock = DockStyle.Fill;
                Controls.Add(_content);
            }

            ResumeLayout();
        }
    }

    /// <summary>Gets the observable history of view model types, oldest first.</summary>
    public ObservableCollection<Type?> NavigationStack { get; } = [];

    /// <summary>Gets a value indicating whether this host needs a setup call to subscribe to navigation results.</summary>
    /// <value>Always <see langword="true"/>.</value>
    public bool RequiresSetup => true;

    /// <summary>Clears both navigation history and cached views without removing the displayed control.</summary>
    public void ClearHistory()
    {
        NavigationStack.Clear();
        _navigationViews.Clear();
    }

    /// <summary>Navigates a view model instance whose type is known at compile time.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject => NavigateTyped(viewModel, contract, parameter);

    /// <summary>Finds a view from the view model's runtime type and requests navigation.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateRuntime(viewModel, contract, parameter);

    /// <summary>Requests navigation using an already resolved view and view model.</summary>
    /// <param name="resolution">The destination view, view model, and navigation data.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    public void Navigate(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        InternalNavigate(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Navigates a view model instance whose type is known at compile time and resets history.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject
    {
        _resetStack = true;
        NavigateTyped(viewModel, contract, parameter);
    }

    /// <summary>Resolves a view at runtime and clears history if the navigation proceeds.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter)
    {
        _resetStack = true;
        NavigateRuntime(viewModel, contract, parameter);
    }

    /// <summary>Requests navigation to a resolved view and clears history if the navigation proceeds.</summary>
    /// <param name="resolution">The destination view, view model, and navigation data.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ThrowHelper.ThrowIfNull(resolution, nameof(resolution));
        _resetStack = true;
        InternalNavigate(resolution.ViewModel, resolution.View, resolution.Parameter);
    }

    /// <summary>Requests a return to the previous entry if back navigation is enabled and history permits it.</summary>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    /// <returns>The stored destination view model, which can be null. This result does not confirm that the request completed.</returns>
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

    /// <summary>Restores missing content and trims history to the latest entry when back navigation is disabled.</summary>
    void IViewModelRoutedViewHost.Refresh()
    {
        // Keep existing view
        if (Content is null && _currentView is not null)
        {
            Content = (Control)_currentView;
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

    /// <summary>Subscribes to this host's navigation results and observes them on the main thread.</summary>
    /// <exception cref="ArgumentException">The host name is null, empty, or whitespace.</exception>
    /// <remarks>If the name is not registered, the method does not subscribe.</remarks>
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
            .Subscribe(HandleNavigationResult);
    }

    /// <summary>Applies a completed navigation request to the active WinForms host.</summary>
    /// <param name="eventArgs">The navigation request.</param>
    private void HandleNavigationResult(IViewModelNavigatingEventArgs eventArgs)
    {
        var fromView = _currentView as INotifiyNavigation;
        if (fromView?.ISetupNavigating == false || fromView?.ISetupNavigating is null)
        {
            // No view is setup for receiving navigation notifications.
            _activeViewModel?.WhenNavigating(eventArgs);
        }

        if (!eventArgs.Cancel)
        {
            ApplyNavigationResult(eventArgs, fromView);
        }

        CanNavigateBack = NavigationStack?.Count > 1;
        _canNavigateBackSubject.OnNext(CanNavigateBack);
        _resetStack = false;
        _navigateBack = false;
    }

    /// <summary>Applies a non-cancelled navigation result.</summary>
    /// <param name="eventArgs">The navigation request.</param>
    /// <param name="fromView">The view being left.</param>
    private void ApplyNavigationResult(IViewModelNavigatingEventArgs eventArgs, INotifiyNavigation? fromView)
    {
        var navigationEvent = new ViewModelNavigationEventArgs(
            _activeViewModel,
            _toViewModel,
            _navigateBack ? NavigationType.Back : NavigationType.New,
            eventArgs.View,
            HostName,
            eventArgs.NavigationParameter);
        var toView = eventArgs.View as INotifiyNavigation;
        var callViewModelNavigatedTo = toView?.ISetupNavigatedTo != true;
        var callViewModelNavigatedFrom = fromView?.ISetupNavigatedTo != true;
        var currentViewModel = _activeViewModel;
        _toViewModel ??= eventArgs.View?.ViewModel as IRxObject;
        var targetViewModel = _toViewModel;

        ApplyNavigationStack();
        NotifyNavigationParticipants(
            navigationEvent,
            fromView,
            toView,
            currentViewModel,
            targetViewModel,
            callViewModelNavigatedTo,
            callViewModelNavigatedFrom);
    }

    /// <summary>Updates the navigation stack and active view model for the pending navigation.</summary>
    private void ApplyNavigationStack()
    {
        if (_navigateBack)
        {
            ApplyBackNavigation();
            return;
        }

        if (_toViewModel is null)
        {
            return;
        }

        if (_resetStack)
        {
            NavigationStack.Clear();
            _navigationViews.Clear();
            _currentViewModel.OnNext(_toViewModel);
            return;
        }

        if (_currentView is null)
        {
            return;
        }

        _currentViewModel.OnNext(_toViewModel);
    }

    /// <summary>Removes the current view and activates its predecessor.</summary>
    private void ApplyBackNavigation()
    {
        var currentIndex = NavigationStack.Count - 1;
        NavigationStack.RemoveAt(currentIndex);
        if (_navigationViews.Count > currentIndex)
        {
            _navigationViews.RemoveAt(currentIndex);
        }

        if (_toViewModel is null)
        {
            return;
        }

        _currentView = _navigationViews.Count > 0 ? _navigationViews[_navigationViews.Count - 1] : null;
        if (_currentView is not null)
        {
            _currentView.ViewModel = _toViewModel;
        }

        _currentViewModel.OnNext(_toViewModel);
        RefreshOtherNavigationHosts();
    }

    /// <summary>Notifies the view and view model participants after navigation.</summary>
    /// <param name="navigationEvent">The completed navigation event.</param>
    /// <param name="fromView">The view being left.</param>
    /// <param name="toView">The view being entered.</param>
    /// <param name="currentViewModel">The view model being left.</param>
    /// <param name="targetViewModel">The view model being entered.</param>
    /// <param name="callViewModelNavigatedTo">Whether to notify the target view model directly.</param>
    /// <param name="callViewModelNavigatedFrom">Whether to notify the current view model directly.</param>
    private void NotifyNavigationParticipants(
        IViewModelNavigationEventArgs navigationEvent,
        INotifiyNavigation? fromView,
        INotifiyNavigation? toView,
        IRxObject? currentViewModel,
        IRxObject? targetViewModel,
        bool callViewModelNavigatedTo,
        bool callViewModelNavigatedFrom)
    {
        if (toView?.ISetupNavigatedTo == true || fromView?.ISetupNavigatedFrom == true)
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(navigationEvent);
        }

        if (callViewModelNavigatedTo)
        {
            targetViewModel?.WhenNavigatedTo(
                navigationEvent,
                GetCurrentViewDisposable());
        }

        if (!callViewModelNavigatedFrom)
        {
            return;
        }

        currentViewModel?.WhenNavigatedFrom(navigationEvent);
    }

    /// <summary>Refreshes every registered navigation host except this host.</summary>
    private void RefreshOtherNavigationHosts()
    {
        foreach (var pair in ViewModelRoutedViewHostMixins.NavigationHost)
        {
            if (pair.Key != HostName)
            {
                pair.Value.Refresh();
            }
        }
    }

    /// <summary>Resolves a view by its compile-time view model type and publishes the request.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The destination view model, or null to resolve a view by type alone.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    private void NavigateTyped<T>(T? viewModel, string? contract, object? parameter)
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

    /// <summary>Resolves a view from the runtime view model and publishes the request.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
#if NET8_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
#endif
    private void NavigateRuntime(IRxObject viewModel, string? contract, object? parameter)
    {
        _toViewModel = viewModel;
        _lastView = _currentView;

        // NOTE: This gets a new instance of the View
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

    /// <summary>Attaches the view model to a pre-resolved view and publishes the navigation request.</summary>
    /// <param name="viewModel">The destination view model to assign to the view.</param>
    /// <param name="view">The resolved view.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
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

    /// <summary>Gets or creates the resource collection keyed by this host's name.</summary>
    /// <returns>The collection supplied to navigation callbacks to track view resources.</returns>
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
