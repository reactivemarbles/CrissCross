// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>Shows a color gradient for a hue, saturation, or value (HSV) component.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class HsvColorSlider : PreviewColorSlider
{
    /// <summary>Identifies the dependency property for <see cref="SliderHsvType"/>.</summary>
    public static readonly DependencyProperty SliderHsvTypeProperty = DependencyProperty.Register(
        nameof(SliderHsvType),
        typeof(string),
        typeof(HsvColorSlider),
        new(string.Empty, ColorStateChangedCallback));

    /// <summary>The angle of the full color wheel.</summary>
    private const double FullHueDegrees = 360D;

    /// <summary>Initializes a new instance of the <see cref="HsvColorSlider"/> class.</summary>
    public HsvColorSlider() => DefaultStyleKey = typeof(HsvColorSlider);

    /// <summary>Gets or sets the component that varies across the slider's color gradient.</summary>
    /// <value>Use <c>H</c> for hue, <c>S</c> for saturation, or <c>V</c> for value. Other values show the current color only.</value>
    public string SliderHsvType
    {
        get => (string)GetValue(SliderHsvTypeProperty);
        set => SetValue(SliderHsvTypeProperty, value);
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
        "H" => PickerColors.ToColor(state.A, ColorSpaceHelper.HsvToRgb(value * FullHueDegrees, state.HSV_S, state.HSV_V)),
        "S" => PickerColors.ToColor(state.A, ColorSpaceHelper.HsvToRgb(state.HSV_H, value, state.HSV_V)),
        "V" => PickerColors.ToColor(state.A, ColorSpaceHelper.HsvToRgb(state.HSV_H, state.HSV_S, value)),
        _ => PickerColors.ToColor(state),
    };

    /// <summary>Counts the gradient sections that a component needs.</summary>
    /// <param name="component">The component that the slider edits.</param>
    /// <returns>One section between each pair of main hues, and a single section for other components.</returns>
    internal static int GetSectionCount(string component) => component == "H" ? HueSectionCount : 1;

    /// <inheritdoc />
    protected override void GenerateBackground()
    {
        var sections = GetSectionCount(SliderHsvType);
        var colors = new Color[sections + 1];
        for (var index = 0; index < colors.Length; index++)
        {
            colors[index] = GetPreview(CurrentColorState, SliderHsvType, index / (double)sections);
        }

        ShowPreview(colors);
    }
}
