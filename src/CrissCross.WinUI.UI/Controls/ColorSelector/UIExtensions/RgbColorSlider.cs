// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>Shows a color gradient for opacity or for the red, green, and blue (RGB) components.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class RgbColorSlider : PreviewColorSlider
{
    /// <summary>Identifies the dependency property for <see cref="SliderArgbType"/>.</summary>
    public static readonly DependencyProperty SliderArgbTypeProperty = DependencyProperty.Register(
        nameof(SliderArgbType),
        typeof(string),
        typeof(RgbColorSlider),
        new(string.Empty, ColorStateChangedCallback));

    /// <summary>Initializes a new instance of the <see cref="RgbColorSlider"/> class.</summary>
    public RgbColorSlider() => DefaultStyleKey = typeof(RgbColorSlider);

    /// <summary>Gets or sets the component that varies across the slider's color gradient.</summary>
    /// <value>Use <c>A</c> for opacity, <c>R</c> for red, <c>G</c> for green, or <c>B</c> for blue. Other values show the current color only.</value>
    public string SliderArgbType
    {
        get => (string)GetValue(SliderArgbTypeProperty);
        set => SetValue(SliderArgbTypeProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Builds a preview color by replacing one component.</summary>
    /// <param name="state">The current color.</param>
    /// <param name="component">The component to replace.</param>
    /// <param name="value">The replacement from 0 to 1.</param>
    /// <returns>The preview with the other components unchanged, or the current color if no component matches.</returns>
    internal static Color GetPreview(ColorState state, string component, double value) => component switch
    {
        "A" => PickerColors.ToColor(value, new(state.RGB_R, state.RGB_G, state.RGB_B)),
        "R" => PickerColors.ToColor(state.A, new(value, state.RGB_G, state.RGB_B)),
        "G" => PickerColors.ToColor(state.A, new(state.RGB_R, value, state.RGB_B)),
        "B" => PickerColors.ToColor(state.A, new(state.RGB_R, state.RGB_G, value)),
        _ => PickerColors.ToColor(state),
    };

    /// <inheritdoc />
    protected override void GenerateBackground() => ShowPreview(
    [
        GetPreview(CurrentColorState, SliderArgbType, 0D),
        GetPreview(CurrentColorState, SliderArgbType, 1D),
    ]);
}
