// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace CrissCross.Polyfills;

/// <summary>Polyfill for modern <see cref="ArgumentOutOfRangeException"/> guard helpers on target frameworks that predate them.</summary>
[ExcludeFromCodeCoverage]
internal static class ArgumentOutOfRangeExceptionHelper
{
    /// <summary>Throws when <paramref name="value"/> is zero.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is zero.</exception>
    internal static void ThrowIfZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IEquatable<T>
    {
        if (!value.Equals(default))
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, value, null);
    }

    /// <summary>Throws when <paramref name="value"/> is negative.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative.</exception>
    internal static void ThrowIfNegative<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IComparable<T>
    {
        if (value.CompareTo(default) >= 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, value, null);
    }

    /// <summary>Throws when <paramref name="value"/> is negative or zero.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative or zero.</exception>
    internal static void ThrowIfNegativeOrZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IComparable<T>
    {
        if (value.CompareTo(default) > 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, value, null);
    }

    /// <summary>Throws when <paramref name="value"/> does not equal <paramref name="other"/>.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="other">The required value.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentOutOfRangeException">The values differ.</exception>
    internal static void ThrowIfNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (EqualityComparer<T>.Default.Equals(value, other))
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, value, null);
    }

    /// <summary>Throws when <paramref name="value"/> is less than <paramref name="other"/>.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="other">The lower bound.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is less than <paramref name="other"/>.</exception>
    internal static void ThrowIfLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
    {
        if (value.CompareTo(other) >= 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, value, null);
    }

    /// <summary>Throws when <paramref name="value"/> is greater than <paramref name="other"/>.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="other">The upper bound.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is greater than <paramref name="other"/>.</exception>
    internal static void ThrowIfGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
    {
        if (value.CompareTo(other) <= 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, value, null);
    }

    /// <summary>Throws when <paramref name="value"/> is greater than or equal to <paramref name="other"/>.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="other">The exclusive upper bound.</param>
    /// <param name="paramName">The parameter name.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is greater than or equal to <paramref name="other"/>.</exception>
    internal static void ThrowIfGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
    {
        if (value.CompareTo(other) < 0)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(paramName, value, null);
    }
}
