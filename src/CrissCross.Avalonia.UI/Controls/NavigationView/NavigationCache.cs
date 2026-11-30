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

/// <summary>Navigation cache for storing page instances.</summary>
internal sealed class NavigationCache
{
    /// <summary>Provides the _entries member.</summary>
    private readonly Dictionary<Type, object?> _entries = [];

    /// <summary>Remembers the specified entry type.</summary>
    /// <param name="entryType">Type of the entry.</param>
    /// <param name="cacheMode">The cache mode.</param>
    /// <param name="generate">The generate function.</param>
    /// <returns>The cached or generated instance.</returns>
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

    /// <summary>Clears the cache.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Clear() => _entries.Clear();
}
