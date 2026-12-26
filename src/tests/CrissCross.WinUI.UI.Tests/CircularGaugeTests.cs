// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks reading changes through the gauge's shared property contract.</summary>
public sealed class CircularGaugeTests
{
    /// <summary>The last value on the test scale.</summary>
    private const double ScaleMaximum = 100D;

    /// <summary>The lower edge of the optimal interval.</summary>
    private const double OptimalStart = 25D;

    /// <summary>The upper edge of the optimal interval.</summary>
    private const double OptimalEnd = 75D;

    /// <summary>The expected labels on the test scale.</summary>
    private static readonly string[] ExpectedScaleLabels = ["0", "50", "100"];

    /// <summary>CLR and dependency-property updates both refresh the formatted reading.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReadingUpdatesRefreshTextThroughBothPropertyPaths()
    {
        const double InitialReading = 12.345;
        const double UpdatedReading = 7.25;
        string? valueText = null;
        await WinUiThread.Run(async () =>
        {
            const int DefaultDecimals = 2;
            var gauge = new CircularGauge();
            await Assert.That(gauge.Value).IsEqualTo(0D);
            await Assert.That(gauge.Decimals).IsEqualTo(DefaultDecimals);

            gauge.Value = InitialReading;
            await Assert.That(gauge.ValueText).IsEqualTo(InitialReading.ToString("F2", CultureInfo.CurrentCulture));

            gauge.Decimals = 1;
            await Assert.That(gauge.ValueText).IsEqualTo(InitialReading.ToString("F1", CultureInfo.CurrentCulture));

            gauge.SetValue(CircularGauge.ValueProperty, UpdatedReading);
            await Assert.That(gauge.Value).IsEqualTo(UpdatedReading);
            valueText = gauge.ValueText;
        });
        await Assert.That(valueText).IsEqualTo(UpdatedReading.ToString("F1", CultureInfo.CurrentCulture));
    }

    /// <summary>Changing scale settings replaces ticks and labels instead of accumulating them.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ScaleChangesReplaceTicksAndLabels()
    {
        const double MajorDivisions = 2D;
        const double MinorDivisions = 2D;
        const int ExpectedTicks = 5;
        const int ExpectedLabels = 3;
        var initialTicks = 0;
        var initialLabels = 0;
        var ticksAfterRedraw = 0;
        var labelsAfterRedraw = 0;
        var ticksAfterDisable = 0;
        var labelsAfterDisable = 0;
        List<string> labels = [];
        await WinUiThread.Run(async () =>
        {
            var gauge = new CircularGauge { MaxValue = ScaleMaximum, MajorDivisionsCount = MajorDivisions, MinorDivisionsCount = MinorDivisions };
            await TestWindow.Show(gauge, () =>
            {
                var root = TestWindow.Find<Grid>(gauge, "LayoutRoot")!;
                initialTicks = CountGaugeElements<Rectangle>(root);
                labels = GetScaleLabels(root);
                initialLabels = labels.Count;
                gauge.RefreshDialRange();
                ticksAfterRedraw = CountGaugeElements<Rectangle>(root);
                labelsAfterRedraw = CountGaugeElements<TextBlock>(root);
                gauge.MajorDivisionsCount = 0D;
                ticksAfterDisable = CountGaugeElements<Rectangle>(root);
                labelsAfterDisable = CountGaugeElements<TextBlock>(root);
            });
        });

        await Assert.That(initialTicks).IsEqualTo(ExpectedTicks);
        await Assert.That(initialLabels).IsEqualTo(ExpectedLabels);
        await Assert.That(labels).IsEquivalentTo(ExpectedScaleLabels);
        await Assert.That(ticksAfterRedraw).IsEqualTo(ExpectedTicks);
        await Assert.That(labelsAfterRedraw).IsEqualTo(ExpectedLabels);
        await Assert.That(ticksAfterDisable).IsEqualTo(0);
        await Assert.That(labelsAfterDisable).IsEqualTo(0);
    }

    /// <summary>Visible ranges are replaced when their colors and thickness change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task RangeChangesReplaceVisibleSegments()
    {
        const int ExpectedSegments = 3;
        const int RemainingSegments = 2;
        const int SegmentZIndex = 150;
        var initialSegments = 0;
        var redrawnSegments = 0;
        var remainingSegments = 0;
        var hiddenSegments = 0;
        await WinUiThread.Run(async () =>
        {
            var gauge = new CircularGauge
            {
                MaxValue = ScaleMaximum,
                OptimalRangeStartValue = OptimalStart,
                OptimalRangeEndValue = OptimalEnd,
                BelowOptimalRangeColor = new SolidColorBrush(Colors.Blue),
                OptimalRangeColor = new SolidColorBrush(Colors.Green),
                AboveOptimalRangeColor = new SolidColorBrush(Colors.Red),
            };
            await TestWindow.Show(gauge, () =>
            {
                var root = TestWindow.Find<Grid>(gauge, "LayoutRoot")!;
                initialSegments = CountGaugeElements<Microsoft.UI.Xaml.Shapes.Path>(root, static path => Canvas.GetZIndex(path) == SegmentZIndex);
                gauge.RefreshRangeIndicator();
                redrawnSegments = CountGaugeElements<Microsoft.UI.Xaml.Shapes.Path>(root, static path => Canvas.GetZIndex(path) == SegmentZIndex);
                gauge.BelowOptimalRangeColor = new SolidColorBrush(Colors.Transparent);
                remainingSegments = CountGaugeElements<Microsoft.UI.Xaml.Shapes.Path>(root, static path => Canvas.GetZIndex(path) == SegmentZIndex);
                gauge.RangeIndicatorThickness = 0D;
                hiddenSegments = CountGaugeElements<Microsoft.UI.Xaml.Shapes.Path>(root, static path => Canvas.GetZIndex(path) == SegmentZIndex);
            });
        });

        await Assert.That(initialSegments).IsEqualTo(ExpectedSegments);
        await Assert.That(redrawnSegments).IsEqualTo(ExpectedSegments);
        await Assert.That(remainingSegments).IsEqualTo(RemainingSegments);
        await Assert.That(hiddenSegments).IsEqualTo(0);
    }

