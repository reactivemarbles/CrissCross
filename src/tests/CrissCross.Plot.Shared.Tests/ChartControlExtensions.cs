// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Gives the shared chart tests one name for the plot control of each UI framework.</summary>
internal static class ChartControlExtensions
{
    /// <summary>Adds the plot control to a chart's view model.</summary>
    /// <param name="model">The view model.</param>
    extension(LiveChartViewModel model)
    {
        /// <summary>Gets the control that draws the chart.</summary>
#if PLOT_MAUI
        internal PlotControl Control => model.MauiPlot1vm!;
#else
        internal PlotControl Control => model.AvaPlot1vm!;
#endif
    }
}
