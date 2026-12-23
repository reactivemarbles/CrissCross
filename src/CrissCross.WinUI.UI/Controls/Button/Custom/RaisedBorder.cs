// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Path = Microsoft.UI.Xaml.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Draws a two-layer border around its content, with an optional glare over it.</summary>
[TemplatePart(Name = OuterRingPart, Type = typeof(Path))]
[TemplatePart(Name = InnerRingPart, Type = typeof(Path))]
[TemplatePart(Name = MainBorderPart, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[TemplatePart(Name = GlareBorderPart, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class RaisedBorder : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(RaisedBorder),
        new(new CornerRadius(10D), static (d, _) => ((RaisedBorder)d).UpdateLayers()));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(RaisedBorder),
        new(new CornerRadius(20D), static (d, _) => ((RaisedBorder)d).UpdateLayers()));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = DependencyProperty.Register(
        nameof(GlareBrush),
        typeof(Brush),
        typeof(RaisedBorder),
        new(null, static (d, _) => ((RaisedBorder)d).UpdateGlare()));

    /// <summary>Property for <see cref="GlareOpacityMask"/>.</summary>
    public static readonly DependencyProperty GlareOpacityMaskProperty = DependencyProperty.Register(
        nameof(GlareOpacityMask),
        typeof(Brush),
        typeof(RaisedBorder),
        new(null, static (d, _) => ((RaisedBorder)d).UpdateGlare()));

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
        new(new Thickness(0D), static (d, _) => ((RaisedBorder)d).UpdateLayers()));

    /// <summary>The name of the path between the outer edge and the inner outline.</summary>
    private const string OuterRingPart = "PART_OuterRing";

    /// <summary>The name of the path between the inner outline and the content.</summary>
    private const string InnerRingPart = "PART_InnerRing";

    /// <summary>The name of the border around the content.</summary>
    private const string MainBorderPart = "PART_MainBorder";

    /// <summary>The name of the border that shows the glare.</summary>
    private const string GlareBorderPart = "PART_GlareBorder";

    /// <summary>The path of the outer border layer.</summary>
    private Path? _outerRing;

    /// <summary>The path of the inner border layer.</summary>
    private Path? _innerRing;

    /// <summary>The border around the content.</summary>
    private Microsoft.UI.Xaml.Controls.Border? _mainBorder;

    /// <summary>The border that shows the glare.</summary>
    private Microsoft.UI.Xaml.Controls.Border? _glareBorder;

    /// <summary>Initializes a new instance of the <see cref="RaisedBorder"/> class.</summary>
    public RaisedBorder()
    {
        DefaultStyleKey = typeof(RaisedBorder);
        SizeChanged += (_, _) => UpdateLayers();
        _ = RegisterPropertyChangedCallback(BorderThicknessProperty, static (d, _) => ((RaisedBorder)d).UpdateLayers());
    }

    /// <summary>Gets or sets the corner radii of the outer outline.</summary>
    /// <value>The radii in effective pixels. Each corner defaults to 10.</value>
    public CornerRadius CornerRadius1
    {
        get => (CornerRadius)GetValue(CornerRadius1Property);
        set => SetValue(CornerRadius1Property, value);
    }

    /// <summary>Gets or sets the corner radii of the inner outline and of the content area.</summary>
    /// <value>The radii in effective pixels. Each corner defaults to 20.</value>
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
    /// <value>A solid color or gradient whose alpha is applied to the highlight, or null to draw the whole highlight. Image brushes are ignored.</value>
    public Brush GlareOpacityMask
    {
        get => (Brush)GetValue(GlareOpacityMaskProperty);
        set => SetValue(GlareOpacityMaskProperty, value);
    }

    /// <summary>Gets or sets the brush drawn between the inner outline and the content.</summary>
    /// <value>The inner brush, or null to leave that layer empty.</value>
    public Brush MinorBorderBrush1
    {
        get => (Brush)GetValue(MinorBorderBrush1Property);
        set => SetValue(MinorBorderBrush1Property, value);
    }

    /// <summary>Gets or sets the thickness added inside the main border on each edge.</summary>
    /// <value>The extra thickness in effective pixels. The default is zero.</value>
    public Thickness MinorBorderThickness1
    {
        get => (Thickness)GetValue(MinorBorderThickness1Property);
        set => SetValue(MinorBorderThickness1Property, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _outerRing = GetTemplateChild(OuterRingPart) as Path;
        _innerRing = GetTemplateChild(InnerRingPart) as Path;
        _mainBorder = GetTemplateChild(MainBorderPart) as Microsoft.UI.Xaml.Controls.Border;
        _glareBorder = GetTemplateChild(GlareBorderPart) as Microsoft.UI.Xaml.Controls.Border;
        UpdateLayers();
        UpdateGlare();
    }

    /// <summary>Creates the area between two rounded outlines.</summary>
    /// <param name="outer">The outer outline.</param>
    /// <param name="inner">The inner outline.</param>
    /// <returns>The geometry of the ring.</returns>
    private static PathGeometry CreateRing(in RaisedBorderOutline outer, in RaisedBorderOutline inner)
    {
        var geometry = new PathGeometry { FillRule = FillRule.EvenOdd };
        geometry.Figures.Add(CreateFigure(outer));
        geometry.Figures.Add(CreateFigure(inner));
        return geometry;
    }

    /// <summary>Creates the closed figure of an outline.</summary>
    /// <param name="outline">The outline.</param>
    /// <returns>The figure, drawn clockwise from the top left corner.</returns>
    private static PathFigure CreateFigure(in RaisedBorderOutline outline)
    {
        var (left, top, right, bottom, radii) = outline;
        var figure = new PathFigure { StartPoint = new(left + radii.TopLeft, top), IsClosed = true };
        AddLine(figure, new(right - radii.TopRight, top));
        AddArc(figure, new(right, top + radii.TopRight), radii.TopRight);
        AddLine(figure, new(right, bottom - radii.BottomRight));
        AddArc(figure, new(right - radii.BottomRight, bottom), radii.BottomRight);
        AddLine(figure, new(left + radii.BottomLeft, bottom));
        AddArc(figure, new(left, bottom - radii.BottomLeft), radii.BottomLeft);
        AddLine(figure, new(left, top + radii.TopLeft));
        AddArc(figure, new(left + radii.TopLeft, top), radii.TopLeft);
        return figure;
    }

    /// <summary>Adds a corner, unless it is square.</summary>
    /// <param name="figure">The figure.</param>
    /// <param name="point">The end point.</param>
    /// <param name="radius">The corner radius.</param>
    private static void AddArc(PathFigure figure, Point point, double radius)
    {
        if (radius <= 0D)
        {
            return;
        }

        figure.Segments.Add(new ArcSegment { Point = point, Size = new(radius, radius), SweepDirection = SweepDirection.Clockwise });
    }

    /// <summary>Adds an edge.</summary>
    /// <param name="figure">The figure.</param>
    /// <param name="point">The end point.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AddLine(PathFigure figure, Point point) => figure.Segments.Add(new LineSegment { Point = point });

    /// <summary>Fits the border layers and the content area to the size of the control.</summary>
    private void UpdateLayers()
    {
        if (_mainBorder is null)
        {
            return;
        }

        var inset = RaisedBorderOutline.Combine(BorderThickness, MinorBorderThickness1);
        var middle = RaisedBorderOutline.Create(ActualWidth, ActualHeight, CornerRadius2, BorderThickness);
        var inner = RaisedBorderOutline.Create(ActualWidth, ActualHeight, CornerRadius2, inset);
        _outerRing?.Data = CreateRing(RaisedBorderOutline.Create(ActualWidth, ActualHeight, CornerRadius1, default), middle);
        _innerRing?.Data = CreateRing(middle, inner);
        _mainBorder.Margin = inset;
        _mainBorder.CornerRadius = inner.Radii;
    }

    /// <summary>Applies the glare and its mask.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateGlare() => _glareBorder?.Background = GlareMask.Apply(GlareBrush, GlareOpacityMask);
}
