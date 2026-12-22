// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Subscribes to an event without reflection.</summary>
/// <param name="Name">The event name.</param>
/// <param name="CreateHandler">Wraps an action in a handler of the event's type.</param>
/// <param name="AddHandler">Adds a handler to the event on an object.</param>
/// <param name="RemoveHandler">Removes a handler from the event on an object.</param>
[System.Diagnostics.DebuggerDisplay("TrackedEventAccessor: {Name}")]
public sealed record TrackedEventAccessor(
    string Name,
    Func<Action, Delegate> CreateHandler,
    Action<object, Delegate> AddHandler,
    Action<object, Delegate> RemoveHandler);
