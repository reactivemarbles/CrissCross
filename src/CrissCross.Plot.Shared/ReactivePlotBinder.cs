// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET6_0_OR_GREATER
using System.Runtime.InteropServices;
#endif
using System.Runtime.CompilerServices;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if PLOT_MAUI && REACTIVELIST_REACTIVE
using PlatformReactivePlotAdapterFactory = CrissCross.Reactive.Maui.Plot.MauiReactivePlotAdapterFactory;
#elif PLOT_MAUI
using PlatformReactivePlotAdapterFactory = CrissCross.Maui.Plot.MauiReactivePlotAdapterFactory;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
using PlatformReactivePlotAdapterFactory = CrissCross.Reactive.Avalonia.Plot.AvaloniaReactivePlotAdapterFactory;
#elif PLOT_AVALONIA
using PlatformReactivePlotAdapterFactory = CrissCross.Avalonia.Plot.AvaloniaReactivePlotAdapterFactory;
#elif REACTIVELIST_REACTIVE
using PlatformReactivePlotAdapterFactory = CrissCross.Reactive.WPF.Plot.WpfReactivePlotAdapterFactory;
#else
using PlatformReactivePlotAdapterFactory = CrissCross.WPF.Plot.WpfReactivePlotAdapterFactory;
#endif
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

/// <summary>
/// Connects reactive data sources to a chart. A source is a stream of series updates.
/// The binder checks each update, can combine updates into batches, limits the points kept, and applies changes on the UI scheduler.
/// </summary>
[System.Diagnostics.DebuggerDisplay("ReactivePlotBinder: {_adapterFactory}")]
public sealed class ReactivePlotBinder : IReactivePlotBinder
{
    /// <summary>The factory given to the constructor, which creates series adapters, or <see langword="null"/> if none was given.</summary>
    private readonly IReactivePlotAdapterFactory? _adapterFactory;

    /// <summary>Initializes a new instance of the <see cref="ReactivePlotBinder"/> class. Use the <c>Bind</c> methods that take a chart.</summary>
    public ReactivePlotBinder() { }

