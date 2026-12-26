// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Contains the settings of the gauge.</summary>
public sealed partial class CircularGauge
{
    /// <summary>Gets or sets the border brush around the numerical reading.</summary>
    [Description("Gets or sets the display border colour.")]
    public Brush? DisplayBorderColour
    {
        get => (Brush?)GetValue(DisplayBorderColourProperty);
        set => SetValue(DisplayBorderColourProperty, value);
    }

    /// <summary>Gets or sets the source of the image shown on the dial.</summary>
    [Description("Gets/Sets the Gauge image source")]
    [Category("CrissCross Image")]
    public ImageSource? ImageSource
    {
        get => (ImageSource?)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }

    /// <summary>Gets or sets the lower limit of the scale. The default is zero.</summary>
    [Description("Gets/Sets the Minimum Value")]
    [Category("CrissCross Important")]
    public double MinValue
    {
        get => (double)GetValue(MinValueProperty);
        set => SetValue(MinValueProperty, value);
    }

    /// <summary>Gets or sets the inclusive upper bound for the optimal range.</summary>
    /// <remarks>The gauge draws only the part that lies on the scale. The property keeps the value that was set.</remarks>
    [Description("Gets/Sets the Optimal range end value")]
    [Category("CrissCross Important")]
    public double OptimalRangeEndValue
    {
        get => (double)GetValue(OptimalRangeEndValueProperty);
        set => SetValue(OptimalRangeEndValueProperty, value);
    }

    /// <summary>Gets or sets the inclusive lower bound for the optimal range.</summary>
    /// <remarks>The gauge draws only the part that lies on the scale. The property keeps the value that was set.</remarks>
    [Description("Gets/Sets the Optimal Range Start Value")]
    [Category("CrissCross Important")]
    public double OptimalRangeStartValue
    {
        get => (double)GetValue(OptimalRangeStartValueProperty);
        set => SetValue(OptimalRangeStartValueProperty, value);
    }

    /// <summary>Gets or sets the size of the cap over the pointer pivot.</summary>
    /// <value>The width and height of the cap in device-independent units.</value>
    [Description("Gets/Sets the Pointer cap radius")]
    [Category("CrissCross Pointer")]
    public double PointerCapRadius
    {
        get => (double)GetValue(PointerCapRadiusProperty);
        set => SetValue(PointerCapRadiusProperty, value);
    }

    /// <summary>Gets or sets the distance from the dial center down to the light that shows the current range.</summary>
    [Description("Gets/Sets the Range Indicator Light offset")]
    [Category("CrissCross")]
    public double RangeIndicatorLightOffset
    {
        get => (double)GetValue(RangeIndicatorLightOffsetProperty);
        set => SetValue(RangeIndicatorLightOffsetProperty, value);
    }

    /// <summary>Gets or sets the brush used for both scale ticks and their labels.</summary>
    /// <value>The brush, or null to use the foreground of the gauge.</value>
    [Description("Gets/Sets the Scale Label Foreground")]
    public Brush? ScaleForeground
    {
        get => (Brush?)GetValue(ScaleForegroundProperty);
        set => SetValue(ScaleForegroundProperty, value);
    }

    /// <summary>Gets the reading as text, with the requested number of decimal places.</summary>
    public string ValueText
    {
        get => (string)GetValue(ValueTextProperty);
        private set => SetValue(ValueTextProperty, value);
    }

    /// <summary>Gets or sets the brush behind the numerical reading.</summary>
    public Brush? ValueBackground
    {
        get => (Brush?)GetValue(ValueBackgroundProperty);
        set => SetValue(ValueBackgroundProperty, value);
    }
}