    /// <summary>The pointer reaches the clamped reading and the light follows its range.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PointerAndLightFollowReadingAndScale()
    {
        const double Reading = 50D;
        const double AboveScale = 120D;
        const double PointerLength = 100D;
        const double ExpectedTranslation = 50D;
        const double ExpectedAngle = 420D;
        const double Tolerance = 0.01D;
        const int ColorStopIndex = 1;
        var arrived = false;
        var angle = 0D;
        var translation = 0D;
        var lightColor = Colors.Transparent;
        var initialLightColor = Colors.Transparent;
        await WinUiThread.Run(async () =>
        {
            var gauge = new CircularGauge
            {
                MaxValue = ScaleMaximum,
                OptimalRangeStartValue = OptimalStart,
                OptimalRangeEndValue = OptimalEnd,
                OptimalRangeColor = new SolidColorBrush(Colors.Green),
                AboveOptimalRangeColor = new SolidColorBrush(Colors.Red),
                ResetPointerOnStartUp = false,
                Value = Reading,
            };
            await TestWindow.Show(gauge, async () =>
            {
                var pointer = TestWindow.Find<Microsoft.UI.Xaml.Shapes.Path>(gauge, "Pointer")!;
                var transforms = (TransformGroup)pointer.RenderTransform;
                var rotation = (RotateTransform)transforms.Children[0];
                var offset = (TranslateTransform)transforms.Children[1];
                var light = TestWindow.Find<Ellipse>(gauge, "RangeIndicatorLight")!;
                initialLightColor = ((LinearGradientBrush)light.Fill).GradientStops[ColorStopIndex].Color;
                gauge.PointerLength = PointerLength;
                translation = offset.X;
                gauge.Value = AboveScale;
                arrived = await TestWindow.WaitUntil(() => light.Fill is LinearGradientBrush brush && brush.GradientStops[ColorStopIndex].Color == Colors.Red);
                angle = rotation.Angle;
                lightColor = ((LinearGradientBrush)light.Fill).GradientStops[ColorStopIndex].Color;
            });
        });

        await Assert.That(arrived).IsTrue();
        await Assert.That(initialLightColor).IsEqualTo(Colors.Green);
        await Assert.That(translation).IsEqualTo(ExpectedTranslation);
        await Assert.That(angle).IsEqualTo(ExpectedAngle).Within(Tolerance);
        await Assert.That(lightColor).IsEqualTo(Colors.Red);
    }

    /// <summary>A stalled reading shows an error and a new reading clears it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task DetectionShowsStalledReadingAndClearsAfterChange()
    {
        const double Reading = 10D;
        const double NextReading = 20D;
        const int TimeoutSeconds = 1;
        var showedError = false;
        var clearedError = false;
        await WinUiThread.Run(async () =>
        {
            var gauge = new CircularGauge { DetectionTimeOut = TimeoutSeconds, DetectValueOrError = true, Value = Reading };
            await TestWindow.Show(gauge, async () =>
            {
                showedError = await TestWindow.WaitUntil(() => gauge.ShowError == Visibility.Visible);
                gauge.Value = NextReading;
                clearedError = await TestWindow.WaitUntil(() => gauge.ShowError == Visibility.Collapsed);
                gauge.DetectValueOrError = false;
            });
        });

        await Assert.That(showedError).IsTrue();
        await Assert.That(clearedError).IsTrue();
    }

    /// <summary>Counts direct gauge children of the requested type.</summary>
    /// <typeparam name="T">The native element type.</typeparam>
    /// <param name="root">The gauge layout root.</param>
    /// <param name="matches">An optional requirement for the counted elements.</param>
    /// <returns>The number of matching children.</returns>
    private static int CountGaugeElements<T>(Grid root, Func<T, bool>? matches = null)
        where T : UIElement
    {
        var count = 0;
        foreach (var child in root.Children)
        {
            if (child is T element && (matches is null || matches(element)))
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Reads the labels in the generated gauge dial.</summary>
    /// <param name="root">The gauge layout root.</param>
    /// <returns>The rendered text labels.</returns>
    private static List<string> GetScaleLabels(Grid root)
    {
        List<string> labels = [];
        foreach (var element in root.Children)
        {
            if (element is TextBlock label)
            {
                labels.Add(label.Text);
            }
        }

        return labels;
    }
}