    /// <summary>Initializes a new instance of the <see cref="ReactivePlotBinder"/> class. It uses your own adapter factory, for custom hosts or tests.</summary>
    /// <param name="adapterFactory">Creates the adapter that draws each series. An adapter applies updates to one series.</param>
    /// <exception cref="ArgumentNullException"><paramref name="adapterFactory"/> is <see langword="null"/>.</exception>
    public ReactivePlotBinder(IReactivePlotAdapterFactory adapterFactory)
    {
        ArgumentExceptionHelper.ThrowIfNull(adapterFactory);
        _adapterFactory = adapterFactory;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReactivePlotConnection Bind(LiveChartViewModel chart, IEnumerable<IReactivePlotSource> sources) =>
        Bind(chart, sources, null);

    /// <inheritdoc />
    public IReactivePlotConnection Bind(
        LiveChartViewModel chart,
        IEnumerable<IReactivePlotSource> sources,
        ReactivePlotBindingOptions? options)
    {
        ArgumentExceptionHelper.ThrowIfNull(chart);

        return BindCore(sources, new PlatformReactivePlotAdapterFactory(chart), options);
    }

    /// <summary>Binds the sources with default options, using the adapter factory given to the constructor.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <returns>The connection. Dispose it to stop the updates and dispose the series adapters.</returns>
    /// <exception cref="InvalidOperationException">The binder was created without an adapter factory.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="sources"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReactivePlotConnection Bind(IEnumerable<IReactivePlotSource> sources) => Bind(sources, null);

    /// <summary>Binds the sources with the given options, using the adapter factory given to the constructor.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <param name="options">The binding options, or <see langword="null"/> to use the defaults.</param>
    /// <returns>The connection. Dispose it to stop the updates and dispose the series adapters.</returns>
    /// <exception cref="InvalidOperationException">The binder was created without an adapter factory.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="sources"/> is <see langword="null"/>.</exception>
    public IReactivePlotConnection Bind(IEnumerable<IReactivePlotSource> sources, ReactivePlotBindingOptions? options)
    {
        if (_adapterFactory is null)
        {
            throw new InvalidOperationException("This binder was not created with an adapter factory.");
        }

        return BindCore(sources, _adapterFactory, options);
    }

    /// <summary>Creates a connection and subscribes to every source. With no sources, the connection is marked completed straight away.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <param name="adapterFactory">Creates the series adapters.</param>
    /// <param name="options">The binding options, or <see langword="null"/> to use the defaults.</param>
    /// <returns>The new connection.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sources"/> or <paramref name="adapterFactory"/> is <see langword="null"/>.</exception>
    private static ReactivePlotConnection BindCore(
        IEnumerable<IReactivePlotSource> sources,
        IReactivePlotAdapterFactory adapterFactory,
        ReactivePlotBindingOptions? options)
    {
        ValidateBindingArguments(sources, adapterFactory);

        var bindingOptions = options ?? new ReactivePlotBindingOptions();
        var connection = new ReactivePlotConnection();
        var adapters = new Dictionary<PlotSeriesKey, IReactivePlotAdapter>();
        var retained = new Dictionary<PlotSeriesKey, RetainedSeries>();
        var stoppedSeries = new HashSet<PlotSeriesKey>();
        var subscriptions = new CompositeDisposable();

        connection.Attach(subscriptions, adapters.Values);
        connection.SetState(ReactivePlotConnectionState.Connecting);

        var sourceList = new List<IReactivePlotSource>(sources);

        if (sourceList.Count == 0)
        {
            connection.MarkCompleted();
            return connection;
        }

        var completed = 0;
        foreach (var source in sourceList)
        {
            var updateStream = source.Updates;
            if (bindingOptions.SourceScheduler is not null)
            {
                updateStream = updateStream.SubscribeOn(bindingOptions.SourceScheduler);
            }

            updateStream = ApplyBatching(updateStream, bindingOptions);
            updateStream = updateStream.ObserveOn(bindingOptions.UiScheduler ?? RxSchedulers.MainThreadScheduler);

            var subscription = updateStream.Subscribe(
                update =>
                    ApplyUpdate(update, bindingOptions, adapterFactory, adapters, retained, stoppedSeries, connection),
                error => HandleSourceError(source, error, bindingOptions, stoppedSeries, connection),
                () =>
                {
                    completed++;
                    if (
                        completed != sourceList.Count
                        || connection.CurrentState == ReactivePlotConnectionState.Faulted)
                    {
                        return;
                    }

                    connection.MarkCompleted();
                });
            subscriptions.Add(subscription);
        }

        return connection;
    }

    /// <summary>Checks that the sources and the adapter factory are not null.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <param name="adapterFactory">The adapter factory.</param>
    /// <exception cref="ArgumentNullException">A parameter is <see langword="null"/>.</exception>
    private static void ValidateBindingArguments(
        IEnumerable<IReactivePlotSource> sources,
        IReactivePlotAdapterFactory adapterFactory)
    {
        ValidateBindingArgument(sources, nameof(sources));
        ValidateBindingArgument(adapterFactory, nameof(adapterFactory));
    }

    /// <summary>Checks that one required object is not null.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="value">The object to check.</param>
    /// <param name="parameterName">The parameter name to report in the exception.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ValidateBindingArgument<T>(T value, string parameterName)
        where T : class => ArgumentExceptionHelper.ThrowIfNull(value, parameterName);

    /// <summary>Groups updates by time window, or by count when no window is set, and combines the appends in each batch.</summary>
    /// <param name="updates">The stream of updates from one source.</param>
    /// <param name="options">The options that set the batch window and batch size.</param>
    /// <returns>The batched stream, or the original stream when batching is off.</returns>
    private static IObservable<ReactivePlotUpdate> ApplyBatching(
        IObservable<ReactivePlotUpdate> updates,
        ReactivePlotBindingOptions options)
    {
        if (options.BatchWindow is { } batchWindow && batchWindow > TimeSpan.Zero)
        {
            return new TimedPlotUpdateBatches(updates, batchWindow, options.SourceScheduler ?? RxSchedulers.TaskpoolScheduler)
                .SelectMany(AggregateBatch);
        }

        return options.MaxBatchSize > 1
            ? updates.Buffer(options.MaxBatchSize).Where(static batch => batch.Count > 0).SelectMany(AggregateBatch)
            : updates;
    }

    /// <summary>Merges neighbouring append updates in a batch where they are compatible. The order of updates is kept.</summary>
    /// <param name="batch">The updates in arrival order.</param>
    /// <returns>The updates after merging.</returns>
    private static IEnumerable<ReactivePlotUpdate> AggregateBatch(IList<ReactivePlotUpdate> batch)
    {
        if (batch.Count == 1)
        {
            yield return batch[0];
            yield break;
        }

        ReactivePlotUpdate? pendingAppend = null;
        foreach (var update in batch)
        {
            if (TryAggregateAppend(ref pendingAppend, update))
            {
                continue;
            }

            if (pendingAppend is not null)
            {
                yield return pendingAppend;
                pendingAppend = null;
            }

            if (update.Kind == ReactivePlotUpdateKind.Append)
            {
                pendingAppend = update;
            }
            else
            {
                yield return update;
            }
        }

        if (pendingAppend is null)
        {
            yield break;
        }

        yield return pendingAppend;
    }

    /// <summary>Tries to merge an update into the append update that is waiting to be sent.</summary>
    /// <param name="pendingAppend">The waiting append update, or <see langword="null"/>. It is replaced with the merged update on success.</param>
    /// <param name="update">The next update.</param>
    /// <returns><see langword="true"/> when the updates were merged; otherwise, <see langword="false"/>.</returns>
    private static bool TryAggregateAppend(ref ReactivePlotUpdate? pendingAppend, ReactivePlotUpdate update)
    {
        if (pendingAppend is null || !CanAggregateAppend(pendingAppend, update))
        {
            return false;
        }

        pendingAppend = pendingAppend with
        {
            X = Append(pendingAppend.X, update.X),
            Y = Append(pendingAppend.Y, update.Y),
            Sequence = update.Sequence,
            MaxPoints = update.MaxPoints ?? pendingAppend.MaxPoints,
        };
        return true;
    }

    /// <summary>Joins two lists of values into one new array.</summary>
    /// <param name="first">The values to put first.</param>
    /// <param name="second">The values to put after them.</param>
    /// <returns>A new array with all the values.</returns>
    private static double[] Append(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        var combined = new double[first.Count + second.Count];
        for (var i = 0; i < first.Count; i++)
        {
            combined[i] = first[i];
        }

        for (var i = 0; i < second.Count; i++)
        {
            combined[first.Count + i] = second[i];
        }

        return combined;
    }

    /// <summary>Checks whether two updates can be merged into one append.</summary>
    /// <param name="pending">The earlier update.</param>
    /// <param name="next">The later update.</param>
    /// <returns><see langword="true"/> when both are valid appends with the same series key, plot type, X axis kind and style.</returns>
    private static bool CanAggregateAppend(ReactivePlotUpdate pending, ReactivePlotUpdate next) =>
        pending.Kind == ReactivePlotUpdateKind.Append
        && next.Kind == ReactivePlotUpdateKind.Append
        && pending.Key == next.Key
        && pending.PlotType == next.PlotType
        && pending.XAxisKind == next.XAxisKind
        && pending.Style == next.Style
        && IsAppendPayloadValid(pending)
        && IsAppendPayloadValid(next);

    /// <summary>Checks that an update has matching, non-empty X and Y values.</summary>
    /// <param name="update">The update to check.</param>
    /// <returns><see langword="true"/> when both collections exist, are not empty and have the same count.</returns>
    private static bool IsAppendPayloadValid(ReactivePlotUpdate update) =>
        update.X is not null
        && update.Y is not null
        && update.X.Count > 0
        && update.Y.Count > 0
        && update.X.Count == update.Y.Count;

    /// <summary>
    /// Checks an update, applies the point limit and sends it to the adapter for its series, creating the adapter if needed.
    /// Updates for stopped series are ignored. The first applied update makes a connecting binding active.
    /// </summary>
    /// <param name="update">The update to apply.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="adapterFactory">Creates adapters for new series.</param>
    /// <param name="adapters">The existing adapters by series key.</param>
    /// <param name="retained">The stored points for each series that has a point limit.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives state changes and errors.</param>
    private static void ApplyUpdate(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        IReactivePlotAdapterFactory adapterFactory,
        Dictionary<PlotSeriesKey, IReactivePlotAdapter> adapters,
        Dictionary<PlotSeriesKey, RetainedSeries> retained,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection)
    {
        if (stoppedSeries.Contains(update.Key))
        {
            return;
        }

        if (adapterFactory is PlatformReactivePlotAdapterFactory plotFactory)
        {
            update = plotFactory.ConfigureUpdate(update);
        }

        if (!Validate(update, options, stoppedSeries, connection))
        {
            return;
        }

        var boundedUpdate = ApplyRetention(update, options, retained);
        if (!adapters.TryGetValue(boundedUpdate.Key, out var adapter))
        {
            adapter = AddAdapter(boundedUpdate, adapterFactory, adapters);
        }

        adapter.Apply(boundedUpdate);
        if (connection.CurrentState is not ReactivePlotConnectionState.Connecting)
        {
            return;
        }

        connection.SetState(ReactivePlotConnectionState.Active);
    }

    /// <summary>Creates the adapter for a series. It is only stored once it exists, because the factory can refuse the plot type.</summary>
    /// <param name="update">The first update of the series.</param>
    /// <param name="adapterFactory">Creates the adapter.</param>
    /// <param name="adapters">The existing adapters by series key.</param>
    /// <returns>The new adapter.</returns>
    private static IReactivePlotAdapter AddAdapter(
        ReactivePlotUpdate update,
        IReactivePlotAdapterFactory adapterFactory,
        Dictionary<PlotSeriesKey, IReactivePlotAdapter> adapters)
    {
        var adapter = adapterFactory.Create(update.Key, update.PlotType);
        adapters.Add(update.Key, adapter);
        return adapter;
    }

    /// <summary>Checks whether a series keeps its own points and adds an update to them. Sending it the stored points would add those twice.</summary>
    /// <param name="update">The update to check.</param>
    /// <returns><see langword="true"/> for data logger and streamer appends.</returns>
    private static bool AddsToItsOwnPoints(ReactivePlotUpdate update) =>
        update.Kind == ReactivePlotUpdateKind.Append && update.PlotType is PlotType.DataLogger or PlotType.Streamer;

    /// <summary>Checks the Y axis index and the X and Y values of an update, and reports any problem as the error mode requires.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <returns><see langword="true"/> when the update can be applied; otherwise, <see langword="false"/>.</returns>
    private static bool Validate(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection) =>
        HasValidAxis(update, options, stoppedSeries, connection)
        && ((update.X, update.Y) switch
        {
            ({ } x, { } y) => ValidateUpdateValues(update, options, stoppedSeries, connection, x, y),
            _ => SurfaceValidationError(
                update,
                options,
                stoppedSeries,
                connection,
                "Reactive plot update X and Y collections must be non-null."),
        });

    /// <summary>Checks that the Y axis index is zero or more and below the maximum axis count. Reports an error if it is not.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <returns><see langword="true"/> when the update targets a valid axis.</returns>
    private static bool HasValidAxis(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection) =>
        (update.Key.Axis >= 0
        && update.Key.Axis < options.MaxAxisCount)
        || SurfaceValidationError(
            update,
            options,
            stoppedSeries,
            connection,
            $"Invalid Y-axis index: {update.Key.Axis}");

    /// <summary>Checks that the values are not empty and have matching counts. Clear updates always pass.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    /// <returns><see langword="true"/> when the update values are valid.</returns>
    private static bool ValidateUpdateValues(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection,
        IReadOnlyList<double> x,
        IReadOnlyList<double> y) =>
        update.Kind == ReactivePlotUpdateKind.Clear
        || (HasUpdateValues(update, options, stoppedSeries, connection, x, y)
        && (x.Count == y.Count
        || SurfaceValidationError(
            update,
            options,
            stoppedSeries,
            connection,
            "Reactive plot update X and Y collections must have matching counts.")));

    /// <summary>Checks that an update has non-empty X and Y collections. Reports an error if it does not.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    /// <returns><see langword="true"/> when the update carries at least one X and Y value.</returns>
    private static bool HasUpdateValues(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection,
        IReadOnlyList<double> x,
        IReadOnlyList<double> y) =>
        (x.Count != 0
        && y.Count != 0)
        || SurfaceValidationError(
            update,
            options,
            stoppedSeries,
            connection,
            "Reactive plot update must contain at least one X and Y value.");

    /// <summary>
    /// Handles an invalid update. Unless invalid updates are ignored, it adds an error to the connection.
    /// In the stop series error mode, it also stops the series and sets the connection to faulted.
    /// </summary>
    /// <param name="update">The invalid update.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives the error.</param>
    /// <param name="message">The description of the problem.</param>
    /// <returns>Always <see langword="false"/>, so that callers can reject the update.</returns>
    private static bool SurfaceValidationError(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection,
        string message)
    {
        if (options.ErrorMode == ReactivePlotErrorMode.IgnoreInvalidUpdates)
        {
            return false;
        }

        connection.AddError(
            new InvalidOperationException($"{message} Series='{update.Key.Name}', PlotType='{update.PlotType}'."));
        if (options.ErrorMode != ReactivePlotErrorMode.SurfaceAndStopSeries)
        {
            return false;
        }

        _ = stoppedSeries.Add(update.Key);
        connection.SetState(ReactivePlotConnectionState.Faulted);

        return false;
    }

    /// <summary>
    /// Adds a source stream error to the connection, whatever the error mode.
    /// In the stop series error mode, it also stops the series and sets the connection to faulted.
    /// </summary>
    /// <param name="source">The source that failed.</param>
    /// <param name="error">The error from the source.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives the error.</param>
    private static void HandleSourceError(
        IReactivePlotSource source,
        Exception error,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection)
    {
        connection.AddError(error);
        if (options.ErrorMode != ReactivePlotErrorMode.SurfaceAndStopSeries)
        {
            return;
        }

        _ = stoppedSeries.Add(source.Key);
        connection.SetState(ReactivePlotConnectionState.Faulted);
    }

    /// <summary>
    /// Applies the visible point limit of a series. The limit on the update wins over the limit in the options.
    /// Data logger and streamer appends pass the limit on to the adapter. Other updates return all the stored points. A clear update empties the stored points.
    /// </summary>
    /// <param name="update">The incoming update.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="retained">The stored points for each series.</param>
    /// <returns>The update to send to the adapter. It is unchanged when there is no positive limit.</returns>
    private static ReactivePlotUpdate ApplyRetention(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        Dictionary<PlotSeriesKey, RetainedSeries> retained)
    {
        if (update.Kind == ReactivePlotUpdateKind.Clear)
        {
            if (retained.TryGetValue(update.Key, out var retainedSeries))
            {
                retainedSeries.Clear();
            }

            return update;
        }

        var maxVisiblePoints = update.MaxPoints ?? options.MaxVisiblePoints;
        if (maxVisiblePoints is not { } visiblePoints || visiblePoints <= 0)
        {
            return update;
        }

        if (AddsToItsOwnPoints(update))
        {
            return update with { MaxPoints = visiblePoints };
        }

#if NET6_0_OR_GREATER
        ref var series = ref CollectionsMarshal.GetValueRefOrAddDefault(retained, update.Key, out var seriesExists);
        if (update.Kind == ReactivePlotUpdateKind.Replace || !seriesExists)
        {
            series = new();
        }
#else
        if (update.Kind == ReactivePlotUpdateKind.Replace || !retained.TryGetValue(update.Key, out var series))
        {
            series = new();
            retained[update.Key] = series;
        }
#endif

        series!.Append(update.X, update.Y, visiblePoints, options.OverflowStrategy);
        return update with { X = series.X.ToArray(), Y = series.Y.ToArray(), MaxPoints = visiblePoints };
    }

    /// <summary>Stores the points kept for one series that has a visible point limit.</summary>
    private sealed class RetainedSeries
    {
        /// <summary>Gets the retained X values.</summary>
        public List<double> X { get; } = [];

        /// <summary>Gets the retained Y values.</summary>
        public List<double> Y { get; } = [];

        /// <summary>
        /// Adds points and then trims to the limit. The drop newest strategy discards the latest points, or the whole addition when already full.
        /// Other strategies discard the oldest points.
        /// </summary>
        /// <param name="x">The X values to add.</param>
        /// <param name="y">The Y values to add.</param>
        /// <param name="maxVisiblePoints">The largest number of points to keep.</param>
        /// <param name="overflowStrategy">Decides which points to discard when the limit is exceeded.</param>
        public void Append(
            IReadOnlyList<double> x,
            IReadOnlyList<double> y,
            int maxVisiblePoints,
            ReactivePlotOverflowStrategy overflowStrategy)
        {
            if (overflowStrategy == ReactivePlotOverflowStrategy.DropNewest && X.Count >= maxVisiblePoints)
            {
                return;
            }

            X.AddRange(x);
            Y.AddRange(y);

            if (X.Count <= maxVisiblePoints)
            {
                return;
            }

            var excess = X.Count - maxVisiblePoints;
            if (overflowStrategy == ReactivePlotOverflowStrategy.DropNewest)
            {
                X.RemoveRange(maxVisiblePoints, excess);
                Y.RemoveRange(maxVisiblePoints, excess);
            }
            else
            {
                X.RemoveRange(0, excess);
                Y.RemoveRange(0, excess);
            }
        }

        /// <summary>Removes all stored points.</summary>
        public void Clear()
        {
            X.Clear();
            Y.Clear();
        }
    }
}
