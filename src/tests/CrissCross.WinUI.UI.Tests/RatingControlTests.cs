// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using ControlTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;
using Panel = Microsoft.UI.Xaml.Controls.Panel;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="RatingControl"/>.</summary>
public sealed class RatingControlTests
{
    /// <summary>A position selects half stars, or whole stars when half stars are off.</summary>
    /// <param name="percentage">The position.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="isHalfStarEnabled">Whether half stars can be selected.</param>
    /// <param name="expected">The expected number of half stars.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 5, true, 0)]
    [Arguments(1D, 5, true, 0)]
    [Arguments(3D, 5, true, 1)]
    [Arguments(10D, 5, true, 1)]
    [Arguments(15D, 5, true, 2)]
    [Arguments(100D, 5, true, 10)]
    [Arguments(150D, 5, true, 10)]
    [Arguments(-20D, 5, true, 0)]
    [Arguments(10D, 5, false, 0)]
    [Arguments(20D, 5, false, 2)]
    [Arguments(25D, 5, false, 4)]
    [Arguments(100D, 5, false, 10)]
    [Arguments(100D, 3, false, 6)]
    [Arguments(50D, 10, true, 10)]
    public async Task GetUnits_FitsThePosition(double percentage, int starCount, bool isHalfStarEnabled, int expected) =>
        await Assert.That(RatingControl.GetUnits(percentage, starCount, isHalfStarEnabled)).IsEqualTo(expected);

    /// <summary>A star is empty, half or full.</summary>
    /// <param name="index">The position of the star.</param>
    /// <param name="units">The rating in half stars.</param>
    /// <param name="symbol">The expected symbol.</param>
    /// <param name="isFilled">Whether the star is filled.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, 0, SymbolRegular.Star28, false)]
    [Arguments(0, 1, SymbolRegular.StarHalf28, false)]
    [Arguments(0, 2, SymbolRegular.Star28, true)]
    [Arguments(2, 4, SymbolRegular.Star28, false)]
    [Arguments(2, 5, SymbolRegular.StarHalf28, false)]
    [Arguments(2, 10, SymbolRegular.Star28, true)]
    public async Task GetStar_FitsTheRating(int index, int units, SymbolRegular symbol, bool isFilled) =>
        await Assert.That(RatingControl.GetStar(index, units)).IsEqualTo((symbol, isFilled));

    /// <summary>Changes are clamped to the available range and only a different effective rating raises an event.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Value_ClampsAndReportsEffectiveChanges()
    {
        const double initialRating = 3.5D;
        const double excessiveRating = 20D;
        const double defaultMaximum = 5D;
        const double laterRating = 4D;
        const double reducedMaximum = 2D;
        const int secondChange = 2;
        const int thirdChange = 3;
        const int fourthIndex = 4;
        const int defaultStarCount = 5;
        const int expectedFinalChanges = 6;
        var result = 0;
        await WinUiThread.Run(async () =>
        {
            var control = new RatingControl();
            var changes = new List<double>();
            control.ValueChanged += (_, _) => changes.Add(control.Value);

            control.Value = initialRating;
            control.Value = double.NaN;
            await Assert.That(control.Value).IsEqualTo(initialRating);
            await Assert.That(changes.Count).IsEqualTo(1);

            control.Value = excessiveRating;
            await Assert.That(control.Value).IsEqualTo(defaultMaximum);
            await Assert.That(changes.Count).IsEqualTo(secondChange);
            await Assert.That(changes[1]).IsEqualTo(defaultMaximum);

            control.Value = -1D;
            await Assert.That(control.Value).IsEqualTo(0D);
            await Assert.That(changes.Count).IsEqualTo(thirdChange);
            await Assert.That(changes[secondChange]).IsEqualTo(0D);

            control.Value = laterRating;
            control.MaxRating = secondChange;
            await Assert.That(control.Value).IsEqualTo(reducedMaximum);
            await Assert.That(changes.Count).IsEqualTo(defaultStarCount);
            await Assert.That(changes[fourthIndex]).IsEqualTo(reducedMaximum);

            control.MaxRating = 0;
            await Assert.That(control.Value).IsEqualTo(1D);
            await Assert.That(changes.Count).IsEqualTo(expectedFinalChanges);
            await Assert.That(changes[defaultStarCount]).IsEqualTo(1D);
            control.MaxRating = -1;
            await Assert.That(changes.Count).IsEqualTo(expectedFinalChanges);
            result = changes.Count;
        });

        await Assert.That(result).IsEqualTo(expectedFinalChanges);
    }

