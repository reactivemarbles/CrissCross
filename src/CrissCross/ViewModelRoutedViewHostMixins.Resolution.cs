// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Splat;

#if REACTIVE_SHIM
using BooleanReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<bool>;
#else
using BooleanReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<bool>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Provides navigation helpers for routed view hosts.</summary>
public static partial class ViewModelRoutedViewHostMixins
{
    /// <summary>Gets the active disposable collection for a navigation event.</summary>
    /// <param name="args">The navigation event args.</param>
    /// <returns>The active disposable collection.</returns>
    internal static CompositeDisposable GetCurrentViewDisposable(IViewModelNavigationEventArgs args)
    {
        CompositeDisposable? previous;
        CompositeDisposable current;
        lock (_gate)
        {
            if (CurrentViewDisposable.TryGetValue(args.HostName!, out previous) && args.NavigationType != NavigationType.New)
            {
                return previous;
            }

            current = new();
            CurrentViewDisposable[args.HostName!] = current;
        }

        // This runs code from the previous view, so it must not hold the lock.
        previous?.Dispose();
        return current;
    }

    /// <summary>Gets the signal that carries the pending navigations of a host.</summary>
    /// <param name="hostName">The host name.</param>
    /// <param name="results">The signal, when the host is registered.</param>
    /// <returns><c>true</c> when the host is registered; otherwise, <c>false</c>.</returns>
    internal static bool TryGetResultNavigating(string hostName, [NotNullWhen(true)] out Signal<IViewModelNavigatingEventArgs>? results)
    {
        lock (_gate)
        {
            return ResultNavigating.TryGetValue(hostName, out results);
        }
    }

    /// <summary>Copies the registered hosts, so that they can be called without holding the lock.</summary>
    /// <returns>The registered hosts. A host with several names appears once for each name.</returns>
    internal static IViewModelRoutedViewHost[] GetNavigationHosts()
    {
        lock (_gate)
        {
            return [.. NavigationHost.Values];
        }
    }

    /// <summary>Gets the registered bidirectional navigator.</summary>
    /// <returns>The registered navigator.</returns>
    /// <exception cref="InvalidOperationException">Neither a navigator nor a registry is registered.</exception>
    internal static IBidirectionalNavigator GetRequiredNavigator() =>
        AppLocator.Current.GetService<IBidirectionalNavigator>()
        ?? (AppLocator.Current.GetService<INavigationRegistry>()
            ?? throw new InvalidOperationException("No bidirectional navigation registry has been registered.")).CreateNavigator();

    /// <summary>Attempts to resolve a navigation host by name.</summary>
    /// <param name="hostName">The requested host name.</param>
    /// <param name="host">The resolved host.</param>
    /// <returns><c>true</c> when a host was found; otherwise, <c>false</c>.</returns>
    internal static bool TryGetNavigationHost(string? hostName, [NotNullWhen(true)] out IViewModelRoutedViewHost? host)
    {
        lock (_gate)
        {
            if (string.IsNullOrWhiteSpace(hostName))
            {
                using var hosts = NavigationHost.Values.GetEnumerator();
                host = hosts.MoveNext() ? hosts.Current : null;
                return host is not null;
            }

            if (NavigationHost.TryGetValue(hostName!, out host))
            {
                return true;
            }

            foreach (var existingHost in NavigationHost.Values)
            {
                if (!string.Equals(existingHost.Name, hostName, StringComparison.Ordinal))
                {
                    continue;
                }

                host = existingHost;
                AliasNavigationHost(hostName!, host);
                return true;
            }

            return false;
        }
    }

    /// <summary>Gets a required navigation host or throws a descriptive exception.</summary>
    /// <param name="hostName">The requested host name.</param>
    /// <returns>The resolved host.</returns>
    /// <exception cref="KeyNotFoundException">The operation cannot complete.</exception>
    internal static IViewModelRoutedViewHost GetRequiredNavigationHost(string? hostName)
    {
        if (TryGetNavigationHost(hostName, out var host))
        {
            return host;
        }

        var requestedHostName = string.IsNullOrWhiteSpace(hostName) ? "<default>" : hostName;
        throw new KeyNotFoundException($"Navigation host '{requestedHostName}' has not been registered.");
    }

