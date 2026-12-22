// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CrissCross.Polyfills;

/// <summary>Polyfill for the <c>ArgumentNullException</c> and <c>ArgumentException</c> guards on target frameworks that predate them.</summary>
[ExcludeFromCodeCoverage]
internal static class ArgumentExceptionHelper
{
    /// <summary>Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is <see langword="null"/>.</summary>
    /// <param name="argument">The reference type argument to validate as non-null.</param>
    /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
    /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
    internal static void ThrowIfNull(
        [NotNull] object? argument,
        [CallerArgumentExpression(nameof(argument))]
        string? paramName = null)
    {
        if (argument is not null)
        {
            return;
        }

        throw new ArgumentNullException(paramName);
    }

    /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or empty.</summary>
    /// <param name="argument">The string argument to validate.</param>
    /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
    /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
    internal static void ThrowIfNullOrEmpty(
        [NotNull] string? argument,
        [CallerArgumentExpression(nameof(argument))]
        string? paramName = null)
    {
        ThrowIfNull(argument, paramName);
        if (argument.Length != 0)
        {
            return;
        }

        throw new ArgumentException("The value cannot be an empty string.", paramName);
    }

    /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/>, empty or white space.</summary>
    /// <param name="argument">The string argument to validate.</param>
    /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
    /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="argument"/> is empty or contains only white space.</exception>
    internal static void ThrowIfNullOrWhiteSpace(
        [NotNull] string? argument,
        [CallerArgumentExpression(nameof(argument))]
        string? paramName = null)
    {
        ThrowIfNull(argument, paramName);
        if (!string.IsNullOrWhiteSpace(argument))
        {
            return;
        }

        throw new ArgumentException("The value cannot be an empty string or composed entirely of whitespace.", paramName);
    }
}
