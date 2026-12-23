// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif
using CrissCross.Plot.Plottables;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Uses a live chart's settings panel the way a person does.</summary>
[NotInParallel]
public sealed class LiveChartSettingsPanelTests
{
    /// <summary>The label of the button that sets fixed axis ranges.</summary>
    private const string ApplyRanges = "Apply fixed ranges";

    /// <summary>The label of the button that connects the feeds again.</summary>
    private const string Reconnect = "Apply and reconnect feeds";

    /// <summary>The label of the largest batch.</summary>
    private const string BatchSize = "Maximum batch size";

    /// <summary>The label of the lowest horizontal value.</summary>
    private const string HorizontalMinimum = "X minimum";

    /// <summary>The label of the highest horizontal value.</summary>
    private const string HorizontalMaximum = "X maximum";

    /// <summary>The label of the lowest vertical value.</summary>
    private const string VerticalMinimum = "Y minimum";

    /// <summary>The label of the highest vertical value.</summary>
    private const string VerticalMaximum = "Y maximum";

    /// <summary>A name to type.</summary>
    private const string NewName = "Renamed";

    /// <summary>A whole number to type.</summary>
    private const int Typed = 7;

    /// <summary>The values of a series.</summary>
    private static readonly double[] Values = [1, 2, 3];

    /// <summary>Checks a button that shows or hides something changes it, and pressing it again changes it back.</summary>
    /// <param name="label">The label of the button.</param>
    /// <param name="position">Where the series selector is.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Follow / explore data", LegendPosition.Top)]
    [Arguments("Pointer values", LegendPosition.Top)]
    [Arguments("Light / dark plot", LegendPosition.Top)]
    [Arguments("Plot legend", LegendPosition.Top)]
    [Arguments("Grid lines", LegendPosition.Top)]
    [Arguments("Series selector", LegendPosition.Top)]
    [Arguments("Series selector", LegendPosition.Right)]
    [Arguments("Y-axis visibility", LegendPosition.Top)]
    public async Task Button_SwitchesAndSwitchesBack(string label, LegendPosition position)
    {
        var (before, pressed, pressedTwice) = await Use(PlotType.Line, (chart, panel) =>
        {
            chart.LegendPosition = position;
            var first = IsOn(chart, label);
            Press(panel, label);
            var second = IsOn(chart, label);
            Press(panel, label);
            return (first, second, IsOn(chart, label));
        });

        await Assert.That(pressed).IsEqualTo(!before);
        await Assert.That(pressedTwice).IsEqualTo(before);
    }

    /// <summary>Checks a crosshair can be added, and clearing the annotations takes it away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Crosshair_IsAddedAndCleared()
    {
        var (before, added, cleared) = await Use(PlotType.Line, static (chart, panel) =>
        {
            var first = CountCrosshairs(chart);
            Press(panel, "Add crosshair");
            var second = CountCrosshairs(chart);
            Press(panel, "Clear annotations");
            return (first, second, CountCrosshairs(chart));
        });

        await Assert.That(added).IsEqualTo(before + 1);
        await Assert.That(cleared).IsEqualTo(before);
    }

    /// <summary>Checks fitting the axes brings the data back into view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FitAxes_ShowsTheData()
    {
        const double FarAway = 1_000;
        var limits = await Use(PlotType.Line, static (chart, panel) =>
        {
            var plot = chart.ViewModel!.AvaPlot1vm!.Plot;
            plot.Axes.SetLimits(FarAway, FarAway + 1, FarAway, FarAway + 1);
            Press(panel, "Fit axes now");
            return plot.Axes.GetLimits();
        });

        await Assert.That(limits.Left).IsLessThanOrEqualTo(Values[0]);
        await Assert.That(limits.Right).IsGreaterThanOrEqualTo(Values[^1]);
        await Assert.That(limits.Right).IsLessThan(FarAway);
    }

    /// <summary>Checks a fixed range is used when it makes sense, and left alone with a message when it does not.</summary>
    /// <param name="minimum">The lowest value to type.</param>
    /// <param name="maximum">The highest value to type.</param>
    /// <param name="isValid">Whether the range makes sense.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("-3", "9", true)]
    [Arguments("9", "-3", false)]
    [Arguments("4", "4", false)]
    [Arguments("", "4", false)]
    [Arguments("NaN", "4", false)]
    [Arguments("0", "Infinity", false)]
    public async Task FixedRange_IsUsedWhenItMakesSense(string minimum, string maximum, bool isValid)
    {
        var (before, after, hasMessage) = await Use(PlotType.Line, (chart, panel) =>
        {
            var model = chart.ViewModel!;
            var first = (model.XAxis1.Min, model.XAxis1.Max);
            Edit(panel, HorizontalMinimum, minimum);
            Edit(panel, HorizontalMaximum, maximum);
            Press(panel, ApplyRanges);
            return (first, (model.XAxis1.Min, model.XAxis1.Max), HasMessage(panel, "Enter finite numbers"));
        });

        var expected = isValid
            ? (double.Parse(minimum, CultureInfo.CurrentCulture), double.Parse(maximum, CultureInfo.CurrentCulture))
            : before;
        await Assert.That((after, hasMessage)).IsEqualTo((expected, !isValid));
    }

