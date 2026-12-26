// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides target-compatible string operations for navigation controls.</summary>
internal static class NavigationStringHelper
{
    /// <summary>Checks whether a string contains a value using ordinal comparison.</summary>
    /// <param name="source">The string to search.</param>
    /// <param name="value">The value to find.</param>
    /// <returns>True when the value is found.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool ContainsOrdinal(string source, string value) =>
#if NETFRAMEWORK
        source.IndexOf(value, StringComparison.Ordinal) >= 0;
#else
        source.Contains(value, StringComparison.Ordinal);
#endif
}
