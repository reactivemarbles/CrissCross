// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Verifies legend checkbox appearance and series toggling across both Avalonia plot variants.</summary>
[NotInParallel]
public sealed class AvaloniaLegendCheckBoxTests
{
    /// <summary>The WPF checkbox square size.</summary>
    private const double SquareSize = 22;

    /// <summary>The test window width.</summary>
    private const int WindowWidth = 800;

    /// <summary>The test window height.</summary>
    private const int WindowHeight = 600;

    /// <summary>Verifies both legends use the series-colored square and preserve pointer/keyboard bindings.</summary>
    /// <param name="light">Whether to verify the light theme.</param>
    /// <returns>The asynchronous test.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public Task Legends_KeepSeriesColorAndToggleFromPointerAndKeyboard(bool light) =>
        PlotTestApp.RunAsync(async () =>
        {
            var chart = new LiveChart();
            using var vm = chart.ViewModel!;
            var window = new Window { Content = chart, Width = WindowWidth, Height = WindowHeight, RequestedThemeVariant = light ? ThemeVariant.Light : ThemeVariant.Dark };
            try
            {
                chart.ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.Numeric("Legend series", 0, [0D], [1D]), PlotType.Scatter, new() { Color = "Red" })];
                window.Show();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                var settings = vm.PlotLinesCollectionUI[0].ChartSettings;
                settings.Color = "Red";
                settings.ColorText = "White";
                settings.IsChecked = true;
                var top = Find<CheckBox>(chart.TopLegendViewer, "CheckBoxDataLogger");
                var right = Find<CheckBox>(chart.RightLegendViewer, "CheckBoxDataLogger");
                await VerifyCheckbox(window, top, top, right, settings);
                chart.LegendPosition = LegendPosition.Right;
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                await VerifyCheckbox(window, right, top, right, settings);

                PlotTestApp.SaveSnapshot(window, light ? "legend-checkbox-light.png" : "legend-checkbox-dark.png");
                return true;
            }
            finally
            {
                window.Close();
            }
        });

    /// <summary>Verifies one rendered checkbox and its two-way series bindings.</summary>
    /// <param name="window">The input host.</param>
    /// <param name="checkbox">The tested checkbox.</param>
    /// <param name="top">The top legend checkbox.</param>
    /// <param name="right">The right legend checkbox.</param>
    /// <param name="settings">The shared series settings.</param>
    /// <returns>The asynchronous assertions.</returns>
    private static async Task VerifyCheckbox(Window window, CheckBox checkbox, CheckBox top, CheckBox right, ChartObjects settings)
    {
        checkbox.ApplyTemplate();
        window.UpdateLayout();
        var square = Find<Border>(checkbox, "PART_CheckBox");
        var glyph = Find<PathIcon>(checkbox, "CheckGlyph");
        await Assert.That(square.Bounds.Width).IsEqualTo(SquareSize);
        await Assert.That(square.Bounds.Height).IsEqualTo(SquareSize);
        await Assert.That(BrushColor(square.Background)).IsEqualTo(Colors.Red);
        await Assert.That(BrushColor(glyph.Foreground)).IsEqualTo(Colors.White);
        await Assert.That(glyph.IsVisible).IsTrue();
        await Assert.That(AutomationProperties.GetName(checkbox)).IsEqualTo("Legend series");
        var point = square.TranslatePoint(new Rect(square.Bounds.Size).Center, window)!.Value;
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        await Assert.That(settings.IsChecked).IsFalse();
        await Assert.That(top.IsChecked).IsFalse();
        await Assert.That(right.IsChecked).IsFalse();
        await Assert.That(glyph.IsVisible).IsFalse();
        await Assert.That(BrushColor(square.Background)).IsEqualTo(Colors.Red);
        await Assert.That(checkbox.Focus()).IsTrue();
        window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, " ");
        window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.Space, " ");
        Dispatcher.UIThread.RunJobs();
        await Assert.That(settings.IsChecked).IsTrue();
        await Assert.That(top.IsChecked).IsTrue();
        await Assert.That(right.IsChecked).IsTrue();
        settings.Color = "Green";
        await Assert.That(BrushColor(square.Background)).IsEqualTo(Colors.Green);
        settings.Color = "Red";
    }

    /// <summary>Reads both mutable and immutable solid brush colors.</summary>
    /// <param name="brush">The rendered brush.</param>
    /// <returns>The solid color.</returns>
    /// <exception cref="InvalidOperationException">The series brush has no solid color.</exception>
    private static Color BrushColor(IBrush? brush) => brush switch
    {
        SolidColorBrush solid => solid.Color,
        ImmutableSolidColorBrush immutable => immutable.Color,
        _ => throw new InvalidOperationException("Expected a solid series brush."),
    };

    /// <summary>Finds a rendered template or legend control by name.</summary>
    /// <typeparam name="T">The control type.</typeparam>
    /// <param name="root">The rendered root.</param>
    /// <param name="name">The expected control name.</param>
    /// <returns>The rendered control.</returns>
    /// <exception cref="InvalidOperationException">The legend has no control of the requested type and name.</exception>
    private static T Find<T>(Control root, string name)
        where T : Control
    {
        foreach (var child in root.GetVisualDescendants())
        {
            if (child is T control && control.Name == name)
            {
                return control;
            }
        }

        throw new InvalidOperationException($"Missing legend control: {name}");
    }
}
