// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using Path = Microsoft.UI.Xaml.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws the scale and the ranges of the gauge.</summary>
public sealed partial class CircularGauge
{
    /// <summary>The gradient position of the range light's highlight.</summary>
    private const double RangeGradientStartOffset = 0.2;

    /// <summary>The gradient position where the color reaches the full range color.</summary>
    private const double RangeGradientMiddleOffset = 0.5;

    /// <summary>The gradient position that holds the full range color toward the end.</summary>
    private const double RangeGradientEndOffset = 0.8;

    /// <summary>The midpoint on each axis for centered render transforms.</summary>
    private const double CenterOrigin = 0.5;

    /// <summary>The uniform opacity used for all range paths.</summary>
    private const double RangeSegmentOpacity = 0.65;

    /// <summary>The stroke width used to outline a range segment.</summary>
    private const double RangeSegmentStrokeThickness = 0.25;

    /// <summary>The layer for range paths beneath the pointer.</summary>
    private const int RangeSegmentZIndex = 150;

    /// <summary>The drawn ticks and labels.</summary>
    private readonly List<UIElement> _scaleElements = [];

    /// <summary>The drawn range segments.</summary>
    private readonly List<UIElement> _rangeElements = [];

    /// <summary>Replaces the scale ticks and labels using the current dial settings.</summary>
    public void RefreshDialRange()
    {
        RemoveElements(_scaleElements);
        DrawScale();
    }

    /// <summary>Replaces the three range segments using the current limits and colors.</summary>
    public void RefreshRangeIndicator()
    {
        RemoveElements(_rangeElements);
        DrawRangeIndicator();
    }

    /// <summary>Checks whether a brush draws nothing.</summary>
    /// <param name="brush">The brush, or null for none.</param>
    /// <returns>True for no brush and for a fully transparent color.</returns>
    private static bool IsTransparent(Brush? brush) => brush is null or SolidColorBrush { Color.A: 0 };

    /// <summary>Creates the diagonal fill for the range indicator light.</summary>
    /// <param name="rangeBrush">The brush of the active range. Only a solid brush gives the light a color.</param>
    /// <returns>A gradient with a light gray highlight, or a transparent gradient for a transparent brush.</returns>
    private static LinearGradientBrush CreateLightBrush(Brush? rangeBrush)
    {
        var color = rangeBrush is SolidColorBrush solid ? solid.Color : Colors.Transparent;
        var gradient = new LinearGradientBrush { StartPoint = new(0, 0), EndPoint = new(1, 1) };
        gradient.GradientStops.Add(
            new() { Offset = RangeGradientStartOffset, Color = color.A == 0 ? Colors.Transparent : Colors.LightGray });
        gradient.GradientStops.Add(new() { Offset = RangeGradientMiddleOffset, Color = color });
        gradient.GradientStops.Add(new() { Offset = RangeGradientEndOffset, Color = color });
        return gradient;
    }

    /// <summary>Creates an arc between two points on the same circle.</summary>
    /// <param name="center">The position of the dial center.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="angle">The angle of the end point. The arc covers no more than half the circle.</param>
    /// <param name="direction">The direction in which to draw.</param>
    /// <returns>The arc.</returns>
    private static ArcSegment CreateArc(double center, double radius, double angle, SweepDirection direction) =>
        new() { Point = GetPoint(center, radius, angle), Size = new(radius, radius), SweepDirection = direction };

    /// <summary>Finds a point on the dial.</summary>
    /// <param name="center">The position of the dial center.</param>
    /// <param name="radius">The distance from the center.</param>
    /// <param name="angle">The angle in degrees, clockwise from the right.</param>
    /// <returns>The point.</returns>
    private static Point GetPoint(double center, double radius, double angle)
    {
        var (x, y) = GaugeGeometry.GetPoint(center, radius, angle);
        return new(x, y);
    }

    /// <summary>Creates the move from the dial center to a place on the scale.</summary>
    /// <param name="radius">The distance from the dial center.</param>
    /// <param name="angle">The angle of the place.</param>
    /// <returns>The move.</returns>
    private static TranslateTransform CreateScaleTranslation(double radius, double angle)
    {
        var (x, y) = GaugeGeometry.GetPoint(0, radius, angle);
        return new() { X = x, Y = y };
    }

    /// <summary>Takes drawn elements off the dial.</summary>
    /// <param name="elements">The elements. The list is empty afterwards.</param>
    private void RemoveElements(List<UIElement> elements)
    {
        foreach (var element in elements)
        {
            _ = _rootGrid?.Children.Remove(element);
        }

        elements.Clear();
    }

    /// <summary>Puts an element on the dial and remembers it for the next redraw.</summary>
    /// <param name="element">The element.</param>
    /// <param name="elements">The list that remembers it.</param>
    private void AddElement(UIElement element, List<UIElement> elements)
    {
        elements.Add(element);
        _rootGrid?.Children.Add(element);
    }

