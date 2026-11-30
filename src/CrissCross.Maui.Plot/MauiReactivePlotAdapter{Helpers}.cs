// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;

using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Draws one data series on a MAUI chart and keeps it up to date as reactive plot updates arrive.</summary>
internal sealed partial class MauiReactivePlotAdapter
{
    /// <summary>Copies the newest values that fit the display limit.</summary>
    /// <param name="values">The kept values, oldest first.</param>
    /// <param name="maximum">The largest number of values to show.</param>
    /// <returns>A new array with up to <paramref name="maximum"/> of the latest values.</returns>
    private static double[] CopyTail(List<double> values, int maximum)
    {
        var count = Math.Min(values.Count, maximum);
        var result = new double[count];
        values.CopyTo(values.Count - count, result, 0, count);
        return result;
    }

    /// <summary>Sets the legend text of a signal, scatter, data logger, streamer or signal XY series. Other types are left unchanged.</summary>
    /// <param name="plottable">The drawn series item.</param>
    /// <param name="name">The series name.</param>
    /// <param name="showInLegend"><see langword="true"/> to show the name; <see langword="false"/> to set empty legend text.</param>
    private static void SetUiLegendText(IPlottable plottable, string name, bool showInLegend)
    {
        var legendText = showInLegend ? name : string.Empty;
        var apply = plottable switch
        {
            CrissCross.Plot.Plottables.Signal signal => new Action(() => signal.LegendText = legendText),
            Scatter scatter => () => scatter.LegendText = legendText,
            DataLogger logger => () => logger.LegendText = legendText,
            DataStreamer streamer => () => streamer.LegendText = legendText,
            SignalXY signalXy => () => signalXy.LegendText = legendText,
            _ => null,
        };
        apply?.Invoke();
    }

    /// <summary>Copies values into a new list that the plot UI element may change.</summary>
    /// <param name="values">The source values.</param>
    /// <returns>A new list that holds the same values.</returns>
    private static List<double> CopyToList(IReadOnlyList<double> values) => new(values);

    /// <summary>Copies values into a new array.</summary>
    /// <param name="values">The source values.</param>
    /// <returns>A new array that holds the same values.</returns>
    private static double[] CopyToArray(IReadOnlyList<double> values)
    {
        var copied = new double[values.Count];
        for (var i = 0; i < values.Count; i++)
        {
            copied[i] = values[i];
        }

        return copied;
    }

    /// <summary>Replaces the data of a signal XY UI element with an empty data set.</summary>
    /// <param name="signalXy">The signal XY UI element to clear.</param>
    private static void ClearSignalXy(SignalXY_UI signalXy) =>
        signalXy.PlotLine!.Data = new SignalXYSourceDoubleArray([], []);

    /// <summary>Tells subscribers that a data feed has ended, then disposes it.</summary>
    /// <typeparam name="T">The type of value the feed sends.</typeparam>
    /// <param name="subject">The data feed, or <see langword="null"/> to do nothing.</param>
    private static void DisposeSubject<T>(Signal<T>? subject)
    {
        if (subject is null)
        {
            return;
        }

        subject.OnCompleted();
        subject.Dispose();
    }

    /// <summary>Adds a step line, which joins points with horizontal and vertical segments.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="x">The X values to draw.</param>
    /// <param name="y">The Y values to draw.</param>
    /// <returns>The new scatter line.</returns>
    private static Scatter CreateStepLine(PlotModel plot, double[] x, double[] y)
    {
        var scatter = plot.Add.ScatterLine(x, y);
        scatter.ConnectStyle = ConnectStyle.StepHorizontal;
        return scatter;
    }

    /// <summary>Adds an area series, which is a line with the space between it and a baseline filled.</summary>
    /// <param name="plot">The plot that receives the series.</param>
    /// <param name="x">The X values to draw.</param>
    /// <param name="y">The Y values to draw.</param>
    /// <param name="style">The series style that sets the baseline. When <see langword="null"/>, the area fills to zero.</param>
    /// <returns>The new area series.</returns>
    private static Scatter CreateArea(PlotModel plot, double[] x, double[] y, ReactivePlotSeriesStyle? style)
    {
        var scatter = plot.Add.ScatterLine(x, y);
        var baselineMode = style?.BaselineMode ?? PlotBaselineMode.Zero;
        scatter.FillY = baselineMode != PlotBaselineMode.None;
        scatter.FillYValue = baselineMode == PlotBaselineMode.Custom ? style!.Baseline : 0;
        return scatter;
    }

    /// <summary>Converts X values to the form the chart draws. Tick values become OLE Automation dates in local time.</summary>
    /// <param name="x">The source X values.</param>
    /// <param name="axisKind">The way the X values are read. Only tick values are converted.</param>
    /// <returns>A new array of X values to draw.</returns>
    private static double[] ConvertXValues(IReadOnlyList<double> x, PlotXAxisKind axisKind)
    {
        var converted = new double[x.Count];
        if (axisKind != PlotXAxisKind.Ticks)
        {
            for (var i = 0; i < x.Count; i++)
            {
                converted[i] = x[i];
            }

            return converted;
        }

        for (var i = 0; i < x.Count; i++)
        {
            converted[i] = new DateTime(Convert.ToInt64(x[i]), DateTimeKind.Local).ToOADate();
        }

        return converted;
    }

    /// <summary>Sets the legend text of a scatter, bar or stem series.</summary>
    /// <param name="plottable">The drawn series item to update.</param>
    /// <param name="name">The series name.</param>
    /// <param name="showInLegend"><see langword="true"/> to show the name; <see langword="false"/> to set empty legend text.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plottable"/> is not a scatter, bar or stem series.</exception>
    private static void SetLegendText(IPlottable plottable, string name, bool showInLegend)
    {
        var legendText = showInLegend ? name : string.Empty;
        if (plottable is Scatter scatter)
        {
            scatter.LegendText = legendText;
            return;
        }

        if (plottable is BarPlot bars)
        {
            bars.LegendText = legendText;
            return;
        }

        if (plottable is LollipopPlot stem)
        {
            stem.LegendText = legendText;
            return;
        }

        throw new ArgumentOutOfRangeException(
            nameof(plottable),
            plottable,
            "The plottable does not support legend text.");
    }

    /// <summary>Converts a color name or a hexadecimal value to a chart color.</summary>
    /// <param name="colorName">A known color name, or a hexadecimal value that starts with <c>#</c>.</param>
    /// <returns>The matching chart color, or white when the name is not known.</returns>
    private static Color ResolveColor(string colorName)
    {
        if (colorName.StartsWith('#'))
        {
            return Color.FromHex(colorName);
        }

        var drawingColor = System.Drawing.Color.FromName(colorName);
        var isUnknownColor =
            drawingColor.A == 0
            && !string.Equals(colorName, nameof(System.Drawing.Color.Transparent), StringComparison.OrdinalIgnoreCase);
        return isUnknownColor ? Colors.White : Color.FromColor(drawingColor);
    }
}
