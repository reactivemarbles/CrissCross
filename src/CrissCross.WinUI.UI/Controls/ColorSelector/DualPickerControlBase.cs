// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Tracks a secondary color and a hint color alongside the main picker color.</summary>
/// <seealso cref="PickerControlBase" />
/// <seealso cref="ISecondColorStorage" />
/// <seealso cref="IHintColorStateStorage" />
[DebuggerDisplay("DualPickerControlBase: {SecondaryColor}")]
public partial class DualPickerControlBase : PickerControlBase, ISecondColorStorage, IHintColorStateStorage
{
    /// <summary>Property for <see cref="SecondColorState"/>.</summary>
    public static readonly DependencyProperty SecondColorStateProperty = DependencyProperty.Register(
        nameof(SecondColorState),
        typeof(ColorState),
        typeof(DualPickerControlBase),
        new(
            new ColorState(new(1, 1, 1), 1, new(0, 0, 1), new(0, 0, 1)),
            static (d, e) => ((DualPickerControlBase)d).OnSecondColorStateChanged((ColorState)e.OldValue)));

    /// <summary>Property for <see cref="SecondaryColor"/>.</summary>
    public static readonly DependencyProperty SecondaryColorProperty = DependencyProperty.Register(
        nameof(SecondaryColor),
        typeof(Color),
        typeof(DualPickerControlBase),
        new(Colors.White, static (d, e) => ((DualPickerControlBase)d).OnSecondaryColorChanged((Windows.UI.Color)e.NewValue)));

    /// <summary>Property for <see cref="HintColorState"/>.</summary>
    public static readonly DependencyProperty HintColorStateProperty = DependencyProperty.Register(
        nameof(HintColorState),
        typeof(ColorState),
        typeof(DualPickerControlBase),
        new(
            new ColorState(new(0, 0, 0), 0, new(0, 0, 0), new(0, 0, 0)),
            static (d, e) => ((DualPickerControlBase)d).OnHintColorStateChanged((ColorState)e.OldValue)));

    /// <summary>Property for <see cref="HintColor"/>.</summary>
    public static readonly DependencyProperty HintColorProperty = DependencyProperty.Register(
        nameof(HintColor),
        typeof(Color),
        typeof(DualPickerControlBase),
        new(Colors.Transparent, static (d, e) => ((DualPickerControlBase)d).OnHintColorChanged((Windows.UI.Color)e.NewValue)));

    /// <summary>Property for <see cref="UseHintColor"/>.</summary>
    public static readonly DependencyProperty UseHintColorProperty = DependencyProperty.Register(
        nameof(UseHintColor),
        typeof(bool),
        typeof(DualPickerControlBase),
        new(false, static (d, _) => ((DualPickerControlBase)d).OnUseHintColorChanged()));

    /// <summary>Gets or sets the full picker state for the secondary color.</summary>
    /// <value>The color channels and opacity for the secondary swatch. The default is opaque white.</value>
    public ColorState SecondColorState
    {
        get => (ColorState)GetValue(SecondColorStateProperty);
        set => SetValue(SecondColorStateProperty, value);
    }

    /// <summary>Gets or sets the secondary color object that reports channel changes.</summary>
    public NotifyableColor SecondColor
    {
        get => field ??= new(new SecondColorDecorator(this));
        set;
    }

    /// <summary>Gets or sets the secondary color for binding from other controls.</summary>
    /// <value>The color. Assigning it updates the notifying color's channels. The default is white.</value>
    public Windows.UI.Color SecondaryColor
    {
        get => (Windows.UI.Color)GetValue(SecondaryColorProperty);
        set => SetValue(SecondaryColorProperty, value);
    }

    /// <summary>Gets or sets the full picker state for the hint color.</summary>
    /// <value>The color channels and opacity for the hint swatch. The default has zero opacity.</value>
    public ColorState HintColorState
    {
        get => (ColorState)GetValue(HintColorStateProperty);
        set => SetValue(HintColorStateProperty, value);
    }

    /// <summary>Gets or sets the hint color object that reports channel changes.</summary>
    public NotifyableColor HintNotifyableColor
    {
        get => field ??= new(new HintColorDecorator(this));
        set;
    }

    /// <summary>Gets or sets the hint color for binding from other controls.</summary>
    /// <value>The color. Assigning it updates the notifying color's channels. The default is transparent.</value>
    public Windows.UI.Color HintColor
    {
        get => (Windows.UI.Color)GetValue(HintColorProperty);
        set => SetValue(HintColorProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the display shows the optional hint swatch.</summary>
    /// <value>True to show the hint swatch in the color display; otherwise, false. The default is false.</value>
    public bool UseHintColor
    {
        get => (bool)GetValue(UseHintColorProperty);
        set => SetValue(UseHintColorProperty, value);
    }

    /// <summary>Exchanges the full states of the main and secondary colors. The hint color stays the same.</summary>
    public void SwapColors() => (SecondColorState, ColorState) = (ColorState, SecondColorState);

    /// <summary>Copies the full hint color state to the main color.</summary>
    public void SetMainColorFromHintColor() => ColorState = HintColorState;

    /// <summary>Runs after <see cref="UseHintColor"/> changes.</summary>
    protected virtual void OnUseHintColorChanged()
    {
    }

    /// <summary>Reports component changes of the secondary color, and then the color itself.</summary>
    /// <param name="oldState">The state before the change.</param>
    private void OnSecondColorStateChanged(ColorState oldState)
    {
        SecondColor.UpdateEverything(oldState);
        SecondaryColor = PickerColors.ToColor(SecondColorState);
    }

    /// <summary>Copies a secondary color that the application sets to its state.</summary>
    /// <param name="color">The new color.</param>
    private void OnSecondaryColorChanged(Windows.UI.Color color)
    {
        if (color == PickerColors.ToColor(SecondColorState))
        {
            return;
        }

        SecondColorState = PickerColors.WithColor(SecondColorState, color);
    }

    /// <summary>Reports component changes of the hint color, and then the color itself.</summary>
    /// <param name="oldState">The state before the change.</param>
    private void OnHintColorStateChanged(ColorState oldState)
    {
        HintNotifyableColor.UpdateEverything(oldState);
        HintColor = PickerColors.ToColor(HintColorState);
    }

    /// <summary>Copies a hint color that the application sets to its state.</summary>
    /// <param name="color">The new color.</param>
    private void OnHintColorChanged(Windows.UI.Color color)
    {
        // Transparent white and the transparent black of the default state look the same, but the channels must follow the color.
        if (color == PickerColors.ToColor(HintColorState))
        {
            return;
        }

        HintColorState = PickerColors.WithColor(HintColorState, color);
    }
}
