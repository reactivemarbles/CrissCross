// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Specifies how remaining space is distributed.</summary>
public enum SpacingMode
{
    /// <summary>Spacing is disabled and all items will be arranged as closely as possible.</summary>
    None = 0,

    /// <summary>Shares the spare space equally between items and at both ends of the row.</summary>
    Uniform = 1,

    /// <summary>Uses spare space only for gaps between the items.</summary>
    BetweenItemsOnly = 2,

    /// <summary>The remaining space is evenly distributed between start and end of each row.</summary>
    StartAndEndOnly = 3,
}
