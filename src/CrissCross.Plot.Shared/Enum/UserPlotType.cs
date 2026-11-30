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

/// <summary>Lists the plot styles and data formats that a user can choose for a chart series.</summary>
/// <remarks>Use this enumeration to indicate the format or style of data visualization required, such as
/// signal-based plots, scatter plots, or data logger outputs. The specific plot type determines how data points are
/// interpreted and displayed. This enumeration is typically used when configuring or requesting plots in user-facing
/// APIs.</remarks>
public enum UserPlotType
{
    /// <summary>A signal plot fed by observable streams, with X values given as date and time ticks.</summary>
    SignalEnumObsTicks = 0,

    /// <summary>A data logger plot, which adds new points as they arrive, fed by observable streams of points.</summary>
    DataLoggerEnumObsPoints = 1,

    /// <summary>A signal plot of paired X and Y values, where the X values are timestamps.</summary>
    SignalXYTimestamp = 2,

    /// <summary>A signal plot of paired X and Y points.</summary>
    SignalXYPoints = 3,

    /// <summary>A signal plot of paired X and Y points, supplied as a collection of series.</summary>
    SignalXYEnumPoints = 4,

    /// <summary>A streamer plot, which shows a moving window of recent data, fed by observable streams of points.</summary>
    StreamerEnumObsPoints = 5,

    /// <summary>A scatter plot fed by observable streams of points.</summary>
    ScatterEnumObsPoints = 6,

    /// <summary>A scatter plot of individual X and Y points.</summary>
    ScatterPoints = 7,
}
