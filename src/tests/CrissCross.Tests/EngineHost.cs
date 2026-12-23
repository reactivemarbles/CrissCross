// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CrissCross.Tests;

/// <summary>Hosts an engine without any UI framework.</summary>
internal sealed class EngineHost : IViewModelRoutedViewHost, IRoutedNavigationSurface, ISetNavigation, IDisposable
{
    /// <summary>Gets the engine under test.</summary>
    public RoutedNavigationEngine Engine => field ??= new(this, this);

    /// <summary>Gets or sets the view on screen.</summary>
    public IViewFor? Shown { get; set; }

    /// <summary>Gets the type of the latest navigation shown.</summary>
    public NavigationType LastType { get; private set; }

    /// <summary>Gets or sets the view model to create for a back target that has none recorded.</summary>
    public IRxObject? CreatedViewModel { get; set; }

    /// <summary>Gets or sets the view to create for a back target that has none recorded.</summary>
    public IViewFor? CreatedView { get; set; }

    /// <inheritdoc/>
    public ObservableCollection<Type?> NavigationStack => Engine.NavigationStack;

    /// <inheritdoc/>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Engine.CurrentViewModel;

    /// <inheritdoc/>
    public bool? CanNavigateBack { get; set; }

    /// <inheritdoc/>
    public IObservable<bool?> CanNavigateBackObservable => Engine.CanNavigateBackObservable;

    /// <inheritdoc/>
    public bool? NavigateBackIsEnabled { get; set; } = true;

    /// <inheritdoc/>
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    public string HostName { get; set; } = Guid.NewGuid().ToString();

    /// <inheritdoc/>
    public bool RequiresSetup => true;

    /// <inheritdoc/>
    public bool HasContent => Shown is not null;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => Engine.ClearHistory();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Setup() => Engine.Setup(observeOnMainThread: false);

    /// <inheritdoc/>
    public void Navigate<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => throw new NotSupportedException();

    /// <inheritdoc/>
    [RequiresDynamicCode("The interface requires it.")]
    [RequiresUnreferencedCode("The interface requires it.")]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) => throw new NotSupportedException();

    /// <inheritdoc/>
    public void NavigateAndReset<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => throw new NotSupportedException();

    /// <inheritdoc/>
    [RequiresDynamicCode("The interface requires it.")]
    [RequiresUnreferencedCode("The interface requires it.")]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) => throw new NotSupportedException();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter) => Engine.NavigateBack(parameter);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Refresh() => Engine.Refresh();

    /// <inheritdoc/>
    public void Show(IViewFor view, NavigationType navigationType)
    {
        Shown = view;
        LastType = navigationType;
    }

    /// <inheritdoc/>
    public void UpdateBackState(bool hasPreviousEntry) => CanNavigateBack = hasPreviousEntry;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) => recorded ?? CreatedViewModel;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded ?? CreatedView;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => Engine.Dispose();

    /// <summary>Creates a host and registers it under a unique name.</summary>
    /// <param name="navigateBackIsEnabled">Whether back navigation is enabled.</param>
    /// <returns>The registered host.</returns>
    internal static EngineHost Create(bool? navigateBackIsEnabled = true)
    {
        var host = new EngineHost { NavigateBackIsEnabled = navigateBackIsEnabled };
        host.SetMainNavigationHost(host);
        return host;
    }
}
