// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The severity of an InfoBadge, which tells the user what kind of notice the badge shows.</summary>
public enum InfoBadgeSeverity
{
    /// <summary>The badge shows general information that needs the user's attention.</summary>
    Attention = 0,

    /// <summary>The badge shows information for the user to note.</summary>
    Informational = 1,

    /// <summary>The badge shows that something succeeded.</summary>
    Success = 2,

    /// <summary>The badge warns the user to take care.</summary>
    Caution = 3,

    /// <summary>The badge shows a serious problem that needs action.</summary>
    Critical = 4,
}
