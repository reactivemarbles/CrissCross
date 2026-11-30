// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Splat;

namespace CrissCross.Tests;

/// <summary>Tests how routed view hosts register and receive navigation requests.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>The default host name for test doubles that do not need a unique route.</summary>
    private const string TestDoubleHostName = "TestHost";

    /// <summary>Allocates a host name that other tests have not used.</summary>
    /// <returns>The test host name with a unique sequence number.</returns>
    private static string GetUniqueHostName() => $"TestHost{Interlocked.Increment(ref _testCounter)}";

    /// <summary>Installs a navigation registry that resolves one view model and view pair.</summary>
    /// <param name="viewModel">The view model the registry returns for the navigation key.</param>
    /// <param name="view">The view the registry returns with the view model.</param>
    /// <param name="contract">The optional contract that selects this pair.</param>
    private static void RegisterNavigationRegistry(
        NavigationTargetViewModel viewModel,
        NavigationTargetView view,
        string? contract)
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            new NavigationRegistration<
                INavigationTargetViewModel,
                NavigationTargetViewModel,
                INavigationTargetView,
                NavigationTargetView
            >(_ => viewModel, _ => view)
            { Contract = contract, });

        RegisterNavigationRegistry(registry);
    }

    /// <summary>Replaces the registered navigation registry and navigator in the service locator.</summary>
    /// <param name="registry">The registry to install and use to create the new navigator.</param>
    private static void RegisterNavigationRegistry(NavigationRegistry registry)
    {
        AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        AppLocator.CurrentMutable.UnregisterAll<INavigationRegistry>();
        AppLocator.CurrentMutable.RegisterConstant<INavigationRegistry>(registry);
        AppLocator.CurrentMutable.RegisterConstant(registry.CreateNavigator());
    }

    /// <summary>Installs an empty registry so no navigation keys resolve.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RegisterEmptyNavigationRegistry() => RegisterNavigationRegistry(new());

    /// <summary>Replaces the test view model registered for the given contract.</summary>
    /// <param name="viewModel">The view model the service locator should return.</param>
    /// <param name="contract">The optional contract for the registration.</param>
    private static void RegisterTestViewModel(TestViewModel viewModel, string? contract = null)
    {
        AppLocator.CurrentMutable.UnregisterAll<TestViewModel>(contract);
        AppLocator.CurrentMutable.RegisterConstant(viewModel, contract);
    }

    /// <summary>Identifies the navigation host a test view model uses.</summary>
    /// <param name="name">The optional name of the host that receives navigation requests.</param>
    [System.Diagnostics.DebuggerDisplay("TestViewModel: {ToString(),nq}")]
    public sealed class TestViewModel(string? name = "") : RxObject, IUseNavigation
    {
        string? IUseNavigation.Name => name;
    }

    /// <summary>Represents a view model that supplies the host name with each navigation request.</summary>
    public sealed class TestHostedViewModel : RxObject;

    /// <summary>Implements the destination view model registered under the test navigation key.</summary>
    [System.Diagnostics.DebuggerDisplay("NavigationTargetViewModel: {NavigationScope}")]
    public sealed class NavigationTargetViewModel : RxObject, INavigationTargetViewModel
    {
        /// <summary>Gets the navigation scope.</summary>
        public string NavigationScope => "NavigationTarget";
    }

    /// <summary>Implements the destination view registered with the test view model.</summary>
    [System.Diagnostics.DebuggerDisplay("NavigationTargetView: {ViewScope}")]
    public sealed class NavigationTargetView : INavigationTargetView, IViewFor<NavigationTargetViewModel>
    {
        /// <summary>Gets the view scope.</summary>
        public string ViewScope => "NavigationTarget";

        /// <summary>Gets or sets the destination view model bound to this view.</summary>
        public NavigationTargetViewModel? ViewModel { get; set; }

        /// <summary>Gets or sets the destination view model through the non-generic view interface.</summary>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (NavigationTargetViewModel?)value;
        }
    }

    /// <summary>Supplies the route name used to register a test navigation host.</summary>
    /// <param name="name">The name to associate with the host.</param>
    [System.Diagnostics.DebuggerDisplay("TestSetNavigationViewModel: {ToString(),nq}")]
    public sealed class TestSetNavigationViewModel(string? name = TestDoubleHostName) : RxObject, ISetNavigation
    {
        string? ISetNavigation.Name => name;
    }

    /// <summary>Records navigation requests and maintains a history without creating views.</summary>
    /// <param name="name">The visual name of the host.</param>
    /// <param name="hostName">The logical route name, or null to use the visual name.</param>
    [System.Diagnostics.DebuggerDisplay("TestViewModelRoutedViewHost: {NavigationStack}")]
    public class TestViewModelRoutedViewHost(string name = TestDoubleHostName, string? hostName = null) : IViewModelRoutedViewHost, IDisposable
    {
        /// <summary>Holds and publishes the latest destination view model that supports navigation notifications.</summary>
        private readonly StateSignal<INotifiyRoutableViewModel?> _currentViewModel = new(null);

        /// <summary>Holds and publishes whether the history contains a previous entry.</summary>
        private readonly StateSignal<bool?> _canNavigateBack = new(false);

        /// <summary>Gets the view model types recorded in the history.</summary>
        public ObservableCollection<Type?> NavigationStack { get; } = new();

        /// <summary>Gets an observable that reports non-null destination view models.</summary>
        public IObservable<INotifiyRoutableViewModel> CurrentViewModel => _currentViewModel.Where(static x => x is not null)!;

        /// <summary>Gets or sets whether navigation can return to a previous entry.</summary>
        public bool? CanNavigateBack
        {
            get => _canNavigateBack.Value;
            set => _canNavigateBack.OnNext(value);
        }

        /// <summary>Gets an observable that reports the current state and changes in backward navigation availability.</summary>
        public IObservable<bool?> CanNavigateBackObservable => _canNavigateBack;

        /// <summary>Gets or sets the backward navigation setting recorded for tests.</summary>
        public bool? NavigateBackIsEnabled { get; set; }

        /// <summary>Gets or sets the visual name of the host.</summary>
        public string Name { get; set; } = name;

        /// <summary>Gets or sets the logical name used to route requests to the host.</summary>
        public string HostName { get; set; } = hostName ?? name;

        /// <summary>Gets or sets a value indicating whether setup is required.</summary>
        public bool RequiresSetup { get; set; }

        /// <summary>Gets the number of setup calls received by this test host.</summary>
        public int SetupCallCount { get; private set; }

        /// <summary>Gets an observable that emits an activation notification immediately and then completes.</summary>
        public IObservable<Unit> Activated => Observable.Return(Unit.Default);

        /// <summary>Gets an observable that emits a deactivation notification immediately and then completes.</summary>
        public IObservable<Unit> Deactivated => Observable.Return(Unit.Default);

        /// <summary>Gets or sets the logger stored by the test host.</summary>
        public IFullLogger? Log { get; set; }

        /// <summary>Gets the runtime type of the most recent destination view model.</summary>
        public Type? LastNavigationType { get; protected set; }

        /// <summary>Gets the most recent destination view model.</summary>
        public IRxObject? LastViewModel { get; protected set; }

        /// <summary>Gets the view contract from the most recent request.</summary>
        public string? LastContract { get; protected set; }

        /// <summary>Gets the parameter from the most recent request.</summary>
        public object? LastParameter { get; protected set; }

        /// <summary>Removes every history entry and reports that backward navigation is unavailable.</summary>
        public void ClearHistory()
        {
            NavigationStack.Clear();
            CanNavigateBack = false;
        }

        /// <summary>Records a setup call without creating a view.</summary>
        public void Setup() => SetupCallCount++;

        /// <summary>Disposes signals owned by the test host.</summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>Records a typed view model instance as the navigation destination.</summary>
        /// <typeparam name="T">The view model type.</typeparam>
        /// <param name="viewModel">The view model.</param>
        /// <param name="contract">The optional view contract to record.</param>
        /// <param name="parameter">The optional navigation data to record.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Navigate<T>(T viewModel, string? contract, object? parameter)
            where T : class, IRxObject => Navigate((IRxObject)viewModel, contract, parameter);

        /// <summary>Records the request, appends the destination type, and publishes the view model if it supports navigation notifications.</summary>
        /// <param name="viewModel">The destination view model.</param>
        /// <param name="contract">The optional view contract to record.</param>
        /// <param name="parameter">The optional navigation data to record.</param>
        public void Navigate(IRxObject viewModel, string? contract, object? parameter)
        {
            LastNavigationType = viewModel.GetType();
            LastViewModel = viewModel;
            LastContract = contract;
            LastParameter = parameter;
            NavigationStack.Add(viewModel.GetType());
            CanNavigateBack = NavigationStack.Count > 1;

            if (viewModel is not INotifiyRoutableViewModel routableViewModel)
            {
                return;
            }

            _currentViewModel.OnNext(routableViewModel);
        }

        /// <summary>Replaces the history with one entry for the supplied typed view model.</summary>
        /// <typeparam name="T">The view model type.</typeparam>
        /// <param name="viewModel">The view model.</param>
        /// <param name="contract">The optional view contract to record.</param>
        /// <param name="parameter">The optional navigation data to record.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
            where T : class, IRxObject => NavigateAndReset((IRxObject)viewModel, contract, parameter);

        /// <summary>Records the request and replaces the history with one entry for the destination type.</summary>
        /// <param name="viewModel">The destination view model.</param>
        /// <param name="contract">The optional view contract to record.</param>
        /// <param name="parameter">The optional navigation data to record.</param>
        public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter)
        {
            LastNavigationType = viewModel.GetType();
            LastViewModel = viewModel;
            LastContract = contract;
            LastParameter = parameter;
            NavigationStack.Clear();
            NavigationStack.Add(viewModel.GetType());
            CanNavigateBack = false;
        }

        /// <summary>Removes the newest entry if the history contains a previous entry.</summary>
        /// <param name="parameter">Navigation data that this test host ignores.</param>
        /// <returns>Null because this test host does not resolve the previous view model.</returns>
        public IRxObject? NavigateBack(object? parameter)
        {
            if (NavigationStack.Count <= 1)
            {
                return null;
            }

            NavigationStack.RemoveAt(NavigationStack.Count - 1);
            CanNavigateBack = NavigationStack.Count > 1;

            return null;
        }

        /// <summary>Ignores refresh requests because this test host has no rendered content.</summary>
        public void Refresh()
        {
            // Refresh logic
        }

        /// <summary>Releases the signals owned by this host.</summary>
        /// <param name="disposing">Whether managed signals should be released.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposing)
            {
                return;
            }

            _canNavigateBack.Dispose();
            _currentViewModel.Dispose();
        }
    }

    /// <summary>Records navigation requests that already contain a resolved view model and view.</summary>
    /// <param name="name">The visual name of the host.</param>
    /// <param name="hostName">The logical route name, or null to use the visual name.</param>
    [System.Diagnostics.DebuggerDisplay("TestResolvedViewModelRoutedViewHost: {LastResolution}")]
    public sealed class TestResolvedViewModelRoutedViewHost(string name = TestDoubleHostName, string? hostName = null)
        : TestViewModelRoutedViewHost(name, hostName),
            IResolvedViewModelRoutedViewHost
    {
        /// <summary>Gets the last resolved request, or null before the host receives one.</summary>
        public NavigationResolution? LastResolution { get; private set; }

        /// <summary>Records a resolved request and appends its view model type to the history.</summary>
        /// <param name="resolution">The resolved view model, view, and request data.</param>
        public void Navigate(NavigationResolution resolution)
        {
            LastResolution = resolution;
            LastNavigationType = resolution.ViewModel.GetType();
            LastViewModel = resolution.ViewModel;
            LastContract = resolution.Contract;
            LastParameter = resolution.Parameter;
            NavigationStack.Add(resolution.ViewModel.GetType());
            CanNavigateBack = NavigationStack.Count > 1;
        }

        /// <summary>Records a resolved request and replaces the history with its destination type.</summary>
        /// <param name="resolution">The resolved view model, view, and request data.</param>
        public void NavigateAndReset(NavigationResolution resolution)
        {
            LastResolution = resolution;
            LastNavigationType = resolution.ViewModel.GetType();
            LastViewModel = resolution.ViewModel;
            LastContract = resolution.Contract;
            LastParameter = resolution.Parameter;
            NavigationStack.Clear();
            NavigationStack.Add(resolution.ViewModel.GetType());
            CanNavigateBack = false;
        }
    }

    /// <summary>Provides a test view that can register for navigation notifications and hold cleanup resources.</summary>
    /// <param name="viewModel">The view model initially bound to the view, if any.</param>
    [System.Diagnostics.DebuggerDisplay("TestView: {ISetupNavigatedTo}")]
    public sealed class TestView(object? viewModel = null) : INotifiyNavigation, IViewFor
    {
        /// <summary>Gets or sets whether the view is set up to receive notifications when navigation reaches it.</summary>
        public bool ISetupNavigatedTo { get; set; }

        /// <summary>Gets or sets whether the view is set up to receive notifications after navigation leaves it.</summary>
        public bool ISetupNavigatedFrom { get; set; }

        /// <summary>Gets or sets whether the view is set up to receive notifications before navigation completes.</summary>
        public bool ISetupNavigating { get; set; }

        /// <summary>Gets the resources to release when the view is disposed.</summary>
        public CompositeDisposable CleanUp { get; } = new();

        /// <summary>Gets a value indicating whether the cleanup resources have been disposed.</summary>
        public bool IsDisposed => CleanUp.IsDisposed;

        /// <summary>Gets an observable that emits an activation notification immediately and then completes.</summary>
        public IObservable<Unit> Activated => Observable.Return(Unit.Default);

        /// <summary>Gets an observable that emits a deactivation notification immediately and then completes.</summary>
        public IObservable<Unit> Deactivated => Observable.Return(Unit.Default);

        /// <summary>Gets or sets the view model bound to this view.</summary>
        public object? ViewModel { get; set; } = viewModel;

        /// <summary>Releases the resources registered for cleanup.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => CleanUp?.Dispose();
    }

    /// <summary>Holds a string passed as navigation data in a test request.</summary>
    /// <param name="Value">The data to pass to the destination.</param>
    [System.Diagnostics.DebuggerDisplay("NavigationParameter: {ToString(),nq}")]
    public sealed record NavigationParameter(string Value);
}
