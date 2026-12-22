// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Holds the accessors that the CrissCross source generator registers when an assembly loads.</summary>
/// <remarks>The settings tracker reads a type by reflection when it is not registered here.</remarks>
public static class TrackedTypeRegistry
{
    /// <summary>Guards the registered types.</summary>
    private static readonly Lock _gate = new();

    /// <summary>The accessors by type.</summary>
    private static readonly Dictionary<Type, TrackedTypeAccessors> _accessors = [];

    /// <summary>Registers a type's accessors, replacing any it already has.</summary>
    /// <param name="type">The exact type they apply to. Derived types do not use them.</param>
    /// <param name="accessors">The accessors.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static void Register(Type type, TrackedTypeAccessors accessors)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);
        ArgumentExceptionHelper.ThrowIfNull(accessors);
        lock (_gate)
        {
            _accessors[type] = accessors;
        }
    }

    /// <summary>Finds a type's accessors.</summary>
    /// <param name="type">The exact type.</param>
    /// <param name="accessors">The accessors, if the type is registered.</param>
    /// <returns>Whether the type is registered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    public static bool TryGet(Type type, [NotNullWhen(true)] out TrackedTypeAccessors? accessors)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);
        lock (_gate)
        {
            return _accessors.TryGetValue(type, out accessors);
        }
    }
}
