// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Describes the type of message shown by an information bar.</summary>
public enum InfoBarSeverity
{
    /// <summary>Indicates the InfoBar is displaying general information that requires the user's attention.</summary>
    Informational = 0,

    /// <summary>Reports a successful task, including background work.</summary>
    Success = 1,

    /// <summary>Warns about a problem or a condition that may need attention.</summary>
    Warning = 2,

    /// <summary>Reports a failure.</summary>
    Error = 3,
}
