// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws an arc between two angles, with rounded stroke ends by default.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:Arc
///     EndAngle="359"
///     StartAngle="0"
///     Stroke="{ThemeResource SystemAccentColorSecondaryBrush}"
///     StrokeThickness="2"
///     Visibility="Visible" /&gt;
/// </code>
/// </example>
public partial class Arc : Microsoft.UI.Xaml.Shapes.Path
{
    /// <summary>The curve of the current geometry.</summary>
    private readonly ArcSegment _segment = new();

    /// <summary>The start of the current geometry.</summary>
    private readonly PathFigure _figure = new() { IsClosed = false, IsFilled = false };

    /// <summary>Initializes a new instance of the <see cref="Arc"/> class.</summary>
    public Arc()
    {
        _figure.Segments.Add(_segment);
        PathGeometry geometry = new();
        geometry.Figures.Add(_figure);
        Data = geometry;

        StrokeStartLineCap = PenLineCap.Round;
        StrokeEndLineCap = PenLineCap.Round;
        SizeChanged += static (sender, _) => ((Arc)sender).UpdateGeometry();
        _ = RegisterPropertyChangedCallback(StrokeThicknessProperty, static (sender, _) => ((Arc)sender).UpdateGeometry());
        _ = RegisterPropertyChangedCallback(
            StrokeStartLineCapProperty,
            static (sender, _) => ((Arc)sender).StrokeEndLineCap = ((Arc)sender).StrokeStartLineCap);
    }

    /// <summary>Checks whether two angles are more than half a circle apart.</summary>
    /// <param name="startAngle">The first angle in degrees.</param>
    /// <param name="endAngle">The second angle in degrees.</param>
    /// <returns><see langword="true"/> when the larger arc connects the angles.</returns>
    internal static bool IsLarge(double startAngle, double endAngle) => Math.Abs(endAngle - startAngle) > DegreesInHalfCircle;

    /// <summary>Calculates a point on an ellipse. Zero degrees is the top.</summary>
    /// <param name="angle">The angle in degrees. A full turn is 360 degrees.</param>
    /// <param name="radii">The horizontal and vertical radius.</param>
    /// <param name="direction">The direction in which angles grow.</param>
    /// <returns>The point, measured from the top left corner of the ellipse.</returns>
    internal static (double X, double Y) GetPoint(double angle, (double Horizontal, double Vertical) radii, SweepDirection direction)
    {
        var degrees = direction == SweepDirection.Counterclockwise ? angle + DegreesInRightAngle : DegreesInRightAngle - angle;
        var radians = degrees % DegreesInFullCircle * (Math.PI / DegreesInHalfCircle);
        return (
            radii.Horizontal + (radii.Horizontal * Math.Cos(radians)),
            radii.Vertical - (radii.Vertical * Math.Sin(radians)));
    }

    /// <summary>Recalculates the sweep size and the drawing after an arc property changes.</summary>
    /// <param name="d">The object whose property changed. The callback ignores objects other than arcs.</param>
    /// <param name="e">The dependency property change data.</param>
    protected static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Arc control)
        {
            return;
        }

        control.IsLargeArc = IsLarge(control.StartAngle, control.EndAngle);
        control.UpdateGeometry();
    }

    /// <summary>Calculates a point on the arc using the current sweep direction and size.</summary>
    /// <param name="angle">The angle in degrees. A full turn is 360 degrees.</param>
    /// <returns>The local coordinates of the point before the stroke offset.</returns>
    protected Point PointAtAngle(double angle)
    {
        var radii = GetRadii();
        var (x, y) = GetPoint(angle, (radii.Width, radii.Height), SweepDirection);
        return new(x, y);
    }

    /// <summary>Asks for no space, so the arc fills the space that its parent assigns.</summary>
    /// <param name="availableSize">The available size.</param>
    /// <returns>An empty size.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        _ = base.MeasureOverride(availableSize);
        return default;
    }

    /// <summary>Fills the assigned space.</summary>
    /// <param name="finalSize">The size assigned by the parent layout.</param>
    /// <returns>The assigned size, unchanged.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        _ = base.ArrangeOverride(finalSize);
        return finalSize;
    }

    /// <summary>Gets the radii that keep the stroke inside the element.</summary>
    /// <returns>The horizontal and vertical radius.</returns>
    private Size GetRadii() => new(
        Math.Max(0D, (ActualWidth - StrokeThickness) / RadiusDivisor),
        Math.Max(0D, (ActualHeight - StrokeThickness) / RadiusDivisor));

    /// <summary>Moves the curve to the current angles and size.</summary>
    private void UpdateGeometry()
    {
        var offset = StrokeThickness / RadiusDivisor;
        var start = PointAtAngle(Math.Min(StartAngle, EndAngle));
        var end = PointAtAngle(Math.Max(StartAngle, EndAngle));
        _figure.StartPoint = new(start.X + offset, start.Y + offset);
        _segment.Point = new(end.X + offset, end.Y + offset);
        _segment.Size = GetRadii();
        _segment.IsLargeArc = IsLargeArc;
        _segment.SweepDirection = SweepDirection;
    }
}