    /// <summary>Checks the range boxes start with the range in view, and follow the vertical axis that is picked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeBoxes_StartWithTheRangeInView()
    {
        var (horizontal, vertical, last) = await Use(PlotType.Line, static (chart, _) =>
        {
            var model = chart.ViewModel!;
            var plot = model.AvaPlot1vm!.Plot;
            Toggle(chart);
            plot.Axes.SetLimitsX(-Typed, Typed, model.XAxis1);
            plot.Axes.SetLimitsY(0, Typed, model.YAxisList[0]);
            plot.Axes.SetLimitsY(1, Typed, model.YAxisList[^1]);
            Toggle(chart);
            var panel = GetPanel(chart);
            var first = (FindEditor(panel, HorizontalMinimum).Text, FindEditor(panel, HorizontalMaximum).Text);
            var second = (FindEditor(panel, VerticalMinimum).Text, FindEditor(panel, VerticalMaximum).Text);
            FindAll<ComboBox>(panel, box => ReferenceEquals(box.ItemsSource, model.YAxisList))[0].SelectedIndex = model.YAxisList.Count - 1;
            return (first, second, (FindEditor(panel, VerticalMinimum).Text, FindEditor(panel, VerticalMaximum).Text));
        });

        await Assert.That(horizontal).IsEqualTo(("-7", "7"));
        await Assert.That(vertical).IsEqualTo(("0", "7"));
        await Assert.That(last).IsEqualTo(("1", "7"));
    }

    /// <summary>Checks new batch settings connect the feeds again and are shown when the panel reopens, and bad ones only show a message.</summary>
    /// <param name="window">The batch window to type.</param>
    /// <param name="size">The batch size to type.</param>
    /// <param name="isValid">Whether the settings can be used.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("0", "7", true)]
    [Arguments("-1", "7", false)]
    [Arguments("9999999999", "7", false)]
    [Arguments("text", "7", false)]
    [Arguments("0", "0", false)]
    [Arguments("0", "1.5", false)]
    public async Task BatchSettings_AreUsedWhenTheyMakeSense(string window, string size, bool isValid)
    {
        var (isSameSeries, hasMessage, shown) = await Use(PlotType.Line, (chart, panel) =>
        {
            var series = chart.ViewModel!.SeriesSettings[0];
            Edit(panel, "Batch window (milliseconds)", window);
            Edit(panel, BatchSize, size);
            Press(panel, Reconnect);
            var isSame = ReferenceEquals(series, chart.ViewModel.SeriesSettings[0]);
            return (isSame, HasMessage(panel, "Use a nonnegative batch window"), FindEditor(GetPanel(chart), BatchSize).Text);
        });

        await Assert.That(isSameSeries).IsEqualTo(!isValid);
        await Assert.That(hasMessage).IsEqualTo(!isValid);
        await Assert.That(shown).IsEqualTo(size);
    }

    /// <summary>Checks pressing the settings button again closes the panel, and once more opens a new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SettingsButton_OpensAndCloses()
    {
        var (closed, reopened, panels) = await Use(PlotType.Line, static (chart, _) =>
        {
            Toggle(chart);
            var isClosed = !IsOpen(chart);
            Toggle(chart);
            return (isClosed, IsOpen(chart), CountPanels(chart));
        });

        await Assert.That(closed).IsTrue();
        await Assert.That(reopened).IsTrue();
        await Assert.That(panels).IsEqualTo(1);
    }

