// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Creates MAUI reactive plot adapters and gives each new series the next color from a fixed list.</summary>
/// <param name="chart">The live chart view model that shows the series.</param>
internal sealed class MauiReactivePlotAdapterFactory(LiveChartViewModel chart) : IReactivePlotAdapterFactory
{
    /// <summary>The default series colors, as hexadecimal values. They repeat after the last one.</summary>
    private static readonly string[] Colors =
    [
        "#377eb8",
        "#ff7f00",
        "#4daf4a",
        "#f781bf",
        "#a65628",
        "#984ea3",
        "#999999",
        "#e41a1c",];

    /// <summary>The position in the color list of the color for the next series.</summary>
    private int _colorIndex;

    /// <summary>Creates an adapter that draws one series on the chart, using the next default color.</summary>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The way the series is drawn.</param>
    /// <returns>The new adapter. Dispose it to remove the series from the chart.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType)
    {
        var color = Colors[_colorIndex];
        _colorIndex = (_colorIndex + 1) % Colors.Length;
        return new MauiReactivePlotAdapter(chart, key, plotType, color);
    }

    /// <summary>Applies the point limit chosen by the user to an update before the binder drops any samples.</summary>
    /// <param name="update">The incoming source update.</param>
    /// <returns>The update with the point limit of the matching series. The update comes back unchanged when no series settings match its key.</returns>
    internal ReactivePlotUpdate ConfigureUpdate(ReactivePlotUpdate update)
    {
        foreach (var settings in chart.SeriesSettings)
        {
            if (settings.Key == update.Key)
            {
                return update with { MaxPoints = settings.MaxPoints ?? update.MaxPoints };
            }
        }

        return update;
    }
}
