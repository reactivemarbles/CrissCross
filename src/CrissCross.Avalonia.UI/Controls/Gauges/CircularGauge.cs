// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A round dial gauge that shows a value with a pointer on a scale.</summary>
/// <remarks>
/// The control draws the scale ticks and labels on the template canvas named "PART_ScaleCanvas".
/// The scale is centred on the point (100, 100) of that canvas.
/// Angles are in degrees. Zero points to the right, and angles increase clockwise.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("CircularGauge: {Value}")]
public class CircularGauge : TemplatedControl
{
    /// <summary>Identifies the <see cref="Value"/> styled property.</summary>
    public static readonly StyledProperty<double> ValueProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(Value),
        0.0);

    /// <summary>Identifies the <see cref="MinValue"/> styled property.</summary>
    public static readonly StyledProperty<double> MinValueProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(MinValue),
        0.0);

    /// <summary>Identifies the <see cref="MaxValue"/> styled property.</summary>
    public static readonly StyledProperty<double> MaxValueProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(MaxValue),
        100.0);

    /// <summary>Identifies the <see cref="Radius"/> styled property.</summary>
    public static readonly StyledProperty<double> RadiusProperty = AvaloniaProperty.Register<CircularGauge, double>(
        nameof(Radius),
        100.0);

    /// <summary>Identifies the <see cref="ScaleStartAngle"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleStartAngleProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleStartAngle), 120.0);

    /// <summary>Identifies the <see cref="ScaleSweepAngle"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleSweepAngleProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleSweepAngle), 300.0);

    /// <summary>Identifies the <see cref="MajorDivisionsCount"/> styled property.</summary>
    public static readonly StyledProperty<int> MajorDivisionsCountProperty = AvaloniaProperty.Register<
        CircularGauge,
        int
    >(nameof(MajorDivisionsCount), 10);

    /// <summary>Identifies the <see cref="MinorDivisionsCount"/> styled property.</summary>
    public static readonly StyledProperty<int> MinorDivisionsCountProperty = AvaloniaProperty.Register<
        CircularGauge,
        int
    >(nameof(MinorDivisionsCount), 5);

    /// <summary>Identifies the <see cref="PointerLength"/> styled property.</summary>
    public static readonly StyledProperty<double> PointerLengthProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(PointerLength), 70.0);

    /// <summary>Identifies the <see cref="PointerCapRadius"/> styled property.</summary>
    public static readonly StyledProperty<double> PointerCapRadiusProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(PointerCapRadius), 16.0);

    /// <summary>Identifies the <see cref="PointerColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> PointerColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(PointerColor), Brushes.Red);

    /// <summary>Identifies the <see cref="ScaleColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> ScaleColorProperty = AvaloniaProperty.Register<CircularGauge, IBrush>(
        nameof(ScaleColor),
        Brushes.White);

    /// <summary>Identifies the <see cref="OptimalRangeColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> OptimalRangeColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(OptimalRangeColor), Brushes.Transparent);

    /// <summary>Identifies the <see cref="BelowOptimalRangeColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> BelowOptimalRangeColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(BelowOptimalRangeColor), Brushes.Transparent);

    /// <summary>Identifies the <see cref="AboveOptimalRangeColor"/> styled property.</summary>
    public static readonly StyledProperty<IBrush> AboveOptimalRangeColorProperty = AvaloniaProperty.Register<
        CircularGauge,
        IBrush
    >(nameof(AboveOptimalRangeColor), Brushes.Transparent);

    /// <summary>Identifies the <see cref="OptimalRangeStartValue"/> styled property.</summary>
    public static readonly StyledProperty<double> OptimalRangeStartValueProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(OptimalRangeStartValue), 20.0);

    /// <summary>Identifies the <see cref="OptimalRangeEndValue"/> styled property.</summary>
    public static readonly StyledProperty<double> OptimalRangeEndValueProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(OptimalRangeEndValue), 80.0);

    /// <summary>Identifies the <see cref="DialText"/> styled property.</summary>
    public static readonly StyledProperty<string> DialTextProperty = AvaloniaProperty.Register<CircularGauge, string>(
        nameof(DialText),
        "Gauge");

    /// <summary>Identifies the <see cref="Unit"/> styled property.</summary>
    public static readonly StyledProperty<string> UnitProperty = AvaloniaProperty.Register<CircularGauge, string>(
        nameof(Unit),
        string.Empty);

    /// <summary>Identifies the <see cref="ShowValue"/> styled property.</summary>
    public static readonly StyledProperty<bool> ShowValueProperty = AvaloniaProperty.Register<CircularGauge, bool>(
        nameof(ShowValue),
        true);

    /// <summary>Identifies the <see cref="Decimals"/> styled property.</summary>
    public static readonly StyledProperty<int> DecimalsProperty = AvaloniaProperty.Register<CircularGauge, int>(
        nameof(Decimals),
        0);

    /// <summary>Identifies the <see cref="PointerAngle"/> styled property.</summary>
    public static readonly StyledProperty<double> PointerAngleProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(PointerAngle), 120.0);

    /// <summary>Identifies the <see cref="ScaleRadius"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleRadiusProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleRadius), 75.0);

    /// <summary>Identifies the <see cref="ScaleLabelRadius"/> styled property.</summary>
    public static readonly StyledProperty<double> ScaleLabelRadiusProperty = AvaloniaProperty.Register<
        CircularGauge,
        double
    >(nameof(ScaleLabelRadius), 60.0);

    /// <summary>The template canvas that holds the scale. It is null until the template provides it.</summary>
    private Canvas? _scaleCanvas;

    /// <summary>
    /// Initializes static members of the <see cref="CircularGauge"/> class.
    /// It registers handlers that update the pointer and redraw the scale when properties change.
    /// </summary>
    static CircularGauge()
    {
        _ = ValueProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.UpdatePointerAngle());
        _ = MinValueProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = MaxValueProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = MajorDivisionsCountProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = MinorDivisionsCountProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleStartAngleProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleSweepAngleProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleRadiusProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleLabelRadiusProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
        _ = ScaleColorProperty.Changed.AddClassHandler<CircularGauge>(static (x, _) => x.RedrawScale());
    }

    /// <summary>
    /// Gets or sets the current value shown by the gauge. The default is 0.
    /// The pointer stays between <see cref="MinValue"/> and <see cref="MaxValue"/>, even if this value is outside them.
    /// The minimum must not be greater than the maximum, or the pointer update fails with an <see cref="ArgumentException"/>.
    /// </summary>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the lowest value on the gauge scale. The default is 0. Changing it redraws the scale.</summary>
    public double MinValue
    {
        get => GetValue(MinValueProperty);
        set => SetValue(MinValueProperty, value);
    }

    /// <summary>Gets or sets the highest value on the gauge scale. The default is 100. Changing it redraws the scale.</summary>
    public double MaxValue
    {
        get => GetValue(MaxValueProperty);
        set => SetValue(MaxValueProperty, value);
    }

    /// <summary>Gets or sets the radius of the gauge. The default is 100. The scale drawing code uses <see cref="ScaleRadius"/>, not this value.</summary>
    public double Radius
    {
        get => GetValue(RadiusProperty);
        set => SetValue(RadiusProperty, value);
    }

    /// <summary>Gets or sets the angle where the scale starts, in degrees clockwise from the right. The default is 120.</summary>
    public double ScaleStartAngle
    {
        get => GetValue(ScaleStartAngleProperty);
        set => SetValue(ScaleStartAngleProperty, value);
    }

    /// <summary>Gets or sets the sweep angle, which is how far the scale extends from its start angle, in degrees. The default is 300.</summary>
    public double ScaleSweepAngle
    {
        get => GetValue(ScaleSweepAngleProperty);
        set => SetValue(ScaleSweepAngleProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of major divisions on the scale. Use 1 or more. The default is 10.
    /// The scale has one more major tick than this number, and each major tick has a label.
    /// </summary>
    public int MajorDivisionsCount
    {
        get => GetValue(MajorDivisionsCountProperty);
        set => SetValue(MajorDivisionsCountProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of minor divisions inside each major division. The default is 5.
    /// The control draws one fewer minor tick than this number between two major ticks.
    /// </summary>
    public int MinorDivisionsCount
    {
        get => GetValue(MinorDivisionsCountProperty);
        set => SetValue(MinorDivisionsCountProperty, value);
    }

    /// <summary>Gets or sets the length of the pointer, in device-independent pixels. The default is 70.</summary>
    public double PointerLength
    {
        get => GetValue(PointerLengthProperty);
        set => SetValue(PointerLengthProperty, value);
    }

    /// <summary>Gets or sets the radius of the pointer cap, which is the circle at the pivot of the pointer. The default is 16.</summary>
    public double PointerCapRadius
    {
        get => GetValue(PointerCapRadiusProperty);
        set => SetValue(PointerCapRadiusProperty, value);
    }

    /// <summary>Gets or sets the brush for the pointer. The default is red.</summary>
    public IBrush PointerColor
    {
        get => GetValue(PointerColorProperty);
        set => SetValue(PointerColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the scale ticks and labels. The default is white. Changing it redraws the scale.</summary>
    public IBrush ScaleColor
    {
        get => GetValue(ScaleColorProperty);
        set => SetValue(ScaleColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the optimal range, which is the band of preferred values. The default is transparent.</summary>
    public IBrush OptimalRangeColor
    {
        get => GetValue(OptimalRangeColorProperty);
        set => SetValue(OptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the part of the scale below the optimal range. The default is transparent.</summary>
    public IBrush BelowOptimalRangeColor
    {
        get => GetValue(BelowOptimalRangeColorProperty);
        set => SetValue(BelowOptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the brush for the part of the scale above the optimal range. The default is transparent.</summary>
    public IBrush AboveOptimalRangeColor
    {
        get => GetValue(AboveOptimalRangeColorProperty);
        set => SetValue(AboveOptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the scale value where the optimal range starts. The default is 20.</summary>
    public double OptimalRangeStartValue
    {
        get => GetValue(OptimalRangeStartValueProperty);
        set => SetValue(OptimalRangeStartValueProperty, value);
    }

    /// <summary>Gets or sets the scale value where the optimal range ends. The default is 80.</summary>
    public double OptimalRangeEndValue
    {
        get => GetValue(OptimalRangeEndValueProperty);
        set => SetValue(OptimalRangeEndValueProperty, value);
    }

    /// <summary>Gets or sets the text shown on the dial. The default is "Gauge".</summary>
    public string DialText
    {
        get => GetValue(DialTextProperty);
        set => SetValue(DialTextProperty, value);
    }

    /// <summary>Gets or sets the text that names the unit of the value. The default is an empty string.</summary>
    public string Unit
    {
        get => GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the gauge shows the value. The default is true.</summary>
    public bool ShowValue
    {
        get => GetValue(ShowValueProperty);
        set => SetValue(ShowValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of decimal places in the scale labels. The default is 0.
    /// Changing it alone does not redraw the scale.
    /// </summary>
    public int Decimals
    {
        get => GetValue(DecimalsProperty);
        set => SetValue(DecimalsProperty, value);
    }

    /// <summary>
    /// Gets or sets the angle of the pointer, in degrees clockwise from the right. The default is 120.
    /// The control calculates it from <see cref="Value"/> and overwrites any value you set when it next updates.
    /// </summary>
    public double PointerAngle
    {
        get => GetValue(PointerAngleProperty);
        set => SetValue(PointerAngleProperty, value);
    }

    /// <summary>Gets or sets the distance from the centre to the outer end of the scale ticks. The default is 75.</summary>
    public double ScaleRadius
    {
        get => GetValue(ScaleRadiusProperty);
        set => SetValue(ScaleRadiusProperty, value);
    }

    /// <summary>Gets or sets the distance from the centre at which the scale labels are placed. The default is 60.</summary>
    public double ScaleLabelRadius
    {
        get => GetValue(ScaleLabelRadiusProperty);
        set => SetValue(ScaleLabelRadiusProperty, value);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        _scaleCanvas = e.NameScope.Find<Canvas>("PART_ScaleCanvas");

        DrawScale();
        UpdatePointerAngle();
    }

    /// <summary>Calculates <see cref="PointerAngle"/> from the value. It does nothing if the scale range is zero.</summary>
    private void UpdatePointerAngle()
    {
        var clampedValue = Math.Clamp(Value, MinValue, MaxValue);
        var range = MaxValue - MinValue;
        if (range <= 0)
        {
            return;
        }

        PointerAngle = ScaleStartAngle + (((clampedValue - MinValue) / range) * ScaleSweepAngle);
    }

    /// <summary>Draws the scale again and then updates the pointer.</summary>
    private void RedrawScale()
    {
        DrawScale();
        UpdatePointerAngle();
    }

    /// <summary>Clears the scale canvas and draws the ticks and labels. It does nothing if there is no canvas.</summary>
    private void DrawScale()
    {
        const double canvasCenterX = 100.0;
        const double canvasCenterY = 100.0;
        const double degreesInHalfCircle = 180.0;
        const double minorTickStrokeThickness = 1.0;
        const double majorTickLength = 10.0;
        const double minorTickLength = 5.0;

        if (_scaleCanvas is null)
        {
            return;
        }

        _scaleCanvas.Children.Clear();

        var majorTickUnitAngle = ScaleSweepAngle / MajorDivisionsCount;
        var majorTicksUnitValue = (MaxValue - MinValue) / MajorDivisionsCount;

        // Draw major and minor ticks
        for (var i = 0; i <= MajorDivisionsCount; i++)
        {
            var angle = ScaleStartAngle + (i * majorTickUnitAngle);
            DrawMajorTickAndLabel(angle * Math.PI / degreesInHalfCircle, MinValue + (i * majorTicksUnitValue), canvasCenterX, canvasCenterY, majorTickLength);

            // Minor ticks (except after last major tick)
            if (i < MajorDivisionsCount)
            {
                DrawMinorTicks(
                    angle,
                    majorTickUnitAngle,
                    canvasCenterX,
                    canvasCenterY,
                    degreesInHalfCircle,
                    minorTickLength,
                    minorTickStrokeThickness);
            }
        }
    }

    /// <summary>Draws a major tick and its scale label.</summary>
    /// <param name="angleRadian">The tick angle in radians.</param>
    /// <param name="labelValue">The scale value displayed for the tick.</param>
    /// <param name="canvasCenterX">The horizontal canvas center.</param>
    /// <param name="canvasCenterY">The vertical canvas center.</param>
    /// <param name="majorTickLength">The major tick length.</param>
    private void DrawMajorTickAndLabel(
        double angleRadian,
        double labelValue,
        double canvasCenterX,
        double canvasCenterY,
        double majorTickLength)
    {
        const double majorTickStrokeThickness = 2.0;
        const double labelFontSize = 10.0;
        const double labelHorizontalOffset = 12.0;
        const double labelVerticalOffset = 6.0;
        var angleCosine = Math.Cos(angleRadian);
        var angleSine = Math.Sin(angleRadian);
        var majorTick = new Line
        {
            StartPoint = new(
                canvasCenterX + (ScaleRadius * angleCosine),
                canvasCenterY + (ScaleRadius * angleSine)),
            EndPoint = new(
                canvasCenterX + ((ScaleRadius - majorTickLength) * angleCosine),
                canvasCenterY + ((ScaleRadius - majorTickLength) * angleSine)),
            Stroke = ScaleColor,
            StrokeThickness = majorTickStrokeThickness,
        };
        _scaleCanvas!.Children.Add(majorTick);

        var label = new TextBlock { Text = labelValue.ToString($"F{Decimals}"), FontSize = labelFontSize, Foreground = ScaleColor, TextAlignment = TextAlignment.Center, };
        Canvas.SetLeft(label, canvasCenterX + (ScaleLabelRadius * angleCosine) - labelHorizontalOffset);
        Canvas.SetTop(label, canvasCenterY + (ScaleLabelRadius * angleSine) - labelVerticalOffset);
        _scaleCanvas.Children.Add(label);
    }

    /// <summary>Draws the minor tick marks following a major tick.</summary>
    /// <param name="angle">The major tick angle.</param>
    /// <param name="majorTickUnitAngle">The angle between major ticks.</param>
    /// <param name="canvasCenterX">The horizontal canvas center.</param>
    /// <param name="canvasCenterY">The vertical canvas center.</param>
    /// <param name="degreesInHalfCircle">The number of degrees in a half circle.</param>
    /// <param name="minorTickLength">The minor tick length.</param>
    /// <param name="minorTickStrokeThickness">The minor tick stroke thickness.</param>
    private void DrawMinorTicks(
        double angle,
        double majorTickUnitAngle,
        double canvasCenterX,
        double canvasCenterY,
        double degreesInHalfCircle,
        double minorTickLength,
        double minorTickStrokeThickness)
    {
        var minorTickUnitAngle = majorTickUnitAngle / MinorDivisionsCount;
        for (var index = 1; index < MinorDivisionsCount; index++)
        {
            var minorAngleRadian = (angle + (index * minorTickUnitAngle)) * Math.PI / degreesInHalfCircle;
            var minorStartX = canvasCenterX + (ScaleRadius * Math.Cos(minorAngleRadian));
            var minorStartY = canvasCenterY + (ScaleRadius * Math.Sin(minorAngleRadian));
            var minorEndX = canvasCenterX + ((ScaleRadius - minorTickLength) * Math.Cos(minorAngleRadian));
            var minorEndY = canvasCenterY + ((ScaleRadius - minorTickLength) * Math.Sin(minorAngleRadian));
            var minorTick = new Line { StartPoint = new(minorStartX, minorStartY), EndPoint = new(minorEndX, minorEndY), Stroke = ScaleColor, StrokeThickness = minorTickStrokeThickness, };
            _scaleCanvas!.Children.Add(minorTick);
        }
    }
}
