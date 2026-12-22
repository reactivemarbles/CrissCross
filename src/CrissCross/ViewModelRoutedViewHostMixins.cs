// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using BooleanReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<bool>;
using UnitReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Reactive.Unit>;
#else
using BooleanReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<bool>;
using UnitReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<ReactiveUI.Primitives.RxVoid>;
#endif
using ReactiveUI;

#if REACTIVE_SHIM
[assembly: InternalsVisibleTo("CrissCross.Reactive.Tests")]
#else
[assembly: InternalsVisibleTo("CrissCross.Tests")]
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Provides navigation helpers for routed view hosts.</summary>
public static partial class ViewModelRoutedViewHostMixins
{
    /// <summary>Coordinates access to shared navigation host state.</summary>
    private static readonly Lock _gate = new();

    /// <summary>Gets the signal that at least one navigation host setup has completed.</summary>
    internal static UnitReplaySignal ASetupCompleted { get; } = new(1);

    /// <summary>Gets the view-scoped disposables by navigation host name.</summary>
    internal static Dictionary<string, CompositeDisposable> CurrentViewDisposable { get; } = [];

    /// <summary>Gets the registered navigation hosts by name.</summary>
    internal static Dictionary<string, IViewModelRoutedViewHost> NavigationHost { get; } = [];

    /// <summary>Gets the navigating event signals by host name.</summary>
    internal static Dictionary<string, Signal<IViewModelNavigatingEventArgs>> ResultNavigating { get; } = [];

    /// <summary>Gets the completed navigation event signal.</summary>
    internal static Signal<IViewModelNavigationEventArgs> SetWhenNavigated { get; } = new();

    /// <summary>Gets the pending navigation event signal.</summary>
    internal static Signal<IViewModelNavigatingEventArgs> SetWhenNavigating { get; } = new();

    /// <summary>Gets the setup-completion signals by host name.</summary>
    internal static Dictionary<string, BooleanReplaySignal> WhenSetupSubjects { get; } = [];

    /// <summary>Provides navigation event helpers.</summary>
    /// <param name="navigation">The navigation notification owner.</param>
    extension(INotifiyNavigation navigation)
    {
        /// <summary>Registers a handler for navigation-from notifications.</summary>
        /// <param name="handler">The navigation handler.</param>
        public void WhenNavigatedFrom(Action<IViewModelNavigationEventArgs> handler)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(handler);

            navigation.ISetupNavigatedFrom = true;
            var vm = GetRoutableViewModel(navigation);
            _ = SetWhenNavigated
                .Where(x => x.From is not null && HasSameName(x.From, vm))
                .Subscribe(args =>
                {
                    handler(args);
                    args.From!.WhenNavigatedFrom(args);
                })
                .DisposeWith(navigation.CleanUp);
        }

        /// <summary>Registers a handler for navigation-to notifications.</summary>
        /// <param name="handler">The navigation handler.</param>
        public void WhenNavigatedTo(Action<IViewModelNavigationEventArgs, CompositeDisposable> handler)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(handler);

