// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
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

    /// <summary>Gets or sets the border brush around the numerical reading.</summary>
    [Description("Gets or sets the display border colour.")]
    public Brush DisplayBorderColour
    {
        get => (Brush)GetValue(DisplayBorderColourProperty);
        set => SetValue(DisplayBorderColourProperty, value);
    }

    /// <summary>Gets or sets the source of the image shown on the dial.</summary>
    [Description("Gets/Sets the Gauge image source")]
    [Category("CrissCross Image")]
    public ImageSource ImageSource
    {
        get => (ImageSource)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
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

    /// <summary>Gets or sets the position offset of the light that shows the current range.</summary>
    [Description("Gets/Sets the Range Indicator Light offset")]
    [Category("CrissCross")]
    public double RangeIndicatorLightOffset
    {
        get => (double)GetValue(RangeIndicatorLightOffsetProperty);
        set => SetValue(RangeIndicatorLightOffsetProperty, value);
    }

    /// <summary>Gets or sets the brush used for both scale ticks and their labels.</summary>
    [Description("Gets/Sets the Scale Label Foreground")]
    public Brush ScaleForeground
    {
        get => (Brush)GetValue(ScaleForegroundProperty);
        set => SetValue(ScaleForegroundProperty, value);
    }

    /// <summary>Gets or sets the brush behind the numerical reading.</summary>
    public Brush ValueBackground
    {
        get => (Brush)GetValue(ValueBackgroundProperty);
        set => SetValue(ValueBackgroundProperty, value);
    }
}
