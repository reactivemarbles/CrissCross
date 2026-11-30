// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Stores page instances by page type so that later navigations can use them again.</summary>
internal sealed class NavigationCache
{
    /// <summary>The cached page instances, keyed by page type.</summary>
    private readonly Dictionary<Type, object?> _entries = [];

    /// <summary>Gets the instance for a page type, and creates and stores it if the cache does not hold it.</summary>
    /// <param name="entryType">The page type used as the cache key. If <see langword="null"/>, the method creates nothing.</param>
    /// <param name="cacheMode">The cache mode. <see cref="NavigationCacheMode.Disabled"/> creates a new instance on every call and stores nothing.</param>
    /// <param name="generate">The function that creates a new instance.</param>
    /// <returns>The cached or new instance. The value is <see langword="null"/> if <paramref name="entryType"/> is <see langword="null"/> or the instance is <see langword="null"/>.</returns>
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

        ref var value = ref CollectionsMarshal.GetValueRefOrAddDefault(_entries, entryType, out var exists);
        if (!exists)
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine(
                $"{entryType} not found in cache, generating instance using action...");
#endif

            value = generate.Invoke();
        }

#if DEBUG
        System.Diagnostics.Debug.WriteLine($"{entryType} found in cache.");
#endif

        return value;
    }

    /// <summary>Removes all stored page instances from the cache.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Clear() => _entries.Clear();
}
