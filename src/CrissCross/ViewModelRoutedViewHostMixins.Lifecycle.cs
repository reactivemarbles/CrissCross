// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Provides navigation host lifecycle helpers.</summary>
public static partial class ViewModelRoutedViewHostMixins
{
    /// <summary>Unregisters every navigation host alias still owned by the specified host.</summary>
    /// <param name="viewHost">The view host being disposed.</param>
    internal static void UnregisterNavigationHost(IViewModelRoutedViewHost viewHost)
    {
        ArgumentExceptionHelper.ThrowIfNull(viewHost);
        var hostKeys = new List<string>();
        List<IDisposable> released = [];

        lock (_gate)
        {
            foreach (var pair in NavigationHost)
            {
                if (ReferenceEquals(pair.Value, viewHost))
                {
                    hostKeys.Add(pair.Key);
                }
            }

            foreach (var hostKey in hostKeys)
            {
                _ = NavigationHost.Remove(hostKey);
                TakeHostState(hostKey, released);
            }
        }

        DisposeAll(released);
    }

    /// <summary>Removes what is stored for a host name. The caller holds the lock.</summary>
    /// <param name="key">The host name.</param>
    /// <param name="released">Receives the removed items, for the caller to dispose after it releases the lock.</param>
    private static void TakeHostState(string key, List<IDisposable> released)
    {
        Take(CurrentViewDisposable, key, released);
        Take(ResultNavigating, key, released);
        Take(WhenSetupSubjects, key, released);
    }

    /// <summary>Moves a value from a dictionary to the list of items to dispose.</summary>
    /// <typeparam name="TDisposable">The disposable value type.</typeparam>
    /// <param name="dictionary">The dictionary to update.</param>
    /// <param name="key">The key to remove.</param>
    /// <param name="released">Receives the removed value.</param>
    private static void Take<TDisposable>(Dictionary<string, TDisposable> dictionary, string key, List<IDisposable> released)
        where TDisposable : IDisposable
    {
        if (!dictionary.TryGetValue(key, out var disposable))
        {
            return;
        }

        _ = dictionary.Remove(key);
        released.Add(disposable);
    }

    /// <summary>Disposes items that left the shared state. This runs code from views, so the lock must be free.</summary>
    /// <param name="released">The items to dispose.</param>
    private static void DisposeAll(List<IDisposable> released)
    {
        foreach (var item in released)
        {
            item.Dispose();
        }
    }
}
