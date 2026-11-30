// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Point = System.Windows.Point;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws an arc between two angles, with rounded stroke ends by default.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:Arc
///     EndAngle="359"
///     StartAngle="0"
///     Stroke="{ui:ThemeResource SystemAccentColorSecondaryBrush}"
///     StrokeThickness="2"
///     Visibility="Visible" /&gt;
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class Arc : System.Windows.Shapes.Shape
{
    /// <summary>Identifies the <see cref="StartAngle"/> dependency property.</summary>
    public static readonly DependencyProperty StartAngleProperty = DependencyProperty.Register(
        nameof(StartAngle),
        typeof(double),
        typeof(Arc),
        new(0.0D, PropertyChangedCallback));

    /// <summary>Identifies the <see cref="EndAngle"/> dependency property.</summary>
    public static readonly DependencyProperty EndAngleProperty = DependencyProperty.Register(
        nameof(EndAngle),
        typeof(double),
        typeof(Arc),
        new(0.0D, PropertyChangedCallback));

    /// <summary>Identifies the <see cref="SweepDirection"/> dependency property.</summary>
    public static readonly DependencyProperty SweepDirectionProperty = DependencyProperty.Register(
        nameof(SweepDirection),
        typeof(SweepDirection),
        typeof(Arc),
        new(SweepDirection.Clockwise, PropertyChangedCallback));

    /// <summary>The number of degrees in a full circle.</summary>
    private const double DegreesInFullCircle = 360D;

    /// <summary>The number of degrees in a half circle.</summary>
    private const double DegreesInHalfCircle = 180D;

    /// <summary>The number of degrees in a right angle.</summary>
    private const double DegreesInRightAngle = 90D;

    /// <summary>The divisor used to convert a diameter to a radius.</summary>
    private const double RadiusDivisor = 2D;

    /// <summary>The single layout child, created when the arc first needs it.</summary>
    private System.Windows.Controls.Viewbox? _rootLayout;

    /// <summary>Initializes static members of the <see cref="Arc"/> class.</summary>
    static Arc() =>
        StrokeStartLineCapProperty.OverrideMetadata(
            typeof(Arc),
            new FrameworkPropertyMetadata(PenLineCap.Round, PropertyChangedCallback));

    /// <summary>Gets or sets the arc's start angle in degrees. The default is zero.</summary>
    public double StartAngle
    {
        get => (double)GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    /// <summary>Gets or sets the arc's end angle in degrees. The default is zero.</summary>
    public double EndAngle
    {
        get => (double)GetValue(EndAngleProperty);
        set => SetValue(EndAngleProperty, value);
    }

    /// <summary>Gets or sets the direction of the arc. The default is clockwise.</summary>
    public SweepDirection SweepDirection
    {
        get => (SweepDirection)GetValue(SweepDirectionProperty);
        set => SetValue(SweepDirectionProperty, value);
    }

    /// <summary>Gets a value indicating whether the larger arc sweep is selected.</summary>
    /// <value><c>true</c> when the start and end angles differ by more than 180 degrees; otherwise, <c>false</c>.</value>
    public bool IsLargeArc { get; internal set; }

    /// <inheritdoc />
    protected override Geometry DefiningGeometry => DefinedGeometry();

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Recalculates the sweep size and schedules a redraw after an arc property changes.</summary>
    /// <param name="d">The object whose property changed. The callback ignores objects other than arcs.</param>
    /// <param name="e">The dependency property change data.</param>
    protected static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Arc control)
        {
            return;
        }

        control.IsLargeArc = Math.Abs(control.EndAngle - control.StartAngle) > DegreesInHalfCircle;
        control.InvalidateVisual();
    }

    /// <summary>Creates the arc geometry for the current angles, render size and stroke thickness.</summary>
    /// <returns>The open arc path, offset by half the stroke thickness.</returns>
    /// <remarks><see href="https://stackoverflow.com/a/36756365/13224348">Based on Mark Feldman's implementation.</see></remarks>
    protected Geometry DefinedGeometry()
    {
        var geometryStream = new StreamGeometry();
        var arcSize = new Size(
            Math.Max(0, (RenderSize.Width - StrokeThickness) / RadiusDivisor),
            Math.Max(0, (RenderSize.Height - StrokeThickness) / RadiusDivisor));

        using var context = geometryStream.Open();
        context.BeginFigure(PointAtAngle(Math.Min(StartAngle, EndAngle)), false, false);

        context.ArcTo(
            PointAtAngle(Math.Max(StartAngle, EndAngle)),
            arcSize,
            0,
            IsLargeArc,
            SweepDirection,
            true,
            false);

        geometryStream.Transform = new TranslateTransform(
            StrokeThickness / RadiusDivisor,
            StrokeThickness / RadiusDivisor);

        return geometryStream;
    }

    /// <summary>Calculates a point on the arc using the current sweep direction and render size.</summary>
    /// <param name="angle">The angle in degrees. A full turn is 360 degrees.</param>
    /// <returns>The local coordinates of the point before the stroke offset.</returns>
    /// <remarks><see href="https://stackoverflow.com/a/36756365/13224348">Based on Mark Feldman's implementation.</see></remarks>
    protected Point PointAtAngle(double angle)
    {
        if (SweepDirection == SweepDirection.Counterclockwise)
        {
            angle += DegreesInRightAngle;
            angle %= DegreesInFullCircle;
            if (angle < 0)
            {
                angle += DegreesInFullCircle;
            }

            var radAngle = angle * (Math.PI / DegreesInHalfCircle);
            var horizontalRadius = (RenderSize.Width - StrokeThickness) / RadiusDivisor;
            var verticalRadius = (RenderSize.Height - StrokeThickness) / RadiusDivisor;

            return new(
                horizontalRadius + (horizontalRadius * Math.Cos(radAngle)),
                verticalRadius - (verticalRadius * Math.Sin(radAngle)));
        }

        angle -= DegreesInRightAngle;
        angle %= DegreesInFullCircle;
        if (angle < 0)
        {
            angle += DegreesInFullCircle;
        }

        var clockwiseRadAngle = angle * (Math.PI / DegreesInHalfCircle);
        var clockwiseHorizontalRadius = (RenderSize.Width - StrokeThickness) / RadiusDivisor;
        var clockwiseVerticalRadius = (RenderSize.Height - StrokeThickness) / RadiusDivisor;

        return new(
            clockwiseHorizontalRadius + (clockwiseHorizontalRadius * Math.Cos(-clockwiseRadAngle)),
            clockwiseVerticalRadius - (clockwiseVerticalRadius * Math.Sin(-clockwiseRadAngle)));
    }

    /// <summary>Returns the arc's single layout child and creates it if needed.</summary>
    /// <param name="index">The child index. Use zero.</param>
    /// <returns>The arc's layout child.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is not zero.</exception>
    protected override Visual? GetVisualChild(int index)
    {
        if (index != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Arc should have only 1 child");
        }

        EnsureRootLayout();

        return _rootLayout;
    }

    /// <summary>Measures the layout child within the space the parent offers.</summary>
    /// <param name="constraint">The available size. An infinite dimension does not constrain that axis.</param>
    /// <returns>The size requested by the layout child.</returns>
    protected override Size MeasureOverride(Size constraint)
    {
        EnsureRootLayout();

        _rootLayout!.Measure(constraint);
        return _rootLayout.DesiredSize;
    }

    /// <summary>Arranges the layout child at the origin using the final size.</summary>
    /// <param name="finalSize">The size assigned by the parent layout.</param>
    /// <returns>The assigned size, unchanged.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        EnsureRootLayout();

        _rootLayout!.Arrange(new(default, finalSize));
        return finalSize;
    }

    /// <summary>Draws the arc with the configured stroke after the base shape renders.</summary>
    /// <param name="drawingContext">The context that receives the drawing commands.</param>
    /// <exception cref="ArgumentNullException"><paramref name="drawingContext"/> is <see langword="null"/>.</exception>
    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        ThrowHelper.ThrowIfNull(drawingContext, nameof(drawingContext));

        Pen pen = new(Stroke, StrokeThickness) { StartLineCap = StrokeStartLineCap, EndLineCap = StrokeStartLineCap };

        drawingContext.DrawGeometry(Stroke, pen, DefinedGeometry());
    }

    /// <summary>Creates the layout child once and enables device-pixel snapping on it.</summary>
    private void EnsureRootLayout()
    {
        if (_rootLayout is not null)
        {
            return;
        }

        _rootLayout = new System.Windows.Controls.Viewbox { SnapsToDevicePixels = true };
        AddVisualChild(_rootLayout);
    }
}