    /// <summary>The template adds and hides stars as the maximum changes and renders half and whole ratings.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_TracksRatingAndMaximum()
    {
        const double halfRating = 2.5D;
        const int defaultStarCount = 5;
        const int thirdStarIndex = 2;
        const int reducedMaximum = 3;
        const int fifthStarIndex = 4;
        const int seventhStarIndex = 6;
        const int expandedMaximum = 7;
        var result = 0;
        await WinUiThread.Run(async () =>
        {
            var control = new RatingControl { Value = halfRating };
            await TestWindow.Show(control, async () =>
            {
                var stars = TestWindow.Find<Panel>(control, "StarsContainer")!;
                await Assert.That(stars).IsNotNull();
                await Assert.That(stars.Children.Count).IsEqualTo(defaultStarCount);

                var first = (SymbolIcon)stars.Children[0];
                var third = (SymbolIcon)stars.Children[thirdStarIndex];
                var fifth = (SymbolIcon)stars.Children[fifthStarIndex];
                await Assert.That(first.Symbol).IsEqualTo(SymbolRegular.Star28);
                await Assert.That(first.Filled).IsTrue();
                await Assert.That(third.Symbol).IsEqualTo(SymbolRegular.StarHalf28);
                await Assert.That(third.Filled).IsFalse();
                await Assert.That(fifth.Filled).IsFalse();

                control.HalfStarEnabled = false;
                await Assert.That(third.Symbol).IsEqualTo(SymbolRegular.Star28);
                await Assert.That(third.Filled).IsTrue();

                control.MaxRating = expandedMaximum;
                await Assert.That(stars.Children.Count).IsEqualTo(expandedMaximum);
                var seventh = (SymbolIcon)stars.Children[seventhStarIndex];
                await Assert.That(seventh.Visibility).IsEqualTo(Visibility.Visible);
                await Assert.That(seventh.Filled).IsFalse();

                control.MaxRating = reducedMaximum;
                await Assert.That(fifth.Visibility).IsEqualTo(Visibility.Collapsed);
                await Assert.That(seventh.Visibility).IsEqualTo(Visibility.Collapsed);
                control.MaxRating = expandedMaximum;
                await Assert.That(stars.Children.Count).IsEqualTo(expandedMaximum);
                await Assert.That(seventh.Visibility).IsEqualTo(Visibility.Visible);
            });
            result = control.MaxRating;
        });

        await Assert.That(result).IsEqualTo(expandedMaximum);
    }

    /// <summary>A template without star parts still accepts and clamps rating changes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TemplateWithoutStarParts_StillClampsTheRating()
    {
        const double initialRating = 4D;
        const int reducedMaximum = 2;
        await WinUiThread.Run(async () =>
        {
            var control = new RatingControl
            {
                Template = (ControlTemplate)XamlReader.Load(
                    "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" TargetType=\"ContentControl\"><Grid /></ControlTemplate>"),
            };
            await TestWindow.Show(control, async () =>
            {
                control.Value = initialRating;
                await Assert.That(control.Value).IsEqualTo(initialRating);

                control.MaxRating = reducedMaximum;
                await Assert.That(control.Value).IsEqualTo((double)reducedMaximum);
                control.HalfStarEnabled = false;
                await Assert.That(control.Value).IsEqualTo((double)reducedMaximum);
            });
        });
    }

    /// <summary>Content and enabled changes select the corresponding template states.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_TracksContentAndEnabledStates()
    {
        string? finalContentState = null;
        await WinUiThread.Run(async () =>
        {
            var control = new RatingControl();
            await TestWindow.Show(control, async () =>
            {
                var root = (FrameworkElement)VisualTreeHelper.GetChild(control, 0);
                var groups = VisualStateManager.GetVisualStateGroups(root);
                await Assert.That(groups[0].CurrentState.Name).IsEqualTo("Normal");
                await Assert.That(groups[1].CurrentState.Name).IsEqualTo("NoContent");

                control.Content = "Rated";
                control.IsEnabled = false;
                await Assert.That(await TestWindow.WaitUntil(() => groups[0].CurrentState.Name == "Disabled")).IsTrue();
                await Assert.That(groups[1].CurrentState.Name).IsEqualTo("HasContent");

                control.Content = null;
                control.IsEnabled = true;
                await Assert.That(await TestWindow.WaitUntil(() => groups[0].CurrentState.Name == "Normal")).IsTrue();
                finalContentState = groups[1].CurrentState.Name;
            });
        });

        await Assert.That(finalContentState).IsEqualTo("NoContent");
    }
}
