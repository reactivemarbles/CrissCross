// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Names the part of a gauge's scale that holds a reading.</summary>
internal enum GaugeRange
{
    /// <summary>The reading is lower than the optimal range.</summary>
    Below = 0,

    /// <summary>The reading is in the optimal range.</summary>
    Optimal = 1,

    /// <summary>The reading is higher than the optimal range.</summary>
    Above = 2,
}
