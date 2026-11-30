// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Creates WPF reactive plot adapters with rotating series colors.</summary>
/// <param name="chart">The owning live chart view model.</param>
internal sealed class WpfReactivePlotAdapterFactory(LiveChartViewModel chart) : IReactivePlotAdapterFactory
{
    /// <summary>Provides the default color palette for created adapters.</summary>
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

    /// <summary>Stores the next color index.</summary>
    private int _colorIndex;

    /// <summary>Creates an adapter for one series and gives it the next color in the palette.</summary>
    /// <param name="key">The identity of the series.</param>
    /// <param name="plotType">The kind of plot to draw.</param>
    /// <returns>The new adapter. The caller disposes it to remove the series.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType)
    {
        var color = Colors[_colorIndex];
        _colorIndex = (_colorIndex + 1) % Colors.Length;
        return new WpfReactivePlotAdapter(chart, key, plotType, color);
    }

    /// <summary>Applies user retention choices before the binder discards samples.</summary>
    /// <param name="update">The incoming source update.</param>
    /// <returns>The update with the active retention limit.</returns>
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
