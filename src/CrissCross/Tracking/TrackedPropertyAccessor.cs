// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Reads and writes a saved property without reflection.</summary>
/// <param name="Name">The property name, which is also its storage name.</param>
/// <param name="Type">The property type.</param>
/// <param name="Getter">Reads the property from the object.</param>
/// <param name="Setter">Writes a value that already has the property's type.</param>
/// <param name="HasDefault">Whether the property declares a default, even if that default is null.</param>
/// <param name="DefaultValue">The declared default.</param>
[System.Diagnostics.DebuggerDisplay("TrackedPropertyAccessor: {Name}")]
public sealed record TrackedPropertyAccessor(
    string Name,
    Type Type,
    Func<object, object?> Getter,
    Action<object, object?> Setter,
    bool HasDefault,
    object? DefaultValue);
