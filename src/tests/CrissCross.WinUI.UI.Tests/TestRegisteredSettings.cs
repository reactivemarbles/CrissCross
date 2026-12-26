// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Settings whose accessors are registered, as the source generator does it.</summary>
[System.Diagnostics.DebuggerDisplay("TestRegisteredSettings: {Count}")]
internal sealed class TestRegisteredSettings
{
    /// <summary>The count that is used when none is saved.</summary>
    internal const int DefaultCount = 3;

    /// <summary>The store name.</summary>
    internal const string StoreId = "registered";

    /// <summary>The name under which the count is saved. No member has this name, so only the accessor can find it.</summary>
    internal const string CountName = "Saved count";

    /// <summary>Runs when the settings change.</summary>
    private Action? _changed;

    /// <summary>Runs when the tracking ends.</summary>
    private Action? _closed;

    /// <summary>Gets the number of saved handlers.</summary>
    internal int HandlerCount => (_changed?.GetInvocationList().Length ?? 0) + (_closed?.GetInvocationList().Length ?? 0);

    /// <summary>Gets or sets the count.</summary>
    internal int Count { get; set; }

    /// <summary>Registers the accessors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Register() =>
        TrackedTypeRegistry.Register(
            typeof(TestRegisteredSettings),
            new(
                static _ => StoreId,
                new[]
                {
                    new TrackedPropertyAccessor(
                        CountName,
                        typeof(int),
                        static target => ((TestRegisteredSettings)target).Count,
                        static (target, value) => ((TestRegisteredSettings)target).Count = (int)value!,
                        true,
                        DefaultCount),
                },
                new[]
                {
                    new TrackedEventAccessor(
                        "Changed",
                        static action => action,
                        static (target, handler) => ((TestRegisteredSettings)target)._changed += (Action)handler,
                        static (target, handler) => ((TestRegisteredSettings)target)._changed -= (Action)handler),
                },
                new[]
                {
                    new TrackedEventAccessor(
                        "Closed",
                        static action => action,
                        static (target, handler) => ((TestRegisteredSettings)target)._closed += (Action)handler,
                        static (target, handler) => ((TestRegisteredSettings)target)._closed -= (Action)handler),
                }));

    /// <summary>Reports a change.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Change() => _changed?.Invoke();

    /// <summary>Reports the end.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Close() => _closed?.Invoke();
}
