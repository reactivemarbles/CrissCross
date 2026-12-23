// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using CsCheck;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks ratings stay in range, follow the pointer and fill the right stars.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RatingControlPropertyTests
{
    /// <summary>The name of the panel that holds the stars.</summary>
    private const string StarsPanel = "PART_StarsPanel";

    /// <summary>The largest number of stars tried.</summary>
    private const int MostStars = 12;

    /// <summary>The number of steps in one star.</summary>
    private const int StepsPerStar = 2;

    /// <summary>Checks the rating is the first allowed step at or after the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerPosition_RoundsUpToTheNextStep() =>
        await Assert.That(static () => Gen.Select(Gen.Double[0, MostStars], Gen.Double[1, MostStars], Gen.Bool).Sample(static (stars, width, halves) =>
        {
            var position = stars * width;
            var step = halves ? 1D / StepsPerStar : 1;
            var expected = 0D;
            while (expected < position / width)
            {
                expected += step;
            }

            return Exactly.Same(RatingControl.GetRating(position, width, halves), expected);
        })).ThrowsNothing();

    /// <summary>Checks a rating set in any way is kept in range, and comes back when the range allows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rating_StaysInRange()
    {
        const int requested = 8;
        var control = new RatingControl();
        _ = control.SetValue(RatingControl.ValueProperty, requested);
        await Assert.That(control.Value).IsEqualTo(control.MaxRating);

        control.MaxRating = MostStars;
        await Assert.That(control.Value).IsEqualTo(requested);

        control.MaxRating = -1;
        await Assert.That(control.Value).IsEqualTo(0);

        control.MaxRating = MostStars;
        control.Value = double.NaN;
        await Assert.That(control.Value).IsEqualTo(0);
    }

    /// <summary>Checks clicking and dragging sets the rating, unless the control is read-only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dragging_SetsTheRating()
    {
        const double clicked = 2.5;
        const double insideThirdStar = 2.4;
        const double insideFifthStar = 4.4;
        var control = new RatingControl();
        using var host = new ControlHost(control);
        var stars = host.Find<StackPanel>(StarsPanel);
        var width = control.StarSize + control.StarSpacing;
        var third = host.GetPosition(stars, insideThirdStar * width, 1);
        var fifth = host.GetPosition(stars, insideFifthStar * width, 1);

        host.Window.MouseMove(fifth);
        await Assert.That(control.Value).IsEqualTo(0);
        host.Window.MouseDown(third, MouseButton.Left);
        await Assert.That(control.Value).IsEqualTo(clicked);
        control.HalfStarEnabled = false;
        host.Window.MouseMove(fifth, RawInputModifiers.LeftMouseButton);
        await Assert.That(control.Value).IsEqualTo(control.MaxRating);
        host.Window.MouseUp(fifth, MouseButton.Left);

        control.IsReadOnly = true;
        host.Window.MouseDown(third, MouseButton.Left);
        host.Window.MouseMove(third, RawInputModifiers.LeftMouseButton);
        await Assert.That(control.Value).IsEqualTo(control.MaxRating);
    }

    /// <summary>Checks a new rating changes the fill without creating the stars again, and a new size creates them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewRating_OnlyChangesTheFill()
    {
        const double rating = 1.5;
        const double size = 40;
        const int emptyStar = 2;
        var control = new RatingControl { FilledBrush = Brushes.Red, UnfilledBrush = Brushes.Blue };
        using var host = new ControlHost(control);
        var stars = host.Find<StackPanel>(StarsPanel);
        var before = stars.Children[0];

        control.Value = rating;

        await Assert.That(stars.Children[0]).IsSameReferenceAs(before);
        await Assert.That(GetFilled(stars, 0).Clip).IsNull();
        await Assert.That(GetFilled(stars, 1).Clip!.Bounds.Width).IsEqualTo(control.StarSize / StepsPerStar);
        await Assert.That(GetFilled(stars, emptyStar).IsVisible).IsFalse();

        control.StarSize = size;
        control.StarSpacing = 0;
        await Assert.That(stars.Children[0].Width).IsEqualTo(size);
        await Assert.That(stars.Children.Count).IsEqualTo(control.MaxRating);
    }

    /// <summary>Gets the filled part of a star.</summary>
    /// <param name="stars">The panel that holds the stars.</param>
    /// <param name="index">The star's position.</param>
    /// <returns>The filled part.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Control GetFilled(StackPanel stars, int index) => ((Grid)stars.Children[index]).Children[^1];
}
