// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Marks the latest check with the clock's timestamp in Unix milliseconds.</summary>
/// <remarks>Checks started in the same millisecond can share an identifier.</remarks>
internal sealed class EventIdentifier
{
    /// <summary>The clock that supplies each new identifier.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes a new instance of the <see cref="EventIdentifier"/> class.</summary>
    /// <param name="timeProvider">The source of current time. When omitted, the system time provider is used.</param>
    internal EventIdentifier(TimeProvider? timeProvider = null) => _timeProvider = timeProvider ?? TimeProvider.System;

    /// <summary>Gets or sets the identifier used to recognize the latest check.</summary>
    internal long Current { get; set; }

    /// <summary>Replaces the current identifier with the clock's timestamp.</summary>
    /// <returns>The new timestamp in Unix milliseconds.</returns>
    internal long GetNext()
    {
        UpdateIdentifier();

        return Current;
    }

    /// <summary>Checks whether a stored identifier still matches the current one.</summary>
    /// <param name="storedId">The identifier captured when the check started.</param>
    /// <returns><c>true</c> if the identifiers match; otherwise, <c>false</c>.</returns>
    internal bool IsEqual(long storedId) => Current == storedId;

    /// <summary>Stores the time from the configured clock as Unix milliseconds.</summary>
    private void UpdateIdentifier() => Current = _timeProvider.GetLocalNow().ToUnixTimeMilliseconds();
}
