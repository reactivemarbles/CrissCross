// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents InfoBadgeSeverity.</summary>
public enum InfoBadgeSeverity
{
    /// <summary>Indicates the InfoBadge is displaying general information that requires the user's attention.</summary>
    Attention = 0,

    /// <summary>Indicates the InfoBadge is displaying general information that requires the user's attention.</summary>
    Informational = 1,

    /// <summary>Indicates the InfoBadge is displaying general information that requires the user's attention.</summary>
    Success = 2,

    /// <summary>Indicates the InfoBadge is displaying general information that requires the user's attention.</summary>
    Caution = 3,

    /// <summary>Indicates the InfoBadge is displaying general information that requires the user's attention.</summary>
    Critical = 4,
}
