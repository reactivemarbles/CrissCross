// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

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

/// <summary>Describes a plot series that receives its data from an observable stream, and provides methods that create such sources.</summary>
/// <param name="Key">The key that identifies the series. The adapter methods that take tuple streams set an empty name and axis 0 here.</param>
/// <param name="PlotType">The chart type that draws the source.</param>
/// <param name="Updates">The stream of data updates, in the common <see cref="ReactivePlotUpdate"/> form.</param>
[System.Diagnostics.DebuggerDisplay("ReactivePlotSource: {XAxisKind}")]
public sealed partial record ReactivePlotSource(
    PlotSeriesKey Key,
    PlotType PlotType,
    IObservable<ReactivePlotUpdate> Updates) : IReactivePlotSource
{
    /// <summary>Gets how to read the X-axis values, or null when the source does not state this in advance.</summary>
    public PlotXAxisKind? XAxisKind { get; init; }

    /// <summary>Creates a source from a stream that already produces <see cref="ReactivePlotUpdate"/> values. The X-axis kind is left unset.</summary>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The chart type that draws the source.</param>
    /// <param name="updates">The stream of updates. It must not be null.</param>
    /// <returns>A plot source that exposes the supplied stream without changing it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromUpdates(
        PlotSeriesKey key,
        PlotType plotType,
        IObservable<ReactivePlotUpdate> updates) => FromUpdates(key, plotType, updates, null);

    /// <summary>Creates a source from a stream that already produces <see cref="ReactivePlotUpdate"/> values, and states the X-axis kind.</summary>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The chart type that draws the source.</param>
    /// <param name="updates">The stream of updates. It must not be null.</param>
    /// <param name="axisKind">How to read the X-axis values. Pass null when this is not known in advance.</param>
    /// <returns>A plot source that exposes the supplied stream without changing it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    public static IReactivePlotSource FromUpdates(
        PlotSeriesKey key,
        PlotType plotType,
        IObservable<ReactivePlotUpdate> updates,
        PlotXAxisKind? axisKind)
    {
        ThrowHelper.ThrowIfNull(updates, nameof(updates));

        return new ReactivePlotSource(key, plotType, updates) { XAxisKind = axisKind };
    }

    /// <summary>Creates a signal source from a stream of values with tick times. Each item adds points to the series.</summary>
    /// <param name="updates">The stream of tuples. Value holds the Y values, DateTime holds the X values as ticks, and Axis is the Y-axis index.</param>
    /// <returns>A signal source whose X-axis kind is <see cref="PlotXAxisKind.Ticks"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null values become an empty list.</remarks>
    public static IReactivePlotSource FromSignalTicks(
        IObservable<(string? Name, IList<double>? Value, IList<double> DateTime, int Axis)> updates)
    {
        ThrowHelper.ThrowIfNull(updates, nameof(updates));

        var sequence = 0L;
        var projected = updates.Select(update =>
        {
            var currentSequence = sequence;
            sequence++;
            return CreateUpdate(
                new(update.Name, update.Axis, PlotType.Signal, ReactivePlotUpdateKind.Append),
                update.DateTime,
                update.Value,
                PlotXAxisKind.Ticks,
                currentSequence,
                null);
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), PlotType.Signal, projected) { XAxisKind = PlotXAxisKind.Ticks };
    }

    /// <summary>Creates a signal source from a stream of points with numeric X values. Each item adds points to the series.</summary>
    /// <param name="updates">The stream of tuples. Value holds the Y values, X holds the numeric X values, and Axis is the Y-axis index.</param>
    /// <returns>A signal source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null values become an empty list.</remarks>
    public static IReactivePlotSource FromSignalPoints(
        IObservable<(string? Name, IList<double>? Value, IList<double> X, int Axis)> updates)
    {
        ThrowHelper.ThrowIfNull(updates, nameof(updates));

        var sequence = 0L;
        var projected = updates.Select(update =>
        {
            var currentSequence = sequence;
            sequence++;
            return CreateUpdate(
                new(update.Name, update.Axis, PlotType.Signal, ReactivePlotUpdateKind.Append),
                update.X,
                update.Value,
                PlotXAxisKind.Numeric,
                currentSequence,
                null);
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), PlotType.Signal, projected) { XAxisKind = PlotXAxisKind.Numeric };
    }

    /// <summary>Creates a scatter source from a stream of points. Each item replaces all points in the series.</summary>
    /// <param name="updates">The stream of tuples that hold the series name, the X values, the Y values and the Y-axis index.</param>
    /// <returns>A scatter source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null X values become an empty list.</remarks>
    public static IReactivePlotSource FromScatterPoints(
        IObservable<(string? Name, IList<double>? X, IList<double> Y, int Axis)> updates)
    {
        ThrowHelper.ThrowIfNull(updates, nameof(updates));

        var sequence = 0L;
        var projected = updates.Select(update =>
        {
            var currentSequence = sequence;
            sequence++;
            return CreateUpdate(
                new(update.Name, update.Axis, PlotType.Scatter, ReactivePlotUpdateKind.Replace),
                update.X,
                update.Y,
                PlotXAxisKind.Numeric,
                currentSequence,
                null);
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), PlotType.Scatter, projected) { XAxisKind = PlotXAxisKind.Numeric };
    }

    /// <summary>Creates a data logger source from a stream of values. Each item adds points to the series.</summary>
    /// <param name="updates">
    /// The stream of tuples that hold the series name, the Y values, the Y-axis index and the most points to keep. A point limit of 0 or less means no limit.
    /// </param>
    /// <returns>A data logger source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>
    /// The X values are positions 0, 1, 2 and so on, and they start at 0 again for each item.
    /// An item with a blank name uses the chart type name as its series name.
    /// </remarks>
    public static IReactivePlotSource FromDataLoggerPoints(
        IObservable<(string? Name, IList<double>? Value, int Axis, int NMaxPoints)> updates)
    {
        ThrowHelper.ThrowIfNull(updates, nameof(updates));

        var sequence = 0L;
        var projected = updates.Select(update =>
        {
            var x = CreateOrdinalX(update.Value?.Count ?? 0);
            var maxPoints = update.NMaxPoints > 0 ? update.NMaxPoints : (int?)null;
            var currentSequence = sequence;
            sequence++;
            return CreateUpdate(
                new(update.Name, update.Axis, PlotType.DataLogger, ReactivePlotUpdateKind.Append),
                x,
                update.Value,
                PlotXAxisKind.Numeric,
                currentSequence,
                maxPoints);
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), PlotType.DataLogger, projected) { XAxisKind = PlotXAxisKind.Numeric };
    }

    /// <summary>Creates a streamer source from a stream of points. Each item adds points to the series.</summary>
    /// <param name="updates">The stream of tuples that hold the series name, the Y values, the X values and the Y-axis index.</param>
    /// <returns>A streamer source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null Y values become an empty list.</remarks>
    public static IReactivePlotSource FromStreamerPoints(
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> updates)
    {
        ThrowHelper.ThrowIfNull(updates, nameof(updates));

        var sequence = 0L;
        var projected = updates.Select(update =>
        {
            var currentSequence = sequence;
            sequence++;
            return CreateUpdate(
                new(update.Name, update.Axis, PlotType.Streamer, ReactivePlotUpdateKind.Append),
                update.X,
                update.Y,
                PlotXAxisKind.Numeric,
                currentSequence,
                null);
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), PlotType.Streamer, projected) { XAxisKind = PlotXAxisKind.Numeric };
    }

    /// <summary>Creates a SignalXY source from a stream of data snapshots. Each item replaces all points in the series.</summary>
    /// <param name="updates">The stream of tuples that hold the series name, the Y values, the X values and the Y-axis index.</param>
    /// <returns>A SignalXY source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>
    /// SignalXY is the chart type that draws a signal from paired X and Y values.
    /// An item with a blank name uses the chart type name as its series name. Null Y values become an empty list.
    /// </remarks>
    public static IReactivePlotSource FromSignalXyPoints(
        IObservable<(string? Name, IList<double>? Y, IList<double> X, int Axis)> updates)
    {
        ThrowHelper.ThrowIfNull(updates, nameof(updates));

        var sequence = 0L;
        var projected = updates.Select(update =>
        {
            var currentSequence = sequence;
            sequence++;
            return CreateUpdate(
                new(update.Name, update.Axis, PlotType.SignalXY, ReactivePlotUpdateKind.Replace),
                update.X,
                update.Y,
                PlotXAxisKind.Numeric,
                currentSequence,
                null);
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), PlotType.SignalXY, projected) { XAxisKind = PlotXAxisKind.Numeric };
    }

    /// <summary>Creates a SignalXY source that sends one fixed data snapshot, which replaces all points in the series.</summary>
    /// <param name="data">The series name, the Y values, the X values and the Y-axis index.</param>
    /// <returns>A SignalXY source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromSignalXySnapshot(
        (string? Name, IList<double>? Y, IList<double> X, int Axis) data) =>
        FromSignalXyPoints(Observable.Return(data));

    /// <summary>Builds an update that owns copies of the supplied values.</summary>
    /// <param name="identity">The series name, Y-axis index, chart type and update kind. A blank name is replaced with the chart type name.</param>
    /// <param name="x">The X values. Null gives an empty array.</param>
    /// <param name="y">The Y values. Null gives an empty array.</param>
    /// <param name="axisKind">How to read the X values.</param>
    /// <param name="sequence">The position of this update in the stream, starting at 0.</param>
    /// <param name="maxPoints">The most points to keep, or null for no limit.</param>
    /// <returns>The new update.</returns>
    private static ReactivePlotUpdate CreateUpdate(
        UpdateIdentity identity,
        IEnumerable<double>? x,
        IEnumerable<double>? y,
        PlotXAxisKind axisKind,
        long sequence,
        int? maxPoints)
    {
        var key = new PlotSeriesKey(
            string.IsNullOrWhiteSpace(identity.Name) ? identity.PlotType.ToString() : identity.Name!,
            identity.Axis);
        return new(
            key,
            identity.PlotType,
            identity.Kind,
            CopyToArray(x),
            CopyToArray(y),
            axisKind,
            sequence,
            maxPoints);
    }

    /// <summary>Creates X values that number the points 0, 1, 2 and so on.</summary>
    /// <param name="count">The number of values to create.</param>
    /// <returns>The new values, or an empty array when <paramref name="count"/> is 0 or less.</returns>
    private static double[] CreateOrdinalX(int count)
    {
        if (count <= 0)
        {
            return [];
        }

        var x = new double[count];
        for (var i = 0; i < x.Length; i++)
        {
            x[i] = i;
        }

        return x;
    }

    /// <summary>Copies optional source values into an owned array.</summary>
    /// <param name="values">The source values.</param>
    /// <returns>A new array with the copied values, or an empty array when <paramref name="values"/> is null.</returns>
    private static double[] CopyToArray(IEnumerable<double>? values) =>
        values is null ? [] : new List<double>(values).ToArray();

    /// <summary>Groups the stable identity of a legacy update.</summary>
    /// <param name="Name">The optional series name.</param>
    /// <param name="Axis">The Y-axis index.</param>
    /// <param name="PlotType">The target plot type.</param>
    /// <param name="Kind">The update kind.</param>
    private sealed record UpdateIdentity(string? Name, int Axis, PlotType PlotType, ReactivePlotUpdateKind Kind);
}
