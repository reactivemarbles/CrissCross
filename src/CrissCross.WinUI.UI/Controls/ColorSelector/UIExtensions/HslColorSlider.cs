// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>Shows a color gradient for a hue, saturation, or lightness (HSL) component.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class HslColorSlider : PreviewColorSlider
{
    /// <summary>Identifies the dependency property for <see cref="SliderHslType"/>.</summary>
    public static readonly DependencyProperty SliderHslTypeProperty = DependencyProperty.Register(
        nameof(SliderHslType),
        typeof(string),
        typeof(HslColorSlider),
        new(string.Empty, ColorStateChangedCallback));

    /// <summary>The angle of the full color wheel.</summary>
    private const double FullHueDegrees = 360D;

    /// <summary>The number of gradient sections from black through the pure color to white.</summary>
    private const int LightnessSectionCount = 2;

    /// <summary>Initializes a new instance of the <see cref="HslColorSlider"/> class.</summary>
    public HslColorSlider() => DefaultStyleKey = typeof(HslColorSlider);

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

    /// <summary>Builds a preview color by replacing one component.</summary>
    /// <param name="state">The current color.</param>
    /// <param name="component">The component to replace.</param>
    /// <param name="value">The replacement from 0 to 1. For the hue, 1 is the full circle.</param>
    /// <returns>The preview with unchanged opacity, or the current color when no component matches.</returns>
    internal static Color GetPreview(ColorState state, string component, double value) => component switch
    {
        "H" => PickerColors.ToColor(state.A, ColorSpaceHelper.HslToRgb(value * FullHueDegrees, state.HSL_S, state.HSL_L)),
        "S" => PickerColors.ToColor(state.A, ColorSpaceHelper.HslToRgb(state.HSL_H, value, state.HSL_L)),
        "L" => PickerColors.ToColor(state.A, ColorSpaceHelper.HslToRgb(state.HSL_H, state.HSL_S, value)),
        _ => PickerColors.ToColor(state),
    };

    /// <summary>Counts the gradient sections that a component needs.</summary>
    /// <param name="component">The component that the slider edits.</param>
    /// <returns>One section between each pair of main hues, two for lightness because the pure color is in the middle, and one for others.</returns>
    internal static int GetSectionCount(string component) => component switch
    {
        "H" => HueSectionCount,
        "L" => LightnessSectionCount,
        _ => 1,
    };

    /// <inheritdoc />
    protected override void GenerateBackground()
    {
        var sections = GetSectionCount(SliderHslType);
        var colors = new Color[sections + 1];
        for (var index = 0; index < colors.Length; index++)
        {
            colors[index] = GetPreview(CurrentColorState, SliderHslType, index / (double)sections);
        }

        ShowPreview(colors);
    }
}
