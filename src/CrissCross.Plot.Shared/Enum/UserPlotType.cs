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

/// <summary>Provides the UserPlotType member.</summary>
/// <remarks>Use this enumeration to indicate the format or style of data visualization required, such as
/// signal-based plots, scatter plots, or data logger outputs. The specific plot type determines how data points are
/// interpreted and displayed. This enumeration is typically used when configuring or requesting plots in user-facing
/// APIs.</remarks>
public enum UserPlotType
{
    /// <summary>The signal enum obs ticks.</summary>
    SignalEnumObsTicks = 0,

    /// <summary>The data logger enum obs points.</summary>
    DataLoggerEnumObsPoints = 1,

    /// <summary>The signal xy timestamp.</summary>
    SignalXYTimestamp = 2,

    /// <summary>The signal xy points.</summary>
    SignalXYPoints = 3,

    /// <summary>The signal xy enum points.</summary>
    SignalXYEnumPoints = 4,

    /// <summary>The streamer enum obs points.</summary>
    StreamerEnumObsPoints = 5,

    /// <summary>The scatter enum obs points.</summary>
    ScatterEnumObsPoints = 6,

    /// <summary>The scatter points.</summary>
    ScatterPoints = 7,
}
