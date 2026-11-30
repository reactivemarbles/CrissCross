// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics.CodeAnalysis;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Provides guard helpers for target frameworks with different BCL guard API surfaces.</summary>
internal static class ThrowHelper
{
    /// <summary>Throws when a required value is null.</summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentNullException">The value is null.</exception>
#if NET6_0_OR_GREATER
    internal static void ThrowIfNull([NotNull] object? value, string paramName) =>
        ArgumentNullException.ThrowIfNull(value, paramName);
#else
    internal static void ThrowIfNull([NotNull] object? value, string paramName)
    {
        if (value is not null)
        {
            return;
        }

        throw new ArgumentNullException(paramName);
    }
#endif

    /// <summary>Throws when a required unsigned integer value is zero.</summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <param name="message">The exception message to use when the value is zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is outside its allowed range.</exception>
    internal static void ThrowIfZero(uint value, string paramName, string? message = null)
    {
        if (value != 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, message);
    }

    /// <summary>Throws when an object has already been disposed.</summary>
    /// <param name="condition">A value indicating whether the object is disposed.</param>
    /// <param name="instance">The disposed object instance.</param>
    /// <exception cref="ObjectDisposedException">The condition is true.</exception>
#if NET8_0_OR_GREATER
    internal static void ThrowIfDisposed(bool condition, object instance) =>
        ObjectDisposedException.ThrowIf(condition, instance);
#else
    internal static void ThrowIfDisposed(bool condition, object instance)
    {
        if (!condition)
        {
            return;
        }

        throw new ObjectDisposedException(instance.GetType().Name);
    }
#endif
}
