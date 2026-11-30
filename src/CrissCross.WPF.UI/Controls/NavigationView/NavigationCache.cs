// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET6_0_OR_GREATER
using System.Runtime.InteropServices;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps pages by type for reuse on later visits.</summary>
internal sealed class NavigationCache
{
    /// <summary>The cached result for each requested page type.</summary>
    private readonly Dictionary<Type, object?> _entires = [];

    /// <summary>Returns a cached page or creates one using the supplied factory.</summary>
    /// <param name="entryType">The page type used as the key, or null to skip the lookup and factory.</param>
    /// <param name="cacheMode">The caching policy. Disabled mode calls the factory without caching the result.</param>
    /// <param name="generate">The factory invoked when the cache is disabled or has no entry for the type.</param>
    /// <returns>The cached or newly created page. Null means no type was supplied or the factory returned null.</returns>
    internal object? Remember(Type? entryType, NavigationCacheMode cacheMode, Func<object?> generate)
    {
        if (entryType is null)
        {
            return null;
        }

        if (cacheMode == NavigationCacheMode.Disabled)
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine(
                $"Cache for {entryType} is disabled. Generating instance using action...");
#endif

            return generate.Invoke();
        }

#if NET6_0_OR_GREATER
        ref var value = ref CollectionsMarshal.GetValueRefOrAddDefault(_entires, entryType, out var exists);
        if (exists)
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"{entryType} found in cache.");
#endif

            return value;
        }
#else
        if (_entires.TryGetValue(entryType, out var value))
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"{entryType} found in cache.");
#endif

            return value;
        }
#endif

#if DEBUG
        System.Diagnostics.Debug.WriteLine($"{entryType} not found in cache, generating instance using action...");
#endif

        value = generate.Invoke();
#if !NET6_0_OR_GREATER
        _entires.Add(entryType, value);
#endif

#if DEBUG
        System.Diagnostics.Debug.WriteLine($"{entryType} found in cache.");
#endif

        return value;
    }
}
