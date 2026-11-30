// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains CircularGauge state and dependency-property wrappers.</summary>
public sealed partial class CircularGauge
{
    /// <summary>The name of the pointer path in the gauge template.</summary>
    private const string Pointer = nameof(Pointer);

    /// <summary>The layer that keeps the pointer above ticks and range segments.</summary>
    private const int PointerZIndex = 100_000;

    /// <summary>The layer just above the pointer where its cap appears.</summary>
    private const int PointerCapZIndex = PointerZIndex + 1;

    /// <summary>The gradient position of the range light's highlight.</summary>
    private const double RangeGradientStartOffset = 0.2;

    /// <summary>The gradient position where the color reaches the full range color.</summary>
    private const double RangeGradientMiddleOffset = 0.5;

    /// <summary>The gradient position that holds the full range color toward the end.</summary>
    private const double RangeGradientEndOffset = 0.8;

    /// <summary>The degrees in a half turn, used to convert angles to radians.</summary>
    private const double SemiCircleDegrees = 180.0;

    /// <summary>The midpoint on each axis for centered render transforms.</summary>
    private const double CenterOrigin = 0.5;

    /// <summary>The delay between reading change checks, in milliseconds.</summary>
    private const int DetectionPollIntervalMilliseconds = 500;

    /// <summary>The number of reading change checks per second.</summary>
    private const int DetectionPollsPerTimeoutUnit = 2;

    /// <summary>The uniform opacity used for all three range paths.</summary>
    private const double RangeSegmentOpacity = 0.65;

    /// <summary>The stroke width used to outline a range segment.</summary>
    private const double RangeSegmentStrokeThickness = 0.25;

    /// <summary>The layer for range paths beneath the pointer.</summary>
    private const int RangeSegmentZIndex = 150;

    /// <summary>The animation duration in milliseconds per degree of pointer movement.</summary>
    private const int AnimatingSpeedFactor = 6;

    /// <summary>The generated ticks and labels, tracked so a redraw can remove them.</summary>
    private readonly Hashtable _ht = [];

    /// <summary>Serializes pointer and reading updates made by property callbacks.</summary>
    private readonly object _lockObject = new();

    /// <summary>The outer radius of the range segments.</summary>
    private double _arcradius1;

    /// <summary>The inner radius of the range segments.</summary>
    private double _arcradius2;

    /// <summary>Controls whether the reading change loop continues.</summary>
    private bool _detectValuesChanging;

    /// <summary>The template light whose color shows the reading's range.</summary>
    private Ellipse? _lightIndicator;

    /// <summary>The minor tick index within the current major division.</summary>
    private int _numberOfMinorpoints;

    /// <summary>The index used to identify generated major ticks and labels.</summary>
    private int _numberOfpoints;

    /// <summary>The prior pointer angle offset from the scale start.</summary>
    private double _oldcurrRealworldunit;

    /// <summary>The template path that rotates to show the reading.</summary>
    private Path? _pointer;

    /// <summary>The template cap drawn over the pointer pivot.</summary>
    private Ellipse? _pointerCap;

    /// <summary>The path from the minimum to the start of the optimal range.</summary>
    private Path? _rangeIndicator1;

    /// <summary>The path that spans the optimal range.</summary>
    private Path? _rangeIndicator2;

    /// <summary>The path from the end of the optimal range to the maximum.</summary>
    private Path? _rangeIndicator3;

    /// <summary>The template grid that receives generated scale and range elements.</summary>
    private Grid? _rootGrid;

    /// <summary>Records whether a reading changed since the preceding detection check.</summary>
    private bool _valueChanged;