    /// <summary>Navigates to a resolved view model service when one is available.</summary>
    /// <param name="viewHost">The view host.</param>
    /// <param name="rxObject">The view model type.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The navigation parameter.</param>
    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode(
        "Resolving a view from a runtime view model type requires runtime type inspection.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode(
        "Resolving a view from a runtime view model type may require members removed by trimming.")]
    private static void NavigateResolvedView(
        IViewModelRoutedViewHost viewHost,
        Type rxObject,
        string? contract,
        object? parameter)
    {
        ArgumentExceptionHelper.ThrowIfNull(rxObject);
        if (AppLocator.Current.GetService(rxObject, contract) is not IRxObject toViewModel)
        {
            return;
        }

        viewHost.Navigate(toViewModel, contract, parameter);
    }

    /// <summary>Navigates to the navigation pair resolved from a caller-facing key.</summary>
    /// <param name="viewHost">The view host.</param>
    /// <param name="navigationKey">The caller-facing view model or view lookup key.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The navigation parameter.</param>
    /// <exception cref="InvalidOperationException">Thrown when <c>viewHost is not IResolvedViewModelRoutedViewHost resolvedViewHost</c>.</exception>
    private static void NavigateResolvedNavigationKey(
        IViewModelRoutedViewHost viewHost,
        Type navigationKey,
        string? contract,
        object? parameter)
    {
        if (viewHost is not IResolvedViewModelRoutedViewHost resolvedViewHost)
        {
            throw new InvalidOperationException(
                "The registered navigation host does not support resolved ViewModel/View navigation.");
        }

        ArgumentExceptionHelper.ThrowIfNull(navigationKey);
        var navigator = GetRequiredNavigator();
        _ = navigator
            .NavigateViewModel(
                navigationKey,
                new NavigationRequestOptions { Contract = contract, Parameter = parameter })
            .Subscribe(
                resolvedViewHost.Navigate,
                error =>
                {
                    if (error is not NavigationResolutionException)
                    {
                        throw error;
                    }

                    _ = navigator
                        .NavigateView(
                            navigationKey,
                            new NavigationRequestOptions { Contract = contract, Parameter = parameter })
                        .Subscribe(resolvedViewHost.Navigate, static fallbackError => throw fallbackError);
                });
    }

    /// <summary>Throws when no navigation hosts are registered.</summary>
    /// <exception cref="InvalidOperationException">The operation is not valid in the current state.</exception>
    private static void EnsureNavigationHostAvailable()
    {
        lock (_gate)
        {
            if (NavigationHost.Count != 0)
            {
                return;
            }
        }

        throw new InvalidOperationException(
            "No navigation host registered, please ensure that the NavigationShell has a Name.");
    }

    /// <summary>Attempts to resolve a setup signal for a host key.</summary>
    /// <param name="hostName">The requested host name.</param>
    /// <param name="host">The resolved navigation host.</param>
    /// <param name="whenSetup">The setup signal.</param>
    /// <returns><c>true</c> when a setup signal was found; otherwise, <c>false</c>.</returns>
    private static bool TryGetSetupSubject(
        string? hostName,
        IViewModelRoutedViewHost host,
        out BooleanReplaySignal? whenSetup)
    {
        lock (_gate)
        {
            if (hostName is not null && !string.IsNullOrWhiteSpace(hostName) && WhenSetupSubjects.TryGetValue(hostName, out whenSetup))
            {
                return true;
            }

            var logicalHostName = host.HostName;
            return (logicalHostName is not null && !string.IsNullOrWhiteSpace(logicalHostName) && WhenSetupSubjects.TryGetValue(logicalHostName, out whenSetup))
                || WhenSetupSubjects.TryGetValue(host.Name, out whenSetup);
        }
    }

    /// <summary>Adds an alias for an existing navigation host.</summary>
    /// <param name="hostName">The alias host name.</param>
    /// <param name="host">The existing host.</param>
    private static void AliasNavigationHost(string hostName, IViewModelRoutedViewHost host)
    {
        lock (_gate)
        {
            AddIfMissing(NavigationHost, hostName, host);
            AddIfMissing(WhenSetupSubjects, hostName, new(1));
            AddIfMissing(CurrentViewDisposable, hostName, []);
            AddIfMissing(ResultNavigating, hostName, new());
        }
    }
}
