// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Verifies native settings controls preserve cross-platform plot semantics.</summary>
[NotInParallel]
public sealed class LiveChartSettingsControlTests
{
    /// <summary>Verifies the settings cog opens the editor and checkbox input controls series visibility.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_CogAndCheckbox_OperateNativeEditor()
    {
        var observed = await PlotTestApp.Run(static () =>
        {
            using var chart = new LiveChart { ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.Numeric("series", 0, [1D], [1D]), PlotType.Line)] };
            PlotTestApp.Drain();
            var layout = (Grid)chart.Content;
            var toolbar = (HorizontalStackLayout)((ScrollView)layout.Children[1]).Content;
            var button = (Button)toolbar.Children[0];
            ((IButtonController)button).SendClicked();
            var scroll = (ScrollView)((Grid)layout.Children[2]).Children[1];
            var toggle = FindCheckbox((VerticalStackLayout)scroll.Content, "Visible");
            var initial = toggle.IsChecked;
            toggle.IsChecked = false;
            var hidden = !chart.ViewModel.SeriesSettings[0].IsVisible;
            toggle.IsChecked = true;
            var restored = chart.ViewModel.SeriesSettings[0].IsVisible;
            var opened = scroll.IsVisible;
            ((IButtonController)button).SendClicked();
            return (button.Text, button.AutomationId, Description: SemanticProperties.GetDescription(button), initial, hidden, restored, opened, Closed: !scroll.IsVisible);
        });
        await Assert.That(observed.Text).IsEqualTo("\u2699");
        await Assert.That(observed.AutomationId).IsEqualTo("PlotSettings");
        await Assert.That(observed.Description).IsEqualTo("Plot settings");
        await Assert.That(observed.initial).IsTrue();
        await Assert.That(observed.hidden).IsTrue();
        await Assert.That(observed.restored).IsTrue();
        await Assert.That(observed.opened).IsTrue();
        await Assert.That(observed.Closed).IsTrue();
    }

    /// <summary>Finds a labeled checkbox in the native editor.</summary>
    /// <param name="settings">The editor layout.</param>
    /// <param name="caption">The selection caption.</param>
    /// <returns>The native checkbox.</returns>
    /// <exception cref="InvalidOperationException">No checkbox matches the caption.</exception>
    private static CheckBox FindCheckbox(VerticalStackLayout settings, string caption)
    {
        foreach (var child in settings.Children)
        {
            if (child is HorizontalStackLayout row && row.Children[0] is Label label && label.Text == caption && row.Children[1] is CheckBox checkbox)
            {
                return checkbox;
            }
        }

        throw new InvalidOperationException($"Missing settings checkbox: {caption}");
    }
}
