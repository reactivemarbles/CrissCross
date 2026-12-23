// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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
public partial class ViewModelRoutedViewHost : UserControl, IResolvedViewModelRoutedViewHost, IRoutedNavigationSurface
{
    /// <summary>Stores the control currently attached to the host.</summary>
    private Control? _content;

    /// <summary>Tracks whether the host has released its resources.</summary>
    private bool _disposedValue;

    /// <summary>Initializes static members of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    static ViewModelRoutedViewHost() => _ = RxState.DefaultExceptionHandler;

    /// <summary>Initializes a new instance of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    public ViewModelRoutedViewHost()
    {
        InitializeComponent();
        ViewLocator = AppLocator.Current.GetService<IViewLocator>();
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
    public IObservable<bool?> CanNavigateBackObservable => Engine.CanNavigateBackObservable;

    /// <summary>Gets the stream of view models as navigation activates them.</summary>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Engine.CurrentViewModel;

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
    public ObservableCollection<Type?> NavigationStack => Engine.NavigationStack;

    /// <summary>Gets a value indicating whether this host needs a setup call to subscribe to navigation results.</summary>
    /// <value>Always <see langword="true"/>.</value>
    public bool RequiresSetup => true;

    /// <inheritdoc/>
    bool IRoutedNavigationSurface.HasContent => Content is not null;

    /// <summary>Gets the engine that runs navigation for this host.</summary>
    private RoutedNavigationEngine Engine => field ??= new(this, this);

    /// <summary>Clears both navigation history and cached views without removing the displayed control.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => Engine.ClearHistory();

    /// <summary>Navigates a view model instance whose type is known at compile time.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject =>
        Engine.Navigate(viewModel, viewModel is null ? ViewLocator?.ResolveView<T>(contract) : ViewLocator?.ResolveView<T>(viewModel, contract), parameter, resetHistory: false);

    /// <summary>Finds a view from the view model's runtime type and requests navigation.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) => Engine.Navigate(viewModel, ViewLocator?.ResolveViewUnsafe(viewModel, contract), parameter, resetHistory: false);

    /// <summary>Requests navigation using an already resolved view and view model.</summary>
    /// <param name="resolution">The destination view, view model, and navigation data.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    public void Navigate(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        Engine.Navigate(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: false);
    }

    /// <summary>Navigates a view model instance whose type is known at compile time and resets history.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject =>
        Engine.Navigate(viewModel, viewModel is null ? ViewLocator?.ResolveView<T>(contract) : ViewLocator?.ResolveView<T>(viewModel, contract), parameter, resetHistory: true);

    /// <summary>Resolves a view at runtime and clears history if the navigation proceeds.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The optional contract that selects a view registration.</param>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model instance requires ReactiveUI runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model instance may require members removed by trimming.")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) =>
        Engine.Navigate(viewModel, ViewLocator?.ResolveViewUnsafe(viewModel, contract), parameter, resetHistory: true);

    /// <summary>Requests navigation to a resolved view and clears history if the navigation proceeds.</summary>
    /// <param name="resolution">The destination view, view model, and navigation data.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        Engine.Navigate(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: true);
    }

    /// <summary>Requests a return to the previous entry if back navigation is enabled and history permits it.</summary>
    /// <param name="parameter">The optional data passed to navigation callbacks.</param>
    /// <returns>The stored destination view model, which can be null. This result does not confirm that the request completed.</returns>
    public IRxObject? NavigateBack(object? parameter = null) =>
        Engine.NavigateBack(parameter) ?? Engine.RequestedViewModel;

    /// <summary>Restores missing content and trims history to the latest entry when back navigation is disabled.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IViewModelRoutedViewHost.Refresh() => Engine.Refresh();

    /// <summary>Subscribes to this host's navigation results and observes them on the main thread.</summary>
    /// <exception cref="ArgumentException">The host name is null, empty, or whitespace.</exception>
    /// <remarks>If the name is not registered, the method does not subscribe.</remarks>
    public void Setup()
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(HostName);
        Engine.Setup(observeOnMainThread: true);
    }

    /// <inheritdoc/>
    void IRoutedNavigationSurface.Show(IViewFor view, NavigationType navigationType) => Content = (Control)view;

    /// <inheritdoc/>
    void IRoutedNavigationSurface.UpdateBackState(bool hasPreviousEntry) => CanNavigateBack = hasPreviousEntry;

    /// <inheritdoc/>
    IRxObject? IRoutedNavigationSurface.ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) =>
        AppLocator.Current.GetService(viewModelType) as IRxObject ?? recorded;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IViewFor? IRoutedNavigationSurface.ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded;
}
