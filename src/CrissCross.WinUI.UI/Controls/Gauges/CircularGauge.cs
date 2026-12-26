// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using Path = Microsoft.UI.Xaml.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// CircularGauge displays a value within a specified range using a radial scale and a needle.
/// It supports theming via dynamic resources present in CrissCross (accent, stroke and text brushes).
/// </summary>
[TemplatePart(Name = "LayoutRoot", Type = typeof(Microsoft.UI.Xaml.Controls.Grid))]
[TemplatePart(Name = Pointer, Type = typeof(Path))]
[TemplatePart(Name = "PointerCap", Type = typeof(Ellipse))]
[TemplatePart(Name = "RangeIndicatorLight", Type = typeof(Ellipse))]
public sealed partial class CircularGauge : Control
{
    /// <summary>Dependency property to Get/Set the Above Optimal Range Color.</summary>
    public static readonly DependencyProperty AboveOptimalRangeColorProperty = DependencyProperty.Register(
        nameof(AboveOptimalRangeColor),
        typeof(Brush),
        typeof(CircularGauge),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Transparent), OnRangePropertyChanged));

    /// <summary>Dependency property to Get/Set the Below Optimal Range Color.</summary>
    public static readonly DependencyProperty BelowOptimalRangeColorProperty = DependencyProperty.Register(
        nameof(BelowOptimalRangeColor),
        typeof(Brush),
        typeof(CircularGauge),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Transparent), OnRangePropertyChanged));

    /// <summary>The decimals property.</summary>
    public static readonly DependencyProperty DecimalsProperty = DependencyProperty.Register(
        nameof(Decimals),
        typeof(int),
        typeof(CircularGauge),
        new(2, OnDecimalsPropertyChanged));

    /// <summary>Dependency property to Get/Set the image source.</summary>
    public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(
        nameof(ImageSource),
        typeof(ImageSource),
        typeof(CircularGauge),
        new(null));

    /// <summary>Dependency property to Get/Set the number of major divisions on the scale.</summary>
    public static readonly DependencyProperty MajorDivisionsCountProperty = DependencyProperty.Register(
        nameof(MajorDivisionsCount),
        typeof(double),
        typeof(CircularGauge),
        new(10D, OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the Major Tick Size.</summary>
    public static readonly DependencyProperty MajorTickSizeProperty = DependencyProperty.Register(
        nameof(MajorTickSize),
        typeof(Size),
        typeof(CircularGauge),
        new(new Size(10, 3), OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the Maximum Value.</summary>
    public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register(
        nameof(MaxValue),
        typeof(double),
        typeof(CircularGauge),
        new(1000D, OnDialPropertyChanged));

    /// <summary>Dependency property to Get/Set the number of minor divisions on the scale.</summary>
    public static readonly DependencyProperty MinorDivisionsCountProperty = DependencyProperty.Register(
        nameof(MinorDivisionsCount),
        typeof(double),
        typeof(CircularGauge),
        new(5D, OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the Minor Tick Size.</summary>
    public static readonly DependencyProperty MinorTickSizeProperty = DependencyProperty.Register(
        nameof(MinorTickSize),
        typeof(Size),
        typeof(CircularGauge),
        new(new Size(3, 1), OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the Minimum Value.</summary>
    public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register(
        nameof(MinValue),
        typeof(double),
        typeof(CircularGauge),
        new(0D, OnDialPropertyChanged));

    /// <summary>Dependency property to Get/Set the Optimal Range Color.</summary>
    public static readonly DependencyProperty OptimalRangeColorProperty = DependencyProperty.Register(
        nameof(OptimalRangeColor),
        typeof(Brush),
        typeof(CircularGauge),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Transparent), OnRangePropertyChanged));

    /// <summary>Dependency property to Get/Set Optimal Range End Value.</summary>
    public static readonly DependencyProperty OptimalRangeEndValueProperty = DependencyProperty.Register(
        nameof(OptimalRangeEndValue),
        typeof(double),
        typeof(CircularGauge),
        new(0.9D, OnRangePropertyChanged));

    /// <summary>Dependency property to Get/Set Optimal Range Start Value.</summary>
    public static readonly DependencyProperty OptimalRangeStartValueProperty = DependencyProperty.Register(
        nameof(OptimalRangeStartValue),
        typeof(double),
        typeof(CircularGauge),
        new(0.1D, OnRangePropertyChanged));

    /// <summary>Dependency property to Get/Set the pointer length.</summary>
    public static readonly DependencyProperty PointerLengthProperty = DependencyProperty.Register(
        nameof(PointerLength),
        typeof(double),
        typeof(CircularGauge),
        new(85D, OnPointerLengthPropertyChanged));

    /// <summary>Dependency property to Get/Set the Radius of the gauge.</summary>
    public static readonly DependencyProperty RadiusProperty = DependencyProperty.Register(
        nameof(Radius),
        typeof(double),
        typeof(CircularGauge),
        new(150D, OnRangePropertyChanged));

    /// <summary>Dependency property to Get/Set the Range Indicator Radius.</summary>
    public static readonly DependencyProperty RangeIndicatorRadiusProperty = DependencyProperty.Register(
        nameof(RangeIndicatorRadius),
        typeof(double),
        typeof(CircularGauge),
        new(120D, OnRangePropertyChanged));

    /// <summary>Dependency property to Get/Set the Range Indicator Thickness.</summary>
    public static readonly DependencyProperty RangeIndicatorThicknessProperty = DependencyProperty.Register(
        nameof(RangeIndicatorThickness),
        typeof(double),
        typeof(CircularGauge),
        new(8D, OnRangePropertyChanged));

    /// <summary>Dependency property to Get/Set the Scale Label Foreground.</summary>
    public static readonly DependencyProperty ScaleForegroundProperty = DependencyProperty.Register(
        nameof(ScaleForeground),
        typeof(Brush),
        typeof(CircularGauge),
        new(null, OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the Scale Label FontSize.</summary>
    public static readonly DependencyProperty ScaleLabelFontSizeProperty = DependencyProperty.Register(
        nameof(ScaleLabelFontSize),
        typeof(double),
        typeof(CircularGauge),
        new(10D, OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the scale label Radius.</summary>
    public static readonly DependencyProperty ScaleLabelRadiusProperty = DependencyProperty.Register(
        nameof(ScaleLabelRadius),
        typeof(double),
        typeof(CircularGauge),
        new(90D, OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the Scale Label Size.</summary>
    public static readonly DependencyProperty ScaleLabelSizeProperty = DependencyProperty.Register(
        nameof(ScaleLabelSize),
        typeof(Size),
        typeof(CircularGauge),
        new(new Size(40, 20), OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the scale Radius.</summary>
    public static readonly DependencyProperty ScaleRadiusProperty = DependencyProperty.Register(
        nameof(ScaleRadius),
        typeof(double),
        typeof(CircularGauge),
        new(110D, OnScalePropertyChanged));

    /// <summary>Dependency property to Get/Set the starting angle of scale.</summary>
    public static readonly DependencyProperty ScaleStartAngleProperty = DependencyProperty.Register(
        nameof(ScaleStartAngle),
        typeof(double),
        typeof(CircularGauge),
        new(120D, OnDialPropertyChanged));

    /// <summary>Dependency property to Get/Set the sweep angle of scale.</summary>
    public static readonly DependencyProperty ScaleSweepAngleProperty = DependencyProperty.Register(
        nameof(ScaleSweepAngle),
        typeof(double),
        typeof(CircularGauge),
        new(300D, OnDialPropertyChanged));

    /// <summary>Dependency property to Get/Set the Scale Value Precision.</summary>
    public static readonly DependencyProperty ScaleValuePrecisionProperty = DependencyProperty.Register(
        nameof(ScaleValuePrecision),
        typeof(int),
        typeof(CircularGauge),
        new(5, OnScalePropertyChanged));

    /// <summary>Dependency property to get the text of the reading. The gauge sets it.</summary>
    public static readonly DependencyProperty ValueTextProperty = DependencyProperty.Register(
        nameof(ValueText),
        typeof(string),
        typeof(CircularGauge),
        new("0.00"));
}
