// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Holds the generated accessors for one type whose settings are saved.</summary>
/// <param name="ReadId">Reads the tracking identifier, or <see langword="null"/> if the type declares none.</param>
/// <param name="Properties">The properties to save.</param>
/// <param name="PersistEvents">The events that save the settings.</param>
/// <param name="StopEvents">The events that end tracking.</param>
[System.Diagnostics.DebuggerDisplay("TrackedTypeAccessors: {Properties.Count} properties")]
public sealed record TrackedTypeAccessors(
    Func<object, string?>? ReadId,
    IReadOnlyList<TrackedPropertyAccessor> Properties,
    IReadOnlyList<TrackedEventAccessor> PersistEvents,
    IReadOnlyList<TrackedEventAccessor> StopEvents);