    /// <summary>Checks each kind of series offers the settings that it can use, and typing into them changes the series.</summary>
    /// <param name="type">The kind of series.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.Signal)]
    [Arguments(PlotType.Area)]
    [Arguments(PlotType.Bar)]
    [Arguments(PlotType.Streamer)]
    public async Task SeriesSettings_FollowTheKindOfSeries(PlotType type)
    {
        var observed = await Use(type, static (chart, panel) =>
        {
            var series = chart.ViewModel!.SeriesSettings[0];
            Edit(panel, "Series name", NewName);
            Edit(panel, "Retained points", "7");
            var limit = series.MaxPoints;
            Edit(panel, "Retained points", string.Empty);
            return (
                series.SeriesLabel,
                limit,
                NoLimit: series.MaxPoints,
                Line: TryEdit(panel, "Line width") ? series.LineWidth : double.NaN,
                Marker: TryEdit(panel, "Marker size") ? series.MarkerSize : double.NaN,
                Baseline: TryEdit(panel, "Custom baseline") ? series.Baseline : double.NaN,
                Period: TryEdit(panel, "Sample interval") ? series.SamplePeriod : double.NaN);
        });

        var line = type == PlotType.Bar ? double.NaN : Typed;
        await Assert.That(observed.SeriesLabel).IsEqualTo(NewName);
        await Assert.That(observed.limit).IsEqualTo(Typed);
        await Assert.That(observed.NoLimit).IsNull();
        await Assert.That(observed.Line).IsEqualTo(line);
        await Assert.That(observed.Marker).IsEqualTo(line);
        await Assert.That(observed.Baseline).IsEqualTo(type == PlotType.Area ? Typed : double.NaN);
        await Assert.That(observed.Period).IsEqualTo(type == PlotType.Streamer ? Typed : double.NaN);
    }

    /// <summary>Checks a value that a series cannot use is not kept.</summary>
    /// <param name="label">The label of the setting.</param>
    /// <param name="value">The value to type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Line width", "-1")]
    [Arguments("Line width", "wide")]
    [Arguments("Marker size", "NaN")]
    [Arguments("Sample interval", "0")]
    [Arguments("Retained points", "1.5")]
    [Arguments("Retained points", "9999999999")]
    public async Task UnusableValue_IsNotKept(string label, string value)
    {
        var (before, after) = await Use(PlotType.Streamer, (chart, panel) =>
        {
            var series = chart.ViewModel!.SeriesSettings[0];
            var first = (series.LineWidth, series.MarkerSize, series.SamplePeriod, series.MaxPoints);
            Edit(panel, label, value);
            return (first, (series.LineWidth, series.MarkerSize, series.SamplePeriod, series.MaxPoints));
        });

        await Assert.That(after).IsEqualTo(before);
    }

    /// <summary>Checks lines that were added without a feed have settings too.</summary>
    /// <param name="isSignal">Whether the line is a signal, which can show pointer values but cannot be paused.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task LineWithoutAFeed_HasSettings(bool isSignal)
    {
        var observed = await PlotTestApp.Run(() =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            if (isSignal)
            {
                chart.SignalWithPoints = ("Old", Values, Values, 0);
            }
            else
            {
                chart.ScatterWithPoints = ("Old", Values, Values, 0);
            }

            var window = Show(chart);
            var panel = GetPanel(chart);
            var settings = model.PlotLinesCollectionUI[0].ChartSettings;
            Edit(panel, "Series name", NewName);
            Edit(panel, "Line width", "7");
            var pause = FindToggle(panel, "Pause feed");
            var pointer = FindToggle(panel, "Pointer values");
            FindToggle(panel, "Visible")!.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            window.Close();
            return (settings.ItemName, settings.LineWidth, settings.IsChecked, CanPause: pause is not null, HasPointer: pointer is not null);
        });

