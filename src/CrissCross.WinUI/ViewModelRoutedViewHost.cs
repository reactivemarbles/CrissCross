// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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
public partial class ViewModelRoutedViewHost : ContentControl, IResolvedViewModelRoutedViewHost, IDisposable, IRoutedNavigationSurface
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
        new(true, static (host, _) => ((ViewModelRoutedViewHost)host).Engine.PublishBackState()));

    /// <summary>Identifies the <see cref="NavigationTransitions"/> dependency property.</summary>
    public static readonly DependencyProperty NavigationTransitionsProperty = DependencyProperty.Register(
        nameof(NavigationTransitions),
        typeof(TransitionCollection),
        typeof(ViewModelRoutedViewHost),
        new(null));

    /// <summary>Explains the limitations of dynamic ReactiveUI lookup.</summary>
    private const string RuntimeLookupMessage = "Runtime view lookup may require members removed by trimming or native AOT.";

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
    public IObservable<bool?> CanNavigateBackObservable => Engine.CanNavigateBackObservable;

    /// <inheritdoc/>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Engine.CurrentViewModel;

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
    public ObservableCollection<Type?> NavigationStack => Engine.NavigationStack;

    /// <summary>Gets the WinUI transitions used for routed content. The default is an entrance transition.</summary>
    public TransitionCollection? NavigationTransitions => (TransitionCollection?)GetValue(NavigationTransitionsProperty);

    /// <inheritdoc/>
    public bool RequiresSetup => !_disposed;

    /// <inheritdoc/>
    bool IRoutedNavigationSurface.HasContent => Content is not null;

    /// <summary>Gets the engine that runs navigation for this host.</summary>
    private RoutedNavigationEngine Engine => field ??= new(this, this);

    /// <inheritdoc/>
    public void Setup()
    {
        ObjectDisposedExceptionHelper.ThrowIf(_disposed, this);
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(HostName);
        Engine.Setup(observeOnMainThread: false);
    }

    /// <inheritdoc/>
    void IRoutedNavigationSurface.Show(IViewFor view, NavigationType navigationType)
    {
        ContentTransitions = Attribute.IsDefined(view.GetType(), typeof(DisableAnimationAttribute)) ? null : NavigationTransitions;
        Content = view;
    }

    /// <inheritdoc/>
    void IRoutedNavigationSurface.UpdateBackState(bool hasPreviousEntry) => CanNavigateBack = NavigateBackIsEnabled == true && hasPreviousEntry;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IRxObject? IRoutedNavigationSurface.ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) =>
        recorded;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IViewFor? IRoutedNavigationSurface.ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded;

    /// <inheritdoc/>
    public void ClearHistory()
    {
        Engine.ClearHistory();
        Engine.PublishBackState();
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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter = null) => Engine.NavigateBack(parameter);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Refresh() => Engine.Refresh();

    /// <summary>Unregisters the host and releases the navigation journal and subscriptions.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Disconnects the route without disposing the visible view or its history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Unregister() => Engine.Unregister();

    /// <summary>Releases the host's navigation resources.</summary>
    /// <param name="disposing">Whether managed resources should be disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _disposed)
        {
            return;
        }

        _disposed = true;
        Engine.Dispose();
        NavigationStack.Clear();
        Content = null;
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
        ArgumentExceptionHelper.ThrowIfNull(viewModel);
        NavigateCore(viewModel, ViewLocator?.ResolveView(viewModel, contract), parameter, resetHistory);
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
        ArgumentExceptionHelper.ThrowIfNull(viewModel);
        NavigateCore(viewModel, ViewLocator?.ResolveView((object)viewModel, contract), parameter, resetHistory);
    }

    /// <summary>Starts a request that already contains a resolved WinUI view.</summary>
    /// <param name="resolution">The resolved view model and view.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    private void NavigateResolved(NavigationResolution resolution, bool resetHistory)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        NavigateCore(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory);
    }

    /// <summary>Publishes a pending request and serializes navigation initiated by notification handlers.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="view">The resolved view.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    /// <exception cref="ArgumentException">The resolved view is not a WinUI element.</exception>
    private void NavigateCore(IRxObject viewModel, IViewFor? view, object? parameter, bool resetHistory)
    {
        if (view is not (null or UIElement))
        {
            throw new ArgumentException("The resolved view must be a WinUI UIElement.", nameof(view));
        }

        Engine.Navigate(viewModel, view, parameter, resetHistory);
    }
}