            navigation.ISetupNavigatedTo = true;
            var vm = GetRoutableViewModel(navigation);
            _ = SetWhenNavigated
                .Where(x => HasSameName(x.To, vm))
                .Subscribe(args =>
                {
                    var disposable = GetCurrentViewDisposable(args);
                    handler(args, disposable);
                    args.To?.WhenNavigatedTo(args, disposable);
                })
                .DisposeWith(navigation.CleanUp);
        }

        /// <summary>Registers a handler for pending navigation notifications.</summary>
        /// <param name="handler">The navigation handler.</param>
        public void WhenNavigating(Func<IViewModelNavigatingEventArgs, IViewModelNavigatingEventArgs> handler)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(handler);

            navigation.ISetupNavigating = true;
            var vm = GetRoutableViewModel(navigation);
            _ = SetWhenNavigating
                .Where(x => x?.From is null || HasSameName(x.From, vm))
                .Subscribe(args =>
                {
                    if (args is null)
                    {
                        return;
                    }

                    if (args.From is not null)
                    {
                        _ = handler(args);
                    }

                    args.From?.WhenNavigating(args);
                    if (!TryGetResultNavigating(args.HostName!, out var resultNavigating))
                    {
                        return;
                    }

                    resultNavigating.OnNext(args);
                })
                .DisposeWith(navigation.CleanUp);
        }
    }

    /// <summary>Provides setup helpers for navigation hosts.</summary>
    /// <param name="navigation">The navigation setup owner.</param>
    extension(ISetNavigation navigation)
    {
        /// <summary>Sets the main navigation host.</summary>
        /// <param name="viewHost">The view host.</param>
        public void SetMainNavigationHost(IViewModelRoutedViewHost viewHost)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(viewHost);

            var hostKeys = CreateHostKeys(navigation, viewHost);
            var hostKey = hostKeys[0];
            EnsureViewHostName(viewHost, hostKey, hostKeys);
            RegisterNavigationHostAliases(hostKeys, viewHost);
            SetupViewHostIfRequired(viewHost);
            ASetupCompleted.OnNext(Unit.Default);
            PublishHostSetup(hostKeys);
        }
    }

    /// <summary>Provides host-name based navigation helpers.</summary>
    /// <param name="navigation">The hosted navigation owner.</param>
    extension(IUseHostedNavigation navigation)
    {
        /// <summary>Gets a value indicating whether the named host can navigate back.</summary>
        /// <returns>An observable back-navigation state.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IObservable<bool> CanNavigateBack() => navigation.CanNavigateBack(string.Empty);

        /// <summary>Gets a value indicating whether the named host can navigate back.</summary>
        /// <param name="hostName">Name of the host.</param>
        /// <returns>An observable back-navigation state.</returns>
        public IObservable<bool> CanNavigateBack(string hostName)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            return Observable.Create<bool>(observer =>
            {
                var disposable = new CompositeDisposable();
                _ = navigation
                    .WhenSetup(hostName)
                    .Subscribe(unused =>
                    {
                        if (hostName is null || !TryGetNavigationHost(hostName, out var host))
                        {
                            return;
                        }

                        _ = host
                            .CanNavigateBackObservable.DistinctUntilChanged()
                            .Subscribe(x => observer.OnNext(x == true))
                            .DisposeWith(disposable);
                    })
                    .DisposeWith(disposable);

                observer.OnNext(false);
                return disposable;
            });
        }

        /// <summary>Clears the history for the named navigation host.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClearHistory() => navigation.ClearHistory(string.Empty);

        /// <summary>Clears the history for the named navigation host.</summary>
        /// <param name="hostName">Name of the host.</param>
        public void ClearHistory(string hostName)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            EnsureNavigationHostAvailable();
            GetRequiredNavigationHost(hostName).ClearHistory();
        }

        /// <summary>Navigates backward on the named host.</summary>
        /// <returns>The target view model.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IRxObject? NavigateBack() => navigation.NavigateBack(string.Empty, null);

        /// <summary>Navigates backward on the named host.</summary>
        /// <param name="hostName">Name of the host.</param>
        /// <returns>The target view model.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IRxObject? NavigateBack(string? hostName) => navigation.NavigateBack(hostName, null);

        /// <summary>Navigates backward on the named host.</summary>
        /// <param name="hostName">Name of the host.</param>
        /// <param name="parameter">The navigation parameter.</param>
        /// <returns>The target view model.</returns>
        public IRxObject? NavigateBack(string? hostName, object? parameter)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            EnsureNavigationHostAvailable();
            return GetRequiredNavigationHost(hostName).NavigateBack(parameter);
        }

        /// <summary>Navigates the named host to the requested view model type.</summary>
        /// <typeparam name="T">The view model type.</typeparam>
        /// <param name="request">The typed navigation request.</param>
        public void NavigateToView<T>(NavigationKeyRequest<T> request)
            where T : class, IRxObject
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(request);
            EnsureNavigationHostAvailable();
            GetRequiredNavigationHost(request.Options.HostName).Navigate(request);
        }

        /// <summary>Navigates the named host to the requested view model type.</summary>
        /// <param name="rxObject">The view model type.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
            "Resolving a view from a runtime view model type requires runtime type inspection.")]
        [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
            "Resolving a view from a runtime view model type may require members removed by trimming.")]
        public void NavigateToView(Type rxObject) =>
            navigation.NavigateToView(rxObject, new());

        /// <summary>Navigates the named host to the requested view model type.</summary>
        /// <param name="rxObject">The view model type.</param>
        /// <param name="options">The navigation request options.</param>
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
            "Resolving a view from a runtime view model type requires runtime type inspection.")]
        [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
            "Resolving a view from a runtime view model type may require members removed by trimming.")]
        public void NavigateToView(Type rxObject, NavigationRequestOptions options)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(options);
            EnsureNavigationHostAvailable();
            NavigateResolvedView(
                GetRequiredNavigationHost(options.HostName),
                rxObject,
                options.Contract,
                options.Parameter);
        }

        /// <summary>Navigates the named host to the registered navigation key.</summary>
        /// <typeparam name="TNavigationKey">The caller-facing view model or view lookup key.</typeparam>
        /// <param name="request">The typed navigation request.</param>
        public void NavigateTo<TNavigationKey>(NavigationKeyRequest<TNavigationKey> request)
            where TNavigationKey : class
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(request);
            EnsureNavigationHostAvailable();
            NavigateResolvedNavigationKey(
                GetRequiredNavigationHost(request.Options.HostName),
                typeof(TNavigationKey),
                request.Options.Contract,
                request.Options.Parameter);
        }

        /// <summary>Navigates the named host to the registered navigation key.</summary>
        /// <param name="navigationKey">The caller-facing view model or view lookup key.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void NavigateTo(Type navigationKey) =>
            navigation.NavigateTo(navigationKey, new());

        /// <summary>Navigates the named host to the registered navigation key.</summary>
        /// <param name="navigationKey">The caller-facing view model or view lookup key.</param>
        /// <param name="options">The navigation request options.</param>
        public void NavigateTo(Type navigationKey, NavigationRequestOptions options)
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(options);
            EnsureNavigationHostAvailable();
            NavigateResolvedNavigationKey(
                GetRequiredNavigationHost(options.HostName),
                navigationKey,
                options.Contract,
                options.Parameter);
        }

        /// <summary>Navigates the named host to the requested view model type and clears history.</summary>
        /// <typeparam name="T">The view model type.</typeparam>
        /// <param name="request">The typed navigation request.</param>
        public void NavigateToViewAndClearHistory<T>(NavigationKeyRequest<T> request)
            where T : class, IRxObject
        {
            ArgumentExceptionHelper.ThrowIfNull(navigation);
            ArgumentExceptionHelper.ThrowIfNull(request);
            EnsureNavigationHostAvailable();
            GetRequiredNavigationHost(request.Options.HostName).NavigateAndReset(request);
        }

        /// <summary>Notifies when the named host is setup.</summary>
        /// <returns>An observable setup state.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IObservable<bool> WhenSetup() => navigation.WhenSetup(string.Empty);

        /// <summary>Notifies when the named host is setup.</summary>
        /// <param name="hostName">Name of the host.</param>
        /// <returns>An observable setup state.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IObservable<bool> WhenSetup(string? hostName) =>
            Observable.Create<bool>(observer =>
            {
                ArgumentExceptionHelper.ThrowIfNull(navigation);
                var disposable = new CompositeDisposable();
                _ = ASetupCompleted
                    .Subscribe(unused =>
                    {
                        if (!TryGetNavigationHost(hostName, out var host))
                        {
                            return;
                        }

                        if (!TryGetSetupSubject(hostName, host, out var whenSetup))
                        {
                            return;
                        }

                        _ = whenSetup!.Where(static x => x).Subscribe(observer).DisposeWith(disposable);
                    })
                    .DisposeWith(disposable);
                return disposable;
            });
    }

    /// <summary>Gets the view model of an object that is also a view.</summary>
    /// <param name="navigation">The object.</param>
    /// <returns>The view model, or <see langword="null"/> if it is not a view or has no routable view model.</returns>
    internal static INotifiyRoutableViewModel? GetRoutableViewModel(INotifiyNavigation navigation) =>
        navigation is IViewFor { ViewModel: INotifiyRoutableViewModel viewModel } ? viewModel : null;

    /// <summary>Checks whether two view models have the same name. Two missing view models match.</summary>
    /// <param name="first">The first view model.</param>
    /// <param name="second">The second view model.</param>
    /// <returns>Whether the names are equal.</returns>
    internal static bool HasSameName(INotifiyRoutableViewModel? first, INotifiyRoutableViewModel? second) => first?.Name == second?.Name;
}
