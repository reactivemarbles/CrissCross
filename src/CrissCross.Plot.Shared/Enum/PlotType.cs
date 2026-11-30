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

/// <summary>Specifies the available plot types for visualizing data in the plotting library.</summary>
/// <remarks>Use this enumeration to select the style of plot to render, such as signal, scatter, data logger,
/// streamer, or signal XY. The choice of plot type determines how data points are displayed and which features are
/// available for interaction and analysis.</remarks>
public enum PlotType
{
    /// <summary>The signal.</summary>
    Signal = 0,

    /// <summary>The scatter.</summary>
    Scatter = 1,

    /// <summary>The data logger.</summary>
    DataLogger = 2,

    /// <summary>The streamer.</summary>
    Streamer = 3,

    /// <summary>The signal xy.</summary>
    SignalXY = 4,

    /// <summary>A conventional connected XY line.</summary>
    Line = 5,

    /// <summary>A horizontal-step XY line.</summary>
    StepLine = 6,

    /// <summary>An XY line filled to a configured baseline.</summary>
    Area = 7,

    /// <summary>A vertical bar chart.</summary>
    Bar = 8,

    /// <summary>A lollipop or stem chart.</summary>
    Stem = 9,

    /// <summary>An unconnected point chart.</summary>
    Points = 10,
}
