// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.Polyfills;

/// <summary>Polyfill for <c>ObjectDisposedException.ThrowIf</c> on target frameworks that predate it.</summary>
[ExcludeFromCodeCoverage]
internal static class ObjectDisposedExceptionHelper
{
    /// <summary>Throws an <see cref="ObjectDisposedException"/> if <paramref name="condition"/> is <see langword="true"/>.</summary>
    /// <param name="condition">The condition to evaluate for a disposed instance.</param>
    /// <param name="instance">The object whose type name is used to build the exception message.</param>
    /// <exception cref="ObjectDisposedException"><paramref name="condition"/> is <see langword="true"/>.</exception>
    internal static void ThrowIf(bool condition, object instance)
    {
        if (!condition)
        {
            return;
        }

        throw new ObjectDisposedException(instance.GetType().FullName);
    }
}
