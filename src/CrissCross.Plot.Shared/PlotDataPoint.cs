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

/// <summary>Represents one point to plot, with both values held as numbers.</summary>
/// <param name="X">The horizontal value. It is either a plain number or an OLE Automation date, which counts days from 30 December 1899.</param>
/// <param name="Y">The vertical value.</param>
[System.Diagnostics.DebuggerDisplay("PlotDataPoint: {ToString(),nq}")]
public readonly record struct PlotDataPoint(double X, double Y);
