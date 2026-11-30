// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The severity of an InfoBar, which tells the user what kind of message the bar shows.</summary>
public enum InfoBarSeverity
{
    /// <summary>Indicates the InfoBar is displaying general information that requires the user's attention.</summary>
    Informational = 0,

    /// <summary>
    /// Communicates that the InfoBar is displaying information regarding a long-running and/or background task
    /// that has completed successfully.
    /// </summary>
    Success = 1,

    /// <summary>The InfoBar warns about a condition that may cause a problem.</summary>
    Warning = 2,

    /// <summary>The InfoBar reports an error or a serious problem.</summary>
    Error = 3,
}
