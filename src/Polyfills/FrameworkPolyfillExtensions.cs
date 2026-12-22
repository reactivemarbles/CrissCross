// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System;

/// <summary>Adds the modern .NET members that shared code calls to .NET Framework types.</summary>
internal static class FrameworkPolyfillExtensions
{
    /// <summary>Adds registration that does not capture the execution context.</summary>
    /// <param name="token">The token to watch.</param>
    extension(CancellationToken token)
    {
        /// <summary>Registers a cancellation callback. .NET Framework always captures the execution context.</summary>
        /// <param name="callback">The callback.</param>
        /// <param name="state">The value to pass to the callback.</param>
        /// <returns>The registration.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal CancellationTokenRegistration UnsafeRegister(Action<object?> callback, object? state) => token.Register(callback, state);
    }

    /// <summary>Adds asynchronous cancellation.</summary>
    /// <param name="source">The source to cancel.</param>
    extension(CancellationTokenSource source)
    {
        /// <summary>Cancels the source and runs its callbacks on the thread pool.</summary>
        /// <returns>A task that completes when the callbacks have run.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task CancelAsync() => Task.Run(source.Cancel);
    }

    /// <summary>Adds a conditional insert to dictionaries.</summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary to update.</param>
    extension<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
        where TKey : notnull
    {
        /// <summary>Adds a value unless the key is present.</summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>Whether the value was added.</returns>
        internal bool TryAdd(TKey key, TValue value)
        {
            if (dictionary.ContainsKey(key))
            {
                return false;
            }

            dictionary.Add(key, value);
            return true;
        }
    }

    /// <summary>Adds typed parsing to <see cref="Enum"/>.</summary>
    extension(Enum)
    {
        /// <summary>Parses the name or number of an enum member.</summary>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="value">The text.</param>
        /// <returns>The member.</returns>
        internal static TEnum Parse<TEnum>(string value)
            where TEnum : struct => (TEnum)Enum.Parse(typeof(TEnum), value);
    }

    /// <summary>Adds clamping to <see cref="Math"/>.</summary>
    extension(Math)
    {
        /// <summary>Limits a value to a range.</summary>
        /// <param name="value">The value.</param>
        /// <param name="min">The lowest result.</param>
        /// <param name="max">The highest result.</param>
        /// <returns>The value, or the nearest bound.</returns>
        /// <exception cref="ArgumentException"><paramref name="min"/> is greater than <paramref name="max"/>.</exception>
        internal static double Clamp(double value, double min, double max)
        {
            ThrowIfReversed(min, max);
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }

        /// <summary>Limits a value to a range.</summary>
        /// <param name="value">The value.</param>
        /// <param name="min">The lowest result.</param>
        /// <param name="max">The highest result.</param>
        /// <returns>The value, or the nearest bound.</returns>
        /// <exception cref="ArgumentException"><paramref name="min"/> is greater than <paramref name="max"/>.</exception>
        internal static int Clamp(int value, int min, int max)
        {
            ThrowIfReversed(min, max);
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }
    }

    /// <summary>Adds culture-aware interpolation to string builders.</summary>
    /// <param name="builder">The builder to add to.</param>
    extension(StringBuilder builder)
    {
        /// <summary>Appends an interpolated string formatted for a culture.</summary>
        /// <param name="provider">The culture.</param>
        /// <param name="value">The interpolated string.</param>
        /// <returns>The builder.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal StringBuilder Append(IFormatProvider provider, FormattableString value) => builder.Append(value.ToString(provider));
    }

    /// <summary>Adds single-character tests and culture-aware interpolation to strings.</summary>
    /// <param name="text">The string to test.</param>
    extension(string text)
    {
        /// <summary>Formats an interpolated string for a culture.</summary>
        /// <param name="provider">The culture.</param>
        /// <param name="value">The interpolated string.</param>
        /// <returns>The formatted text.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static string Create(IFormatProvider provider, FormattableString value) => value.ToString(provider);

        /// <summary>Tests the first character.</summary>
        /// <param name="value">The character to look for.</param>
        /// <returns>Whether the string starts with it.</returns>
        internal bool StartsWith(char value) => text.Length > 0 && text[0] == value;

        /// <summary>Tests the last character.</summary>
        /// <param name="value">The character to look for.</param>
        /// <returns>Whether the string ends with it.</returns>
        internal bool EndsWith(char value) => text.Length > 0 && text[^1] == value;
    }

    /// <summary>Rejects a range whose bounds are the wrong way around.</summary>
    /// <param name="min">The lower bound.</param>
    /// <param name="max">The upper bound.</param>
    /// <exception cref="ArgumentException"><paramref name="min"/> is greater than <paramref name="max"/>.</exception>
    private static void ThrowIfReversed(double min, double max)
    {
        if (min <= max || double.IsNaN(min) || double.IsNaN(max))
        {
            return;
        }

        throw new ArgumentException($"'{min}' cannot be greater than {max}.");
    }
}