        await Assert.That(observed.ItemName).IsEqualTo(NewName);
        await Assert.That(observed.LineWidth).IsEqualTo(Typed);
        await Assert.That(observed.IsChecked).IsFalse();
        await Assert.That(observed.CanPause).IsEqualTo(!isSignal);
        await Assert.That(observed.HasPointer).IsEqualTo(isSignal);
    }

    /// <summary>Opens the settings of a chart with one series.</summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="type">The kind of series.</param>
    /// <param name="use">Uses the chart and its settings panel.</param>
    /// <returns>The result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task<T> Use<T>(PlotType type, Func<LiveChart, Control, T> use) =>
        PlotTestApp.Run(() =>
        {
            var chart = new LiveChart();
            using var model = chart.ViewModel!;
            chart.ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.Numeric("Speed", 0, Values, Values), type)];
            var window = Show(chart);
            var result = use(chart, GetPanel(chart));
            window.Close();
            return result;
        });

    /// <summary>Shows a chart in a window and opens its settings.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The window.</returns>
    private static Window Show(LiveChart chart)
    {
        var window = new Window { Content = chart };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // The settings show the ranges in view, and a chart has none until it is drawn.
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Toggle(chart);
        return window;
    }

    /// <summary>Presses the settings button.</summary>
    /// <param name="chart">The chart.</param>
    private static void Toggle(LiveChart chart)
    {
        chart.FindControl<Button>("PlotSettings")!.RaiseEvent(new(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Gets the open settings panel.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The panel.</returns>
    private static Control GetPanel(LiveChart chart) => FindAll<Popup>(chart, static popup => popup.IsOpen)[0].Child!;

    /// <summary>Determines whether the settings are open.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>Whether they are open.</returns>
    private static bool IsOpen(LiveChart chart) => FindAll<Popup>(chart, static popup => popup.IsOpen).Count > 0;

    /// <summary>Counts the settings panels that the chart holds, open or not.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The number of panels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CountPanels(LiveChart chart) =>
        FindAll<Popup>(chart, static popup => popup.Child is Border { Child: ScrollViewer }).Count;

    /// <summary>Counts the crosshairs in the plot.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The number of crosshairs.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CountCrosshairs(LiveChart chart) =>
        chart.ViewModel!.AvaPlot1vm!.Plot.PlottableList.FindAll(static plottable => plottable is Crosshair { IsVisible: true }).Count;

    /// <summary>Gets the state that a button switches.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="label">The label of the button.</param>
    /// <returns>Whether it is on.</returns>
    private static bool IsOn(LiveChart chart, string label)
    {
        var model = chart.ViewModel!;
        var plot = model.AvaPlot1vm!.Plot;
        return label switch
        {
            "Follow / explore data" => plot.Axes.ContinuouslyAutoscale,
            "Pointer values" => model.CrossHairEnabled,
            "Light / dark plot" => model.CurrentTheme == ReactivePlotTheme.Dark,
            "Plot legend" => plot.Legend.IsVisible,
            "Grid lines" => plot.Grid.XAxisStyle.MajorLineStyle.Width > 0,
            "Series selector" => chart.FindControl<Control>(chart.LegendPosition == LegendPosition.Top ? "TopLegend" : "RightLegend")!.IsVisible,
            _ => model.YAxisList[0].IsVisible,
        };
    }

    /// <summary>Presses a button in the panel.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label of the button.</param>
    private static void Press(Control panel, string label)
    {
        FindAll<Button>(panel, button => string.Equals(AutomationProperties.GetName(button), label, StringComparison.Ordinal))[0].RaiseEvent(new(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Types a number into a setting, if the panel has it.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label of the setting.</param>
    /// <returns>Whether the panel has the setting.</returns>
    private static bool TryEdit(Control panel, string label)
    {
        if (FindAll<TextBlock>(panel, text => string.Equals(text.Text, label, StringComparison.Ordinal)).Count == 0)
        {
            return false;
        }

        Edit(panel, label, Typed.ToString(CultureInfo.CurrentCulture));
        return true;
    }

    /// <summary>Types into a setting and leaves it.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label of the setting.</param>
    /// <param name="value">The text to type.</param>
    private static void Edit(Control panel, string label, string value)
    {
        var editor = FindEditor(panel, label);
        editor.Text = value;
        editor.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Finds the text box after a label.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label.</param>
    /// <returns>The text box.</returns>
    private static TextBox FindEditor(Control panel, string label)
    {
        var text = FindAll<TextBlock>(panel, text => string.Equals(text.Text, label, StringComparison.Ordinal))[0];
        var siblings = ((Panel)text.Parent!).Children;
        var index = siblings.IndexOf(text);
        while (siblings[index] is not TextBox)
        {
            index++;
        }

        return (TextBox)siblings[index];
    }

    /// <summary>Finds a check box by its label.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="label">The label.</param>
    /// <returns>The check box, or null when the panel does not have it.</returns>
    private static CheckBox? FindToggle(Control panel, string label)
    {
        var toggles = FindAll<CheckBox>(panel, toggle => Equals(toggle.Content, label));
        return toggles.Count > 0 ? toggles[0] : null;
    }

    /// <summary>Determines whether the panel shows a message.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="start">The start of the message.</param>
    /// <returns>Whether it is shown.</returns>
    private static bool HasMessage(Control panel, string start) =>
        FindAll<TextBlock>(panel, text => text.Text?.StartsWith(start, StringComparison.Ordinal) == true).Count > 0;

    /// <summary>Finds every control of a type inside another.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="root">The outer control.</param>
    /// <param name="predicate">Whether to include a control.</param>
    /// <returns>The controls.</returns>
    private static List<T> FindAll<T>(Control root, Func<T, bool> predicate)
        where T : Control
    {
        List<T> found = [];
        foreach (var child in root.GetLogicalDescendants())
        {
            if (child is T match && predicate(match))
            {
                found.Add(match);
            }
        }

        return found;
    }
}
