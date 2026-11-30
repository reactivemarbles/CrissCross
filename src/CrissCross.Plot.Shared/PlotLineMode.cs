// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Specifies which visual parts of an XY series are visible.</summary>
public enum PlotLineMode
{
    /// <summary>Show the line and point markers.</summary>
    LineAndMarkers = 0,

    /// <summary>Show only the line.</summary>
    LineOnly = 1,

    /// <summary>Show only point markers.</summary>
    MarkersOnly = 2,

    /// <summary>Hide the complete series while retaining it in the chart.</summary>
    Hidden = 3,
}
