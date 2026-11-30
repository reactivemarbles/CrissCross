// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>Shows a color gradient for a hue, saturation, or lightness (HSL) component.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class HslColorSlider : PreviewColorSlider
{
    /// <summary>Identifies the dependency property for <see cref="SliderHslType"/>.</summary>
    public static readonly DependencyProperty SliderHslTypeProperty = DependencyProperty.Register(
        nameof(SliderHslType),
        typeof(string),
        typeof(HslColorSlider),
        new(string.Empty));

    /// <summary>Gets or sets the component that varies across the slider's color gradient.</summary>
    /// <value>Use <c>H</c> for hue, <c>S</c> for saturation, or <c>L</c> for lightness. Other values show the current color only.</value>
    public string SliderHslType
    {
        get => (string)GetValue(SliderHslTypeProperty);
        set => SetValue(SliderHslTypeProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void GenerateBackground()
    {
        if (SliderHslType == "H")
        {
            var colorStart = GetColorForSelectedArgb(MinimumHueDegrees);
            var colorEnd = GetColorForSelectedArgb(FullHueDegrees);
            LeftCapColor.Color = colorStart;
            RightCapColor.Color = colorEnd;
            SetBackgroundGradient([
                new GradientStop(colorStart, 0),
                new GradientStop(GetColorForSelectedArgb(YellowHueDegrees), YellowGradientOffset),
                new GradientStop(GetColorForSelectedArgb(GreenHueDegrees), GreenGradientOffset),
                new GradientStop(GetColorForSelectedArgb(CyanHueDegrees), CyanGradientOffset),
                new GradientStop(GetColorForSelectedArgb(BlueHueDegrees), BlueGradientOffset),
                new GradientStop(GetColorForSelectedArgb(MagentaHueDegrees), MagentaGradientOffset),
                new GradientStop(colorEnd, 1),]);
            return;
        }

        if (SliderHslType == "L")
        {
            var colorStart = GetColorForSelectedArgb(MinimumColorChannelValue);
            var colorEnd = GetColorForSelectedArgb(MaximumColorChannelValue);
            LeftCapColor.Color = colorStart;
            RightCapColor.Color = colorEnd;
            SetBackgroundGradient([
                new GradientStop(colorStart, 0),
                new GradientStop(GetColorForSelectedArgb(MidpointColorChannelValue), CyanGradientOffset),
                new GradientStop(colorEnd, 1),]);
            return;
        }

        var fallbackColorStart = GetColorForSelectedArgb(MinimumColorChannelValue);
        var fallbackColorEnd = GetColorForSelectedArgb(MaximumColorChannelValue);
        LeftCapColor.Color = fallbackColorStart;
        RightCapColor.Color = fallbackColorEnd;
        SetBackgroundGradient([new GradientStop(fallbackColorStart, 0.0), new GradientStop(fallbackColorEnd, 1)]);
    }

    /// <summary>Builds a preview color by replacing one HSL component.</summary>
    /// <param name="value">A hue angle in degrees, or a byte from 0 to 255 for saturation or lightness.</param>
    /// <returns>The preview with unchanged opacity, or the current color when no component matches.</returns>
    private Color GetColorForSelectedArgb(int value)
    {
        switch (SliderHslType)
        {
            case "H":
            {
                var rgbtuple = ColorSpaceHelper.HslToRgb(value, CurrentColorState.HSL_S, CurrentColorState.HSL_L);
                return Color.FromArgb(
                    (byte)(CurrentColorState.A * ColorChannelScale),
                    (byte)(rgbtuple.Item1 * ColorChannelScale),
                    (byte)(rgbtuple.Item2 * ColorChannelScale),
                    (byte)(rgbtuple.Item3 * ColorChannelScale));
            }

            case "S":
            {
                var rgbtuple = ColorSpaceHelper.HslToRgb(
                    CurrentColorState.HSL_H,
                    value / ColorChannelScale,
                    CurrentColorState.HSL_L);
                return Color.FromArgb(
                    (byte)(CurrentColorState.A * ColorChannelScale),
                    (byte)(rgbtuple.Item1 * ColorChannelScale),
                    (byte)(rgbtuple.Item2 * ColorChannelScale),
                    (byte)(rgbtuple.Item3 * ColorChannelScale));
            }

            case "L":
            {
                var rgbtuple = ColorSpaceHelper.HslToRgb(
                    CurrentColorState.HSL_H,
                    CurrentColorState.HSL_S,
                    value / ColorChannelScale);
                return Color.FromArgb(
                    (byte)(CurrentColorState.A * ColorChannelScale),
                    (byte)(rgbtuple.Item1 * ColorChannelScale),
                    (byte)(rgbtuple.Item2 * ColorChannelScale),
                    (byte)(rgbtuple.Item3 * ColorChannelScale));
            }

            default:
                return Color.FromArgb(
                    (byte)(CurrentColorState.A * ColorChannelScale),
                    (byte)(CurrentColorState.RGB_R * ColorChannelScale),
                    (byte)(CurrentColorState.RGB_G * ColorChannelScale),
                    (byte)(CurrentColorState.RGB_B * ColorChannelScale));
        }
    }
}
