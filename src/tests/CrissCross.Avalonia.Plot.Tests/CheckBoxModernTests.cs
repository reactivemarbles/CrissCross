// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CheckBoxModern = CrissCross.Reactive.Avalonia.UI.Controls.CheckBoxModern;
#else
using CheckBoxModern = CrissCross.Avalonia.UI.Controls.CheckBoxModern;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Verifies the shared modern checkbox template honors its brush properties.</summary>
[NotInParallel]
public sealed class CheckBoxModernTests
{
    /// <summary>The explicitly configured checkbox size.</summary>
    private const double BoxSize = 22;

    /// <summary>Verifies custom fills and glyphs in all checkbox states and both visual variants.</summary>
    /// <param name="light">Whether to use the light theme.</param>
    /// <param name="radio">Whether to use the circular visual variant.</param>
    /// <param name="state">The checked, unchecked, or indeterminate state.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task Template_StateAndCustomBrushes_AreRendered(
        [Matrix(false, true)] bool light,
        [Matrix(false, true)] bool radio,
        [Matrix(false, true, null)] bool? state) =>
        await PlotTestApp.RunAsync(async () =>
        {
            var checkbox = new CheckBoxModern
            {
                BoxSize = BoxSize,
                CheckBackground = Brushes.Red,
                IsCheckedBackground = Brushes.Green,
                Stroke = Brushes.Blue,
                Foreground = Brushes.White,
                IsThreeState = true,
                IsChecked = state,
                RadioButtonStyle = radio,
                Content = "Selection",
            };
            var window = new Window { Content = checkbox, RequestedThemeVariant = light ? ThemeVariant.Light : ThemeVariant.Dark, SizeToContent = SizeToContent.WidthAndHeight };
            try
            {
                window.Show();
                window.UpdateLayout();
                var square = Find<Border>(checkbox, "PART_CheckBox");
                var tick = Find<PathIcon>(checkbox, "CheckGlyph");
                var dot = Find<Border>(checkbox, "IndeterminateGlyph");
                await Assert.That(square.Bounds.Width).IsEqualTo(BoxSize);
                await Assert.That(square.Bounds.Height).IsEqualTo(BoxSize);
                await Assert.That(square.Background).IsEqualTo(state == false ? Brushes.Red : Brushes.Green);
                await Assert.That(square.BorderBrush).IsEqualTo(Brushes.Blue);
                await Assert.That(tick.Foreground).IsEqualTo(Brushes.White);
                await Assert.That(dot.Background).IsEqualTo(Brushes.White);
                await Assert.That(tick.IsVisible).IsEqualTo(state == true && !radio);
                await Assert.That(dot.IsVisible).IsEqualTo(state is null || (state == true && radio));
                checkbox.IsCheckedBackground = Brushes.Yellow;
                checkbox.CheckBackground = Brushes.Purple;
                await Assert.That(square.Background).IsEqualTo(state == false ? Brushes.Purple : Brushes.Yellow);
                checkbox.IsChecked = false;
                await Assert.That(square.Background).IsEqualTo(Brushes.Purple);
                await Assert.That(tick.IsVisible).IsFalse();
                await Assert.That(dot.IsVisible).IsFalse();
                checkbox.IsChecked = true;
                await Assert.That(square.Background).IsEqualTo(Brushes.Yellow);
                await Assert.That(tick.IsVisible).IsEqualTo(!radio);
                await Assert.That(dot.IsVisible).IsEqualTo(radio);
                return true;
            }
            finally
            {
                window.Close();
            }
        });

    /// <summary>Finds a named visual in the applied control template.</summary>
    /// <typeparam name="T">The expected visual type.</typeparam>
    /// <param name="root">The templated control.</param>
    /// <param name="name">The template part name.</param>
    /// <returns>The named visual.</returns>
    /// <exception cref="InvalidOperationException">The checkbox template has no part of the requested type and name.</exception>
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

        throw new InvalidOperationException($"Missing checkbox template part: {name}");
    }
}
