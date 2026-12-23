// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A slider for selecting a hue from 0 to 360 degrees. A hue is a position on the colour wheel.</summary>
[System.Diagnostics.DebuggerDisplay("HueSlider: {SelectedHue}")]
public class HueSlider : RangeBase
{
    /// <summary>Identifies the <see cref="SelectedHue"/> styled property.</summary>
    public static readonly StyledProperty<double> SelectedHueProperty =
        AvaloniaProperty.Register<HueSlider, double>(nameof(SelectedHue), 0.0);

    /// <summary>Identifies the <see cref="SelectedColor"/> styled property.</summary>
    public static readonly StyledProperty<Color> SelectedColorProperty =
        AvaloniaProperty.Register<HueSlider, Color>(nameof(SelectedColor), Colors.Red);

    /// <summary>
    /// Initializes static members of the <see cref="HueSlider"/> class.
    /// It sets the default range to 0 to 360 and keeps the value, hue and colour in step.
    /// </summary>
    static HueSlider()
    {
        const double hueDegrees = 360.0;

        MinimumProperty.OverrideDefaultValue<HueSlider>(0.0);
        MaximumProperty.OverrideDefaultValue<HueSlider>(hueDegrees);
        _ = ValueProperty.Changed.AddClassHandler<HueSlider>(static (x, _) => x.SelectedHue = x.Value);
        _ = SelectedHueProperty.Changed.AddClassHandler<HueSlider>(static (x, _) => x.OnSelectedHueChanged());
    }

    /// <summary>
    /// Gets or sets the selected hue, in degrees from 0 to 360. The default is 0.
    /// It stays in step with the slider value, so the slider limits also apply to it.
    /// </summary>
    public double SelectedHue
    {
        get => GetValue(SelectedHueProperty);
        set => SetValue(SelectedHueProperty, value);
    }

    /// <summary>
    /// Gets or sets the colour for the selected hue, at full saturation and half lightness. The default is red.
    /// The control updates it when the hue changes. Setting it does not change the hue.
    /// </summary>
    public Color SelectedColor
    {
        get => GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Copies the new hue to the slider value, takes back the value the slider limits allow, and updates the colour.</summary>
    private void OnSelectedHueChanged()
    {
        const double halfLightness = 0.5;

        Value = SelectedHue;
        SelectedHue = Value;
        SelectedColor = new HslColor(1, SelectedHue, 1, halfLightness).ToRgb();
    }
}
