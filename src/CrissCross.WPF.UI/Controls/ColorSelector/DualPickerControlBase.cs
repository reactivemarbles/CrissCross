// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Tracks a secondary color and a hint color alongside the main picker color.</summary>
/// <seealso cref="PickerControlBase" />
/// <seealso cref="ISecondColorStorage" />
/// <seealso cref="IHintColorStateStorage" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DualPickerControlBase : PickerControlBase, ISecondColorStorage, IHintColorStateStorage
{
    /// <summary>Property for <see cref="SecondColorState"/>.</summary>
    public static readonly DependencyProperty SecondColorStateProperty = DependencyProperty.Register(
        nameof(SecondColorState),
        typeof(ColorState),
        typeof(DualPickerControlBase),
        new(
            new ColorState(new(1, 1, 1), 1, new(0, 0, 1), new(0, 0, 1)),
            OnSecondColorStatePropertyChange));

    /// <summary>Property for <see cref="SecondaryColor"/>.</summary>
    public static readonly DependencyProperty SecondaryColorProperty = DependencyProperty.Register(
        nameof(SecondaryColor),
        typeof(Color),
        typeof(DualPickerControlBase),
        new(Colors.White, OnSecondaryColorPropertyChange));

    /// <summary>Property for <see cref="HintColorState"/>.</summary>
    public static readonly DependencyProperty HintColorStateProperty = DependencyProperty.Register(
        nameof(HintColorState),
        typeof(ColorState),
        typeof(DualPickerControlBase),
        new(
            new ColorState(new(0, 0, 0), 0, new(0, 0, 0), new(0, 0, 0)),
            OnHintColorStatePropertyChange));

    /// <summary>Property for <see cref="HintColor"/>.</summary>
    public static readonly DependencyProperty HintColorProperty = DependencyProperty.Register(
        nameof(HintColor),
        typeof(Color),
        typeof(DualPickerControlBase),
        new(Colors.Transparent, OnHintColorPropertyChanged));

    /// <summary>Property for <see cref="UseHintColor"/>.</summary>
    public static readonly DependencyProperty UseHintColorProperty = DependencyProperty.Register(
        nameof(UseHintColor),
        typeof(bool),
        typeof(DualPickerControlBase),
        new(false));

    /// <summary>Connects the secondary color's change notifications to the picker state.</summary>
    private SecondColorDecorator _secondColorDecorator = null!;

    /// <summary>Connects the hint color's change notifications to the picker state.</summary>
    private HintColorDecorator _hintColorDecorator = null!;

    /// <summary>Skips notifications that would write the secondary color back to its dependency property.</summary>
    private bool _ignoreSecondaryColorChange;

    /// <summary>Skips the secondary dependency property callback while the notifying color writes to it.</summary>
    private bool _ignoreSecondaryColorPropertyChange;

    /// <summary>Skips notifications that would write the hint color back to its dependency property.</summary>
    private bool _ignoreHintNotifyableColorChange;

    /// <summary>Skips the hint dependency property callback while the notifying color writes to it.</summary>
    private bool _ignoreHintColorPropertyChange;

    /// <summary>Gets or sets the full picker state for the secondary color.</summary>
    /// <value>The color channels and opacity for the secondary swatch. The default is opaque white.</value>
    public ColorState SecondColorState
    {
        get => (ColorState)GetValue(SecondColorStateProperty);
        set => SetValue(SecondColorStateProperty, value);
    }

    /// <summary>Gets or sets the secondary color object that reports channel changes.</summary>
    public NotifyableColor SecondColor { get; set; } = null!;

    /// <summary>Gets or sets the secondary color for binding from other controls.</summary>
    /// <value>The WPF color. Assigning it updates the notifying color's channels. The default is white.</value>
    public Color SecondaryColor
    {
        get => (Color)GetValue(SecondaryColorProperty);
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
    public NotifyableColor HintNotifyableColor { get; set; } = null!;

    /// <summary>Gets or sets the hint color for binding from other controls.</summary>
    /// <value>The WPF color. Assigning it updates the notifying color's channels. The default is transparent.</value>
    public Color HintColor
    {
        get => (Color)GetValue(HintColorProperty);
        set => SetValue(HintColorProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the display shows the optional hint swatch.</summary>
    /// <value>True to show the hint swatch in the color display; otherwise, false. The default is false.</value>
    public bool UseHintColor
    {
        get => (bool)GetValue(UseHintColorProperty);
        set => SetValue(UseHintColorProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Exchanges the full states of the main and secondary colors. The hint color stays the same.</summary>
    public void SwapColors() => (SecondColorState, ColorState) = (ColorState, SecondColorState);

    /// <summary>Copies the full hint color state to the main color.</summary>
    public void SetMainColorFromHintColor() => ColorState = HintColorState;

    /// <summary>Notifies bindings that the secondary color state has changed.</summary>
    /// <param name="d">The picker whose secondary state changed.</param>
    /// <param name="args">The property change containing the old state for comparison.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnSecondColorStatePropertyChange(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        ((DualPickerControlBase)d).SecondColor.UpdateEverything((ColorState)args.OldValue);

    /// <summary>Notifies bindings that the hint color state has changed.</summary>
    /// <param name="d">The picker whose hint state changed.</param>
    /// <param name="args">The property change containing the old state for comparison.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnHintColorStatePropertyChange(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        ((DualPickerControlBase)d).HintNotifyableColor.UpdateEverything((ColorState)args.OldValue);

    /// <summary>Copies the new hint color into the notifying color's channels without writing it back.</summary>
    /// <param name="d">The picker whose hint color changed.</param>
    /// <param name="args">The property change containing the new color.</param>
    private static void OnHintColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var sender = (DualPickerControlBase)d;
        var newValue = (Color)args.NewValue;
        if (sender._ignoreHintColorPropertyChange)
        {
            return;
        }

        sender._ignoreHintNotifyableColorChange = true;
        sender.HintNotifyableColor.A = newValue.A;
        sender.HintNotifyableColor.RGB_R = newValue.R;
        sender.HintNotifyableColor.RGB_G = newValue.G;
        sender.HintNotifyableColor.RGB_B = newValue.B;
        sender._ignoreHintNotifyableColorChange = false;
    }

    /// <summary>Copies the new secondary color into the notifying color's channels without writing it back.</summary>
    /// <param name="d">The picker whose secondary color changed.</param>
    /// <param name="args">The property change containing the new color.</param>
    private static void OnSecondaryColorPropertyChange(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var sender = (DualPickerControlBase)d;
        if (sender._ignoreSecondaryColorPropertyChange)
        {
            return;
        }

        var newValue = (Color)args.NewValue;
        sender._ignoreSecondaryColorChange = true;
        sender.SecondColor.A = newValue.A;
        sender.SecondColor.RGB_R = newValue.R;
        sender.SecondColor.RGB_G = newValue.G;
        sender.SecondColor.RGB_B = newValue.B;
        sender._ignoreSecondaryColorChange = false;
    }
}
