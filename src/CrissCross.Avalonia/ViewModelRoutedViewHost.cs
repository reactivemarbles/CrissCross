// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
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
public class ViewModelRoutedViewHost : ReactiveTransitioningContentControl, IResolvedViewModelRoutedViewHost, IRoutedNavigationSurface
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

    /// <summary>Set to 1 after disposal starts, so that disposal runs only once.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    public ViewModelRoutedViewHost()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        ViewLocator = AppLocator.Current.GetService<IViewLocator>();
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
    public IObservable<bool?> CanNavigateBackObservable => Engine.CanNavigateBackObservable;

    /// <summary>Gets a stream of the view models that become current.</summary>
    /// <value>
    /// A shared stream that sends each view model that becomes current.
    /// </value>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Engine.CurrentViewModel;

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
    public ObservableCollection<Type?> NavigationStack => Engine.NavigationStack;

    /// <summary>Gets a value indicating whether the host needs a call to <see cref="Setup"/>.</summary>
    /// <value>
    /// Always <c>true</c>.
    /// </value>
    public bool RequiresSetup => true;

    /// <inheritdoc/>
    bool IRoutedNavigationSurface.HasContent => Content is not null;

    /// <summary>Gets the type by which the element is styled.</summary>
    /// <remarks>
    /// Usually controls are styled by their own type, but there are instances where you want
    /// an element to be styled by its base type, e.g. creating SpecialButton that
    /// derives from Button and adds extra functionality but is still styled as a regular
    /// Button. Override this property to change the style for a control class, returning the
    /// type that you wish the elements to be styled as.
    /// </remarks>
    protected override Type StyleKeyOverride => typeof(ReactiveTransitioningContentControl);

    /// <summary>Gets the engine that runs navigation for this host.</summary>
    private RoutedNavigationEngine Engine => field ??= new(this, this);

    /// <summary>Clears the navigation history. The view on screen does not change, and no back navigation notice is sent.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => Engine.ClearHistory();

    /// <summary>Navigates a view model instance whose type is known at compile time.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The name that picks one of several views for the view model, or <see langword="null"/> for the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject =>
        NavigateCore(viewModel, ViewLocator?.ResolveView<T>(viewModel, contract), parameter, resetHistory: false);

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
        NavigateCore(viewModel, ViewLocator?.ResolveViewUnsafe(viewModel, contract), parameter, resetHistory: false);

    /// <summary>Navigates to a view model and view pair that has already been resolved.</summary>
    /// <param name="resolution">The resolved view model, view and navigation parameter.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    public void Navigate(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        NavigateCore(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: false);
    }

    /// <summary>Navigates a view model instance whose type is known at compile time and resets history.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The name that picks one of several views for the view model, or <see langword="null"/> for the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject =>
        NavigateCore(viewModel, ViewLocator?.ResolveView<T>(viewModel, contract), parameter, resetHistory: true);

    /// <summary>Navigates to a view model instance by its runtime type and resets history.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">The name that picks one of several views for the view model, or <see langword="null"/> for the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    [RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateCore(viewModel, ViewLocator?.ResolveViewUnsafe(viewModel, contract), parameter, resetHistory: true);

    /// <summary>Navigates to a view model and view pair that has already been resolved, and resets history.</summary>
    /// <param name="resolution">The resolved view model, view and navigation parameter.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Neither <see cref="HostName"/> nor <see cref="Name"/> is set.</exception>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        NavigateCore(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: true);
    }

    /// <summary>Requests navigation to the previous entry in the history.</summary>
    /// <param name="parameter">Extra data passed with the navigation events. It may be <see langword="null"/>.</param>
    /// <returns>
    /// The target view model. When no request is made, it is the target of the latest earlier request. It is <see langword="null"/> when there is no target.
    /// </returns>
    /// <remarks>The request needs back navigation to be enabled and at least two history entries. It resolves the previous view model through the application locator.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter = null) => Engine.NavigateBack(parameter) ?? Engine.RequestedViewModel;

    /// <summary>Shows the current view again if the content is empty. If back navigation is disabled, it keeps only the newest history entry.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Refresh() => Engine.Refresh();

    /// <summary>
    /// Starts handling navigation results for this host name on the main thread. A repeat call replaces the earlier subscription.
    /// Nothing is subscribed if no result stream is registered for the name.
    /// </summary>
    /// <exception cref="ArgumentException">The navigation host name is not set, because both <see cref="HostName"/> and <see cref="Name"/> are blank.</exception>
    public void Setup()
    {
        EnsureHostName();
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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IViewFor? IRoutedNavigationSurface.ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded;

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

        Engine.Dispose();
    }

    /// <summary>Requests a forward navigation.</summary>
    /// <param name="viewModel">The target view model.</param>
    /// <param name="view">The resolved target view.</param>
    /// <param name="parameter">The navigation parameter.</param>
    /// <param name="resetHistory">Whether to clear the history.</param>
    private void NavigateCore(IRxObject? viewModel, IViewFor? view, object? parameter, bool resetHistory)
    {
        EnsureHostName();
        Engine.Navigate(viewModel, view, parameter, resetHistory);
    }

    /// <summary>Copies <see cref="Name"/> into <see cref="HostName"/> when it is blank.</summary>
    /// <exception cref="ArgumentException">Both names are blank.</exception>
    private void EnsureHostName()
    {
        if (string.IsNullOrWhiteSpace(HostName))
        {
            HostName = Name;
        }

        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(HostName);
    }
}
