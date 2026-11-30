// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Clock system identifier for TimePicker.</summary>
public enum ClockIdentifier
{
    /// <summary>The 12-hour clock format.</summary>
    Clock12Hour = 0,

    /// <summary>The 24-hour clock format.</summary>
    Clock24Hour = 1,
}