    /// <summary>Draws the range arcs below, within and above the optimal range.</summary>
    private void DrawRangeIndicator()
    {
        if (_rootGrid is null)
        {
            return;
        }

        var optimal = GaugeGeometry.GetOptimalRange(MinValue, MaxValue, OptimalRangeStartValue, OptimalRangeEndValue);
        var start = ScaleStartAngle;
        var optimalStart = start + GetSweepOffset(optimal.Start);
        var optimalEnd = start + GetSweepOffset(optimal.End);
        DrawSegment(start, optimalStart, BelowOptimalRangeColor);
        DrawSegment(optimalStart, optimalEnd, OptimalRangeColor);
        DrawSegment(optimalEnd, start + ScaleSweepAngle, AboveOptimalRangeColor);
    }

    /// <summary>Draws a closed range segment between two concentric arcs.</summary>
    /// <param name="startAngle">The angle at which the segment starts.</param>
    /// <param name="endAngle">The angle at which the segment ends.</param>
    /// <param name="brush">The fill. A transparent fill draws nothing.</param>
    private void DrawSegment(double startAngle, double endAngle, Brush? brush)
    {
        var inner = RangeIndicatorRadius;
        var outer = inner + RangeIndicatorThickness;
        if (IsTransparent(brush) || endAngle <= startAngle || inner < 0 || outer <= inner)
        {
            return;
        }

        // Two arcs for each side keep every arc within half a turn, where the shorter way is always the right one.
        var middle = GaugeGeometry.GetMiddle(startAngle, endAngle);
        var figure = new PathFigure { IsClosed = true, StartPoint = GetPoint(Radius, outer, startAngle) };
        figure.Segments.Add(new LineSegment { Point = GetPoint(Radius, inner, startAngle) });
        figure.Segments.Add(CreateArc(Radius, inner, middle, SweepDirection.Clockwise));
        figure.Segments.Add(CreateArc(Radius, inner, endAngle, SweepDirection.Clockwise));
        figure.Segments.Add(new LineSegment { Point = GetPoint(Radius, outer, endAngle) });
        figure.Segments.Add(CreateArc(Radius, outer, middle, SweepDirection.Counterclockwise));
        figure.Segments.Add(CreateArc(Radius, outer, startAngle, SweepDirection.Counterclockwise));
        var geometry = new PathGeometry();
        geometry.Figures.Add(figure);

        var segment = new Path
        {
            Data = geometry,
            Fill = brush,
            Stroke = new SolidColorBrush(Colors.White),
            StrokeLineJoin = PenLineJoin.Round,
            StrokeThickness = RangeSegmentStrokeThickness,
            Opacity = RangeSegmentOpacity,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        Canvas.SetZIndex(segment, RangeSegmentZIndex);
        AddElement(segment, _rangeElements);
    }

    /// <summary>Draws the major ticks, labels and minor ticks around the dial.</summary>
    private void DrawScale()
    {
        var majorDivisions = GaugeGeometry.GetDivisionCount(MajorDivisionsCount);
        if (_rootGrid is null || majorDivisions <= 0)
        {
            return;
        }

        var foreground = ScaleForeground ?? Foreground;
        var minorDivisions = GaugeGeometry.GetDivisionCount(MinorDivisionsCount);
        var majorAngle = ScaleSweepAngle / majorDivisions;
        for (var major = 0; major <= GaugeGeometry.CountTicks(majorDivisions); major++)
        {
            var angle = ScaleStartAngle + (major * majorAngle);
            DrawTick(angle, MajorTickSize, foreground);
            DrawLabel(
                angle,
                GaugeGeometry.GetTickValue(major, majorDivisions, MinValue, MaxValue, ScaleValuePrecision),
                foreground);
            var minorTicks = GaugeGeometry.CountMinorTicks(major, majorDivisions, minorDivisions);
            for (var minor = 1; minor <= minorTicks; minor++)
            {
                DrawTick(angle + (minor * majorAngle / minorDivisions), MinorTickSize, foreground);
            }
        }
    }

    /// <summary>Draws a tick that points at the dial center.</summary>
    /// <param name="angle">The angle of the tick.</param>
    /// <param name="size">The length along the radius, and the thickness.</param>
    /// <param name="brush">The fill of the tick.</param>
    private void DrawTick(double angle, Size size, Brush brush)
    {
        var transform = new TransformGroup();
        transform.Children.Add(new RotateTransform { Angle = angle });
        transform.Children.Add(CreateScaleTranslation(ScaleRadius, angle));
        AddElement(
            new Rectangle
            {
                Width = size.Width,
                Height = size.Height,
                Fill = brush,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransformOrigin = new(CenterOrigin, CenterOrigin),
                RenderTransform = transform,
            },
            _scaleElements);
    }

    /// <summary>Draws the value of a major tick.</summary>
    /// <param name="angle">The angle of the tick.</param>
    /// <param name="value">The value.</param>
    /// <param name="brush">The color of the text.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void DrawLabel(double angle, double value, Brush brush) =>
        AddElement(
            new Microsoft.UI.Xaml.Controls.TextBlock
            {
                Text = value.ToString(CultureInfo.InvariantCulture),
                Width = ScaleLabelSize.Width,
                Height = ScaleLabelSize.Height,
                FontSize = ScaleLabelFontSize,
                Foreground = brush,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransform = CreateScaleTranslation(ScaleLabelRadius, angle),
            },
            _scaleElements);
}
