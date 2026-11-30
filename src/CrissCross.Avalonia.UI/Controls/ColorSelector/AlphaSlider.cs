// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A slider for adjusting the alpha, or opacity, of a color. Its range is 0 (transparent) to 1 (opaque).</summary>
[System.Diagnostics.DebuggerDisplay("AlphaSlider: {Color}")]
public class AlphaSlider : RangeBase
{
    /// <summary>Identifies the <see cref="Color"/> styled property. The default value is red.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<AlphaSlider, Color>(nameof(Color), Colors.Red);

    /// <summary>Identifies the <see cref="Alpha"/> styled property. The default value is 1.</summary>
    public static readonly StyledProperty<double> AlphaProperty =
        AvaloniaProperty.Register<AlphaSlider, double>(nameof(Alpha), 1.0);

    /// <summary>Initializes static members of the <see cref="AlphaSlider"/> class. It sets the range to 0 to 1 and links the value to the alpha.</summary>
    static AlphaSlider()
    {
        MinimumProperty.OverrideDefaultValue<AlphaSlider>(0.0);
        MaximumProperty.OverrideDefaultValue<AlphaSlider>(1.0);
        _ = ValueProperty.Changed.AddClassHandler<AlphaSlider>(static (x, _) => x.OnValueChanged());
        _ = AlphaProperty.Changed.AddClassHandler<AlphaSlider>(static (x, e) => x.OnAlphaChanged(e));
    }

    /// <summary>Gets or sets the base color, without alpha, that the slider is adjusting. The default is red.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets or sets the alpha value, from 0.0 (transparent) to 1.0 (opaque). A change to it or to the slider value updates the other.</summary>
    public double Alpha
    {
        get => GetValue(AlphaProperty);
        set => SetValue(AlphaProperty, value);
    }

    /// <summary>Copies the slider value to <see cref="Alpha"/>.</summary>
    private void OnValueChanged() => Alpha = Value;

    /// <summary>Copies a new alpha to the slider value.</summary>
    /// <param name="e">The change data, whose new value is the new alpha.</param>
    private void OnAlphaChanged(AvaloniaPropertyChangedEventArgs e) => Value = (double)e.NewValue!;
}
