// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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
public class ViewModelRoutedViewHost : TransitioningContentControl, IResolvedViewModelRoutedViewHost, IDisposable, IRoutedNavigationSurface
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

    /// <summary>Records whether disposal has started so cleanup runs only once.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    public ViewModelRoutedViewHost()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        ViewLocator = AppLocator.Current.GetService<IViewLocator>();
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
    public IObservable<bool?> CanNavigateBackObservable => Engine.CanNavigateBackObservable;

    /// <summary>Gets an observable that publishes the view model selected by navigation.</summary>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Engine.CurrentViewModel;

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
    public ObservableCollection<Type?> NavigationStack => Engine.NavigationStack;

    /// <summary>Gets a value indicating whether this host requires setup before it can receive requests.</summary>
    /// <value>Always true.</value>
    public bool RequiresSetup => true;

    /// <inheritdoc/>
    bool IRoutedNavigationSurface.HasContent => Content is not null;

    /// <summary>Gets the engine that runs navigation for this host.</summary>
    private RoutedNavigationEngine Engine => field ??= new(this, this);

    /// <summary>Clears the history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => Engine.ClearHistory();

    /// <summary>Navigates to a view model resolved by type, using the request's view contract and parameter.</summary>
    /// <typeparam name="T">The view model type to resolve.</typeparam>
    /// <param name="request">The typed navigation request.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(NavigationKeyRequest<T> request)
        where T : class, IRxObject
    {
        ArgumentExceptionHelper.ThrowIfNull(request);
        var options = request.Options;
        var viewModel = AppLocator.Current.GetService<T>(options.Contract);
        var view = viewModel is null ? ViewLocator?.ResolveView<T>(options.Contract) : ViewLocator?.ResolveView<T>(viewModel, options.Contract);
        Engine.Navigate(viewModel, view, options.Parameter, resetHistory: false);
    }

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
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel) => Navigate(viewModel, null, null);

    /// <summary>Navigates the supplied view model with request options.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="options">The navigation options.</param>
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, NavigationRequestOptions options) =>
        Navigate(viewModel, options.Contract, options.Parameter);

    /// <inheritdoc />
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) => Engine.Navigate(viewModel, ViewLocator?.ResolveViewUnsafe(viewModel, contract), parameter, resetHistory: false);

    /// <summary>Navigates the resolved ViewModel/View pair.</summary>
    /// <param name="resolution">The resolved navigation pair.</param>
    public void Navigate(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        Engine.Navigate(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: false);
    }

    /// <summary>Navigates to a view model resolved by type and clears the history when navigation completes.</summary>
    /// <typeparam name="T">The view model type to resolve.</typeparam>
    /// <param name="request">The typed navigation request.</param>
    public void NavigateAndReset<T>(NavigationKeyRequest<T> request)
        where T : class, IRxObject
    {
        ArgumentExceptionHelper.ThrowIfNull(request);
        var options = request.Options;
        var viewModel = AppLocator.Current.GetService<T>(options.Contract);
        var view = viewModel is null ? ViewLocator?.ResolveView<T>(options.Contract) : ViewLocator?.ResolveView<T>(viewModel, options.Contract);
        Engine.Navigate(viewModel, view, options.Parameter, resetHistory: true);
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
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel) => NavigateAndReset(viewModel, null, null);

    /// <summary>Navigates the supplied view model with request options and resets history.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="options">The navigation options.</param>
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, NavigationRequestOptions options) =>
        NavigateAndReset(viewModel, options.Contract, options.Parameter);

    /// <inheritdoc />
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) =>
        Engine.Navigate(viewModel, ViewLocator?.ResolveViewUnsafe(viewModel, contract), parameter, resetHistory: true);

    /// <summary>Navigates the resolved ViewModel/View pair and resets history.</summary>
    /// <param name="resolution">The resolved navigation pair.</param>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        Engine.Navigate(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: true);
    }

    /// <summary>Requests navigation to the previous history entry when backward navigation is enabled and available.</summary>
    /// <param name="parameter">Optional data passed to the destination view model in the navigation notification.</param>
    /// <returns>The view model resolved for the previous entry, or the existing destination if no request was made. May be null.</returns>
    public IRxObject? NavigateBack(object? parameter = null) =>
        Engine.NavigateBack(parameter) ?? Engine.RequestedViewModel;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        Setup();
        base.OnApplyTemplate();
    }

    /// <summary>Refreshes this instance.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Refresh() => Engine.Refresh();

    /// <summary>Setups this instance.</summary>
    /// <exception cref="ArgumentNullException">Navigation Host Name not set.</exception>
    /// <exception cref="ArgumentException">Thrown when <c>string.IsNullOrWhiteSpace(HostName)</c>.</exception>
    public void Setup()
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(HostName);
        Engine.Setup(observeOnMainThread: true);
    }

    /// <inheritdoc/>
    void IRoutedNavigationSurface.Show(IViewFor view, NavigationType navigationType) => Content = view;

    /// <inheritdoc/>
    void IRoutedNavigationSurface.UpdateBackState(bool hasPreviousEntry) => CanNavigateBack = hasPreviousEntry;

    /// <inheritdoc/>
    IRxObject? IRoutedNavigationSurface.ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) =>
        AppLocator.Current.GetService(viewModelType) as IRxObject ?? recorded;

    /// <inheritdoc/>
    IViewFor? IRoutedNavigationSurface.ResolveBackView(IRxObject viewModel, IViewFor? recorded) => ViewLocator?.ResolveView(viewModel) ?? recorded;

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
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0 || !disposing)
        {
            return;
        }

        Engine.Dispose();
    }
}
