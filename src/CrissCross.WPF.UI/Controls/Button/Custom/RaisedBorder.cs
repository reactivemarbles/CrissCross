// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws two rounded outlines around content to give the border a raised appearance.</summary>
/// <seealso cref="System.Windows.Controls.ContentControl" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class RaisedBorder : ContentControl
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(RaisedBorder),
        new(new CornerRadius(10.0)));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(RaisedBorder),
        new(new CornerRadius(20.0)));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = DependencyProperty.Register(
        nameof(GlareBrush),
        typeof(Brush),
        typeof(RaisedBorder),
        new(null));

    /// <summary>Property for <see cref="GlareOpacityMask"/>.</summary>
    public static readonly DependencyProperty GlareOpacityMaskProperty = DependencyProperty.Register(
        nameof(GlareOpacityMask),
        typeof(Brush),
        typeof(RaisedBorder),
        new(null));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(RaisedBorder),
        new(null));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = DependencyProperty.Register(
        nameof(MinorBorderThickness1),
        typeof(Thickness),
        typeof(RaisedBorder),
        new(new Thickness(0.0)));

    /// <summary>The pen thickness used to draw raised border outlines.</summary>
    private const double BorderPenThickness = 0.5D;

    /// <summary>Initializes a new instance of the <see cref="RaisedBorder"/> class.</summary>
    public RaisedBorder()
    {
        CreateControlTemplate();
        ClipToBounds = true;
    }

    /// <summary>Gets or sets the corner radii of the outer outline.</summary>
    /// <value>The radii in device-independent pixels. Each corner defaults to 10.</value>
    public CornerRadius CornerRadius1
    {
        get => (CornerRadius)GetValue(CornerRadius1Property);
        set => SetValue(CornerRadius1Property, value);
    }

    /// <summary>Gets or sets the corner radii of the inner outline and content clip.</summary>
    /// <value>The radii in device-independent pixels. Each corner defaults to 20.</value>
    public CornerRadius CornerRadius2
    {
        get => (CornerRadius)GetValue(CornerRadius2Property);
        set => SetValue(CornerRadius2Property, value);
    }

    /// <summary>Gets or sets the brush drawn over the content to create a highlight.</summary>
    /// <value>The highlight brush, or null to omit the highlight.</value>
    public Brush GlareBrush
    {
        get => (Brush)GetValue(GlareBrushProperty);
        set => SetValue(GlareBrushProperty, value);
    }

    /// <summary>Gets or sets the mask that controls which parts of the highlight are visible.</summary>
    /// <value>The opacity mask, or null to draw the highlight without a mask.</value>
    public Brush GlareOpacityMask
    {
        get => (Brush)GetValue(GlareOpacityMaskProperty);
        set => SetValue(GlareOpacityMaskProperty, value);
    }

    /// <summary>Gets or sets the brush drawn between the inner outline and the content.</summary>
    /// <value>The inner brush, or null to draw that layer without a brush.</value>
    public Brush MinorBorderBrush1
    {
        get => (Brush)GetValue(MinorBorderBrush1Property);
        set => SetValue(MinorBorderBrush1Property, value);
    }

    /// <summary>Gets or sets the thickness added inside the main border on each edge.</summary>
    /// <value>The extra thickness in device-independent pixels. The default is zero.</value>
    public Thickness MinorBorderThickness1
    {
        get => (Thickness)GetValue(MinorBorderThickness1Property);
        set => SetValue(MinorBorderThickness1Property, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Requests a redraw after any effective dependency property value changes.</summary>
    /// <param name="e">The changed property and its old and new values.</param>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        InvalidateVisual();
    }

    /// <summary>Records the two rounded outlines and fits the content clip and padding inside them.</summary>
    /// <param name="drawingContext">The context that keeps the drawing instructions for the layout system.</param>
    /// <exception cref="ArgumentNullException"><paramref name="drawingContext"/> is null.</exception>
    protected override void OnRender(DrawingContext drawingContext)
    {
        ThrowHelper.ThrowIfNull(drawingContext, nameof(drawingContext));

        var borderThickness = new Thickness(
            Math.Max(0, BorderThickness.Left + MinorBorderThickness1.Left),
            Math.Max(0, BorderThickness.Top + MinorBorderThickness1.Top),
            Math.Max(0, BorderThickness.Right + MinorBorderThickness1.Right),
            Math.Max(0, BorderThickness.Bottom + MinorBorderThickness1.Bottom));

        var geometry = RaisedBorder.CreateGeometryForPath(ActualWidth, ActualHeight, CornerRadius1);
        var geometry2 = RaisedBorder.CreateGeometryForPath(ActualWidth, ActualHeight, CornerRadius2, BorderThickness);
        var geometry3 = RaisedBorder.CreateGeometryForPath(ActualWidth, ActualHeight, CornerRadius2, borderThickness);

        var pen = new Pen(BorderBrush, BorderPenThickness);
        var group = new GeometryGroup();
        group.Children.Add(geometry);
        group.Children.Add(geometry2);
        drawingContext.DrawGeometry(BorderBrush, pen, group);

        var pen2 = new Pen(MinorBorderBrush1, BorderPenThickness);
        group = new();
        group.Children.Add(geometry2);
        group.Children.Add(geometry3);
        drawingContext.DrawGeometry(MinorBorderBrush1, pen2, group);

        var border = Template.FindName("PART_MainBorder", this) as Border;
        if (border is not null)
        {
            border.Padding = new(
                borderThickness.Left + Padding.Left,
                borderThickness.Top + Padding.Top,
                borderThickness.Right + Padding.Right,
                borderThickness.Bottom + Padding.Bottom);
            border.Clip = geometry3;
        }

        base.OnRender(drawingContext);
    }

    /// <summary>Excludes the style when serializing the border.</summary>
    /// <param name="dp">The dependency property to check.</param>
    /// <returns>False for the style property. For other properties, the base class decides.</returns>
    protected override bool ShouldSerializeProperty(DependencyProperty dp) => dp != StyleProperty && base.ShouldSerializeProperty(dp);

    /// <summary>Creates a closed outline without an inset.</summary>
    /// <param name="width">The full width in device-independent pixels.</param>
    /// <param name="height">The full height in device-independent pixels.</param>
    /// <param name="cornerRadius">The requested radius at each corner.</param>
    /// <returns>The outline with corner radii scaled to fit the available bounds.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PathGeometry CreateGeometryForPath(double width, double height, CornerRadius cornerRadius) =>
        CreateGeometryForPath(width, height, cornerRadius, new(0));

    /// <summary>Creates a closed outline inset from the outer bounds.</summary>
    /// <param name="actualWidth">The full width before the inset, in device-independent pixels.</param>
    /// <param name="actualHeight">The full height before the inset, in device-independent pixels.</param>
    /// <param name="cornerRadius">The requested radius at each corner.</param>
    /// <param name="borderThickness">The inset from each edge, in device-independent pixels.</param>
    /// <returns>The inset outline with corner radii scaled to fit the remaining space.</returns>
    private static PathGeometry CreateGeometryForPath(
        double actualWidth,
        double actualHeight,
        CornerRadius cornerRadius,
        Thickness borderThickness)
    {
        var bounds = new Rect(
            borderThickness.Left,
            borderThickness.Top,
            Math.Max(0, actualWidth - borderThickness.Left - borderThickness.Right),
            Math.Max(0, actualHeight - borderThickness.Top - borderThickness.Bottom));
        var radius = NormalizeCornerRadius(cornerRadius, bounds.Width, bounds.Height);
        var figure = new PathFigure { StartPoint = new(bounds.Left + radius.TopLeft, bounds.Top), IsClosed = true };

        AddLine(figure, new(bounds.Right - radius.TopRight, bounds.Top));
        AddArc(figure, new(bounds.Right, bounds.Top + radius.TopRight), radius.TopRight);
        AddLine(figure, new(bounds.Right, bounds.Bottom - radius.BottomRight));
        AddArc(figure, new(bounds.Right - radius.BottomRight, bounds.Bottom), radius.BottomRight);
        AddLine(figure, new(bounds.Left + radius.BottomLeft, bounds.Bottom));
        AddArc(figure, new(bounds.Left, bounds.Bottom - radius.BottomLeft), radius.BottomLeft);
        AddLine(figure, new(bounds.Left, bounds.Top + radius.TopLeft));
        AddArc(figure, new(bounds.Left + radius.TopLeft, bounds.Top), radius.TopLeft);

        var geometry = new PathGeometry();
        geometry.Figures.Add(figure);
        return geometry;
    }

    /// <summary>Adds an arc segment when radius is greater than zero.</summary>
    /// <param name="figure">The path figure.</param>
    /// <param name="point">The end point.</param>
    /// <param name="radius">The radius.</param>
    private static void AddArc(PathFigure figure, Point point, double radius)
    {
        if (radius <= 0)
        {
            AddLine(figure, point);
            return;
        }

        figure.Segments.Add(new ArcSegment(point, new(radius, radius), 0, false, SweepDirection.Clockwise, false));
    }

    /// <summary>Adds a line segment.</summary>
    /// <param name="figure">The path figure.</param>
    /// <param name="point">The end point.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AddLine(PathFigure figure, Point point) => figure.Segments.Add(new LineSegment(point, false));

    /// <summary>Calculates a scale factor for adjacent corner radii.</summary>
    /// <param name="length">The available length.</param>
    /// <param name="radiusSum">The combined radii.</param>
    /// <returns>The scale factor.</returns>
    private static double GetRadiusScale(double length, double radiusSum) =>
        radiusSum > 0 && radiusSum > length ? length / radiusSum : 1;

    /// <summary>Normalizes corner radii so adjacent corners fit the bounds.</summary>
    /// <param name="cornerRadius">The requested corner radii.</param>
    /// <param name="width">The available width.</param>
    /// <param name="height">The available height.</param>
    /// <returns>The normalized corner radii.</returns>
    private static CornerRadius NormalizeCornerRadius(CornerRadius cornerRadius, double width, double height)
    {
        var scale = Math.Min(
            Math.Min(
                GetRadiusScale(width, cornerRadius.TopLeft + cornerRadius.TopRight),
                GetRadiusScale(width, cornerRadius.BottomLeft + cornerRadius.BottomRight)),
            Math.Min(
                GetRadiusScale(height, cornerRadius.TopLeft + cornerRadius.BottomLeft),
                GetRadiusScale(height, cornerRadius.TopRight + cornerRadius.BottomRight)));

        return new(
            Math.Max(0, cornerRadius.TopLeft * scale),
            Math.Max(0, cornerRadius.TopRight * scale),
            Math.Max(0, cornerRadius.BottomRight * scale),
            Math.Max(0, cornerRadius.BottomLeft * scale));
    }

    /// <summary>Installs a template with separate layers for the content and the glare highlight.</summary>
    private void CreateControlTemplate()
    {
        var template = new ControlTemplate(GetType());
        var factory = new FrameworkElementFactory(typeof(Border), "PART_MainBorder");
        var extension = new TemplateBindingExtension(BackgroundProperty);
        factory.SetValue(Border.BackgroundProperty, extension);
        factory.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
        factory.SetValue(VerticalAlignmentProperty, VerticalAlignment.Stretch);
        factory.SetValue(IsHitTestVisibleProperty, true);

        var child = new FrameworkElementFactory(typeof(Grid));
        child.SetValue(MarginProperty, new Thickness(-1));
        child.SetValue(IsHitTestVisibleProperty, true);
        factory.AppendChild(child);

        var factory3 = new FrameworkElementFactory(typeof(ContentPresenter));
        extension = new(HorizontalContentAlignmentProperty);
        factory3.SetValue(HorizontalAlignmentProperty, extension);
        extension = new(VerticalContentAlignmentProperty);
        factory3.SetValue(VerticalAlignmentProperty, extension);
        extension = new(ContentProperty);
        factory3.SetValue(ContentPresenter.ContentProperty, extension);
        child.AppendChild(factory3);

        var factory4 = new FrameworkElementFactory(typeof(Border), "PART_GlareBorder");
        extension = new(GlareBrushProperty);
        factory4.SetValue(Border.BackgroundProperty, extension);
        extension = new(GlareOpacityMaskProperty);
        factory4.SetValue(OpacityMaskProperty, extension);
        factory4.SetValue(IsHitTestVisibleProperty, false);
        child.AppendChild(factory4);

        template.VisualTree = factory;
        Template = template;
    }
}