    /// <summary>Initializes static members of the <see cref="CircularGauge"/> class.</summary>
    static CircularGauge() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(CircularGauge),
            new FrameworkPropertyMetadata(typeof(CircularGauge)));

    /// <summary>Gets or sets the brush for readings above the optimal range.</summary>
    /// <remarks>Use a solid brush when the range light is present. The light uses the brush's color.</remarks>
    [Description("Gets/Sets Above Optimal Range Color")]
    public Brush AboveOptimalRangeColor
    {
        get => (Brush)GetValue(AboveOptimalRangeColorProperty);
        set => SetValue(AboveOptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the brush for readings below the optimal range.</summary>
    /// <remarks>Use a solid brush when the range light is present. The light uses the brush's color.</remarks>
    [Description("Gets/Sets Below Optimal Range Color")]
    public Brush BelowOptimalRangeColor
    {
        get => (Brush)GetValue(BelowOptimalRangeColorProperty);
        set => SetValue(BelowOptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the number of decimal places in the displayed reading.</summary>
    /// <value>The precision of the value text. The default is two decimal places.</value>
    [Description("Gets or sets the decimals.")]
    [Category("CrissCross Important")]
    public int Decimals
    {
        get => (int)GetValue(DecimalsProperty);
        set => SetValue(DecimalsProperty, value);
    }

    /// <summary>Gets or sets how many seconds a reading can remain unchanged before showing an error.</summary>
    /// <value>The wait in seconds. The default is one second, checked in half-second steps.</value>
    [Description(
        "Gets or sets the detection time out, so the value hasn't changed for a period and thus an error will show.")]
    [Category("CrissCross Detection")]
    public int DetectionTimeOut
    {
        get => (int)GetValue(DetectionTimeOutProperty);
        set => SetValue(DetectionTimeOutProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to check for a reading that stops changing.</summary>
    /// <value><c>true</c> to start detection; otherwise, <c>false</c>, the default.</value>
    [Description(
        "Gets or sets a value indicating whether to start checking if the value is changing or it has an error.")]
    [Category("CrissCross Detection")]
    public bool DetectValueOrError
    {
        get => (bool)GetValue(DetectValueOrErrorProperty);
        set => SetValue(DetectValueOrErrorProperty, value);
    }

    /// <summary>Gets or sets the label shown on the dial. The default is CrissCross.</summary>
    [Description("Gets/Sets Dial Text")]
    [Category("CrissCross Dial Text")]
    public string DialText
    {
        get => (string)GetValue(DialTextProperty);
        set => SetValue(DialTextProperty, value);
    }

    /// <summary>Gets or sets the dial label font size in device-independent units.</summary>
    [Description("Gets/Sets Dial Text Font Size")]
    [Category("CrissCross Dial Text")]
    public double DialTextFontSize
    {
        get => (double)GetValue(DialTextFontSizeProperty);
        set => SetValue(DialTextFontSizeProperty, value);
    }

    /// <summary>Gets or sets the reading's font size in device-independent units.</summary>
    [Description("Gets/Sets Value Text Font Size")]
    [Category("CrissCross Dial Text")]
    public double ValueTextFontSize
    {
        get => (double)GetValue(ValueTextFontSizeProperty);
        set => SetValue(ValueTextFontSizeProperty, value);
    }

    /// <summary>Gets or sets the vertical offset of the dial text from its template position.</summary>
    [Description("Gets/Sets Dial Text Offset")]
    [Category("CrissCross Dial Text")]
    public double DialTextOffset
    {
        get => (double)GetValue(DialTextOffsetProperty);
        set => SetValue(DialTextOffsetProperty, value);
    }

    /// <summary>Gets or sets the text alignment used in the reading display. The default is centered.</summary>
    [Description("Gets or sets the display alignment.")]
    [Category("CrissCross Important")]
    public TextAlignment DisplayAlignment
    {
        get => (TextAlignment)GetValue(DisplayAlignmentProperty);
        set => SetValue(DisplayAlignmentProperty, value);
    }

    /// <summary>Gets or sets the border brush around the numerical reading.</summary>
    [Description("Gets or sets the display border colour.")]
    public Brush DisplayBorderColour
    {
        get => (Brush)GetValue(DisplayBorderColourProperty);
        set => SetValue(DisplayBorderColourProperty, value);
    }

    /// <summary>Gets or sets the visibility of the numerical reading.</summary>
    /// <value>The default is visible.</value>
    [Description("Gets or sets a value indicating whether [display value].")]
    [Category("CrissCross Important")]
    public Visibility DisplayValue
    {
        get => (Visibility)GetValue(DisplayValueProperty);
        set => SetValue(DisplayValueProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the template shows the separate error status.</summary>
    /// <value><c>true</c> to show the error status; otherwise, <c>false</c>, the default.</value>
    [Description("Gets or sets the error")]
    [Category("CrissCross")]
    public bool Error
    {
        get => (bool)GetValue(ErrorProperty);
        set => SetValue(ErrorProperty, value);
    }

    /// <summary>Gets or sets the offset passed to the dial image's positioning transform.</summary>
    [Description("Gets/Sets the Image offset")]
    [Category("CrissCross Image")]
    public double ImageOffset
    {
        get => (double)GetValue(ImageOffsetProperty);
        set => SetValue(ImageOffsetProperty, value);
    }

    /// <summary>Gets or sets the dial image's width and height in device-independent units.</summary>
    [Description("Gets/Sets the Image width and height")]
    [Category("CrissCross Image")]
    public Size ImageSize
    {
        get => (Size)GetValue(ImageSizeProperty);
        set => SetValue(ImageSizeProperty, value);
    }

    /// <summary>Gets or sets the source of the image shown on the dial.</summary>
    [Description("Gets/Sets the Gauge image source")]
    [Category("CrissCross Image")]
    public ImageSource ImageSource
    {
        get => (ImageSource)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }

    /// <summary>Gets or sets the number of major divisions on the scale. The default is ten.</summary>
    [Description("Gets/Sets the number of major divisions on the scale")]
    [Category("CrissCross")]
    public double MajorDivisionsCount
    {
        get => (double)GetValue(MajorDivisionsCountProperty);
        set => SetValue(MajorDivisionsCountProperty, value);
    }

    /// <summary>Gets or sets the width and height of the numbered ticks in device-independent units.</summary>
    [Description("Gets/Sets the Major Tick Size")]
    [Category("CrissCross")]
    public Size MajorTickSize
    {
        get => (Size)GetValue(MajorTickSizeProperty);
        set => SetValue(MajorTickSizeProperty, value);
    }

    /// <summary>Gets or sets the upper limit of the scale. The default is 1,000.</summary>
    [Description("Gets/Sets the Maximum Value")]
    [Category("CrissCross Important")]
    public double MaxValue
    {
        get => (double)GetValue(MaxValueProperty);
        set => SetValue(MaxValueProperty, value);
    }

    /// <summary>Gets or sets the number of subdivisions in each major division. The default is five.</summary>
    [Description("Gets/Sets the number of minor divisions on the scale")]
    [Category("CrissCross")]
    public double MinorDivisionsCount
    {
        get => (double)GetValue(MinorDivisionsCountProperty);
        set => SetValue(MinorDivisionsCountProperty, value);
    }

    /// <summary>Gets or sets the width and height of ticks between the numbered ticks.</summary>
    [Description("Gets/Sets the Minor Tick Size")]
    [Category("CrissCross")]
    public Size MinorTickSize
    {
        get => (Size)GetValue(MinorTickSizeProperty);
        set => SetValue(MinorTickSizeProperty, value);
    }

    /// <summary>Gets or sets the lower limit of the scale. The default is zero.</summary>
    [Description("Gets/Sets the Minimum Value")]
    [Category("CrissCross Important")]
    public double MinValue
    {
        get => (double)GetValue(MinValueProperty);
        set
        {
            SetValue(MinValueProperty, value);
            RefreshDialRange();
        }
    }

    /// <summary>Gets or sets the brush for readings within the optimal range.</summary>
    /// <remarks>Use a solid brush when the range light is present. The light uses the brush's color.</remarks>
    [Description("Gets/Sets Optimal Range Color")]
    public Brush OptimalRangeColor
    {
        get => (Brush)GetValue(OptimalRangeColorProperty);
        set => SetValue(OptimalRangeColorProperty, value);
    }

    /// <summary>Gets or sets the inclusive upper bound for the optimal range.</summary>
    [Description("Gets/Sets the Optimal range end value")]
    [Category("CrissCross Important")]
    public double OptimalRangeEndValue
    {
        get => (double)GetValue(OptimalRangeEndValueProperty);
        set => SetValue(OptimalRangeEndValueProperty, value);
    }

    /// <summary>Gets or sets the inclusive lower bound for the optimal range.</summary>
    [Description("Gets/Sets the Optimal Range Start Value")]
    [Category("CrissCross Important")]
    public double OptimalRangeStartValue
    {
        get => (double)GetValue(OptimalRangeStartValueProperty);
        set => SetValue(OptimalRangeStartValueProperty, value);
    }

    /// <summary>Gets or sets the radius of the cap over the pointer pivot.</summary>
    [Description("Gets/Sets the Pointer cap radius")]
    [Category("CrissCross Pointer")]
    public double PointerCapRadius
    {
        get => (double)GetValue(PointerCapRadiusProperty);
        set => SetValue(PointerCapRadiusProperty, value);
    }

    /// <summary>Gets or sets the pointer length in device-independent units.</summary>
    [Description("Gets/Sets the Pointer Length")]
    [Category("CrissCross Pointer")]
    public double PointerLength
    {
        get => (double)GetValue(PointerLengthProperty);
        set => SetValue(PointerLengthProperty, value);
    }

    /// <summary>Gets or sets the pointer thickness in device-independent units.</summary>
    [Description("Gets/Sets the Pointer Thickness")]
    [Category("CrissCross Pointer")]
    public double PointerThickness
    {
        get => (double)GetValue(PointerThicknessProperty);
        set => SetValue(PointerThicknessProperty, value);
    }

    /// <summary>Gets or sets the gauge radius, which determines the dial center.</summary>
    [Description("Gets/Sets the Minimum Value")]
    [Category("CrissCross")]
    public double Radius
    {
        get => (double)GetValue(RadiusProperty);
        set => SetValue(RadiusProperty, value);
    }

    /// <summary>Gets or sets the position offset of the light that shows the current range.</summary>
    [Description("Gets/Sets the Range Indicator Light offset")]
    [Category("CrissCross")]
    public double RangeIndicatorLightOffset
    {
        get => (double)GetValue(RangeIndicatorLightOffsetProperty);
        set => SetValue(RangeIndicatorLightOffsetProperty, value);
    }

    /// <summary>Gets or sets the radius of the light that shows the current range.</summary>
    [Description("Gets/Sets Range Indicator Light Radius")]
    [Category("CrissCross")]
    public double RangeIndicatorLightRadius
    {
        get => (double)GetValue(RangeIndicatorLightRadiusProperty);
        set => SetValue(RangeIndicatorLightRadiusProperty, value);
    }

    /// <summary>Gets or sets the range light's visibility. The light is visible by default.</summary>
    [Description("Gets/Sets the Range Indicator Light Visible value")]
    [Category("CrissCross")]
    public Visibility RangeIndicatorLightVisible
    {
        get => (Visibility)GetValue(RangeIndicatorLightVisibleProperty);
        set => SetValue(RangeIndicatorLightVisibleProperty, value);
    }

    /// <summary>Gets or sets the inner radius of the colored range segments.</summary>
    [Description("Gets/Sets the Range Indicator Radius")]
    [Category("CrissCross")]
    public double RangeIndicatorRadius
    {
        get => (double)GetValue(RangeIndicatorRadiusProperty);
        set => SetValue(RangeIndicatorRadiusProperty, value);
    }

    /// <summary>Gets or sets how far the colored range segments extend beyond their inner radius.</summary>
    [Description("Gets/Sets the Range Indicator Thickness")]
    [Category("CrissCross")]
    public double RangeIndicatorThickness
    {
        get => (double)GetValue(RangeIndicatorThicknessProperty);
        set => SetValue(RangeIndicatorThicknessProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the pointer moves to the scale start when the template loads.</summary>
    /// <value><c>true</c> to reset the pointer, the default; otherwise, <c>false</c>.</value>
    [Description("Gets/Sets option to reset the pointer to minimum on start up, Default is true")]
    [Category("CrissCross Pointer")]
    public bool ResetPointerOnStartUp
    {
        get => (bool)GetValue(ResetPointerOnStartUpProperty);
        set => SetValue(ResetPointerOnStartUpProperty, value);
    }

    /// <summary>Gets or sets the brush used for both scale ticks and their labels.</summary>
    [Description("Gets/Sets the Scale Label Foreground")]
    public Brush ScaleForeground
    {
        get => (Brush)GetValue(ScaleForegroundProperty);
        set => SetValue(ScaleForegroundProperty, value);
    }

    /// <summary>Gets or sets the scale label font size in device-independent units.</summary>
    [Description("Gets/Sets the Scale Label Font Size")]
    [Category("CrissCross Scale")]
    public double ScaleLabelFontSize
    {
        get => (double)GetValue(ScaleLabelFontSizeProperty);
        set => SetValue(ScaleLabelFontSizeProperty, value);
    }

    /// <summary>Gets or sets the distance from the dial center to the scale labels.</summary>
    [Description("Gets/Sets the Scale Label Radius")]
    [Category("CrissCross Scale")]
    public double ScaleLabelRadius
    {
        get => (double)GetValue(ScaleLabelRadiusProperty);
        set => SetValue(ScaleLabelRadiusProperty, value);
    }

    /// <summary>Gets or sets the width and height assigned to each scale label.</summary>
    [Description("Gets/Sets the Scale Label Size")]
    [Category("CrissCross Scale")]
    public Size ScaleLabelSize
    {
        get => (Size)GetValue(ScaleLabelSizeProperty);
        set => SetValue(ScaleLabelSizeProperty, value);
    }

    /// <summary>Gets or sets the distance from the dial center to the scale ticks.</summary>
    [Description("Gets/Sets the Scale radius")]
    [Category("CrissCross Scale")]
    public double ScaleRadius
    {
        get => (double)GetValue(ScaleRadiusProperty);
        set => SetValue(ScaleRadiusProperty, value);
    }

    /// <summary>Gets or sets the angle at the scale's minimum, in degrees. The default is 120 degrees.</summary>
    [Description("Gets/Sets the scale start angle")]
    [Category("CrissCross Scale")]
    public double ScaleStartAngle
    {
        get => (double)GetValue(ScaleStartAngleProperty);
        set => SetValue(ScaleStartAngleProperty, value);
    }

    /// <summary>Gets or sets the angle covered by the scale, in degrees. The default is 300 degrees.</summary>
    [Description("Gets/Sets the scale sweep angle")]
    [Category("CrissCross Scale")]
    public double ScaleSweepAngle
    {
        get => (double)GetValue(ScaleSweepAngleProperty);
        set => SetValue(ScaleSweepAngleProperty, value);
    }

    /// <summary>Gets or sets how many decimal places the gauge keeps when calculating the spacing between scale values.</summary>
    [Description("Gets/Sets scale value precision")]
    [Category("CrissCross Scale")]
    public int ScaleValuePrecision
    {
        get => (int)GetValue(ScaleValuePrecisionProperty);
        set => SetValue(ScaleValuePrecisionProperty, value);
    }

    /// <summary>Gets or sets the visibility of the red error indicator used by reading detection.</summary>
    /// <value>The indicator is collapsed by default.</value>
    [Description("Gets or sets the show error red cross")]
    [Category("CrissCross")]
    public Visibility ShowError
    {
        get => (Visibility)GetValue(ShowErrorProperty);
        set => SetValue(ShowErrorProperty, value);
    }

    /// <summary>Gets or sets the unit text shown with the reading. The default is an empty string.</summary>
    [Description("Gets or sets the unit")]
    [Category("CrissCross Important")]
    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    /// <summary>Gets or sets the current reading. The dial limits pointer movement to its displayed range.</summary>
    [Description("Gets/Sets the current value")]
    [Category("CrissCross Important")]
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the brush behind the numerical reading.</summary>
    public Brush ValueBackground
    {
        get => (Brush)GetValue(ValueBackgroundProperty);
        set => SetValue(ValueBackgroundProperty, value);
    }
}
