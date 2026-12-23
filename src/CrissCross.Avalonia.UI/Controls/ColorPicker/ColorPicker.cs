// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control that lets a user pick a color using red, green, blue and alpha sliders with a color preview. Alpha is opacity.</summary>
[System.Diagnostics.DebuggerDisplay("ColorPicker: {Color}")]
public class ColorPicker : TemplatedControl
{
    /// <summary>Identifies the <see cref="Color"/> styled property. The default value is red.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<ColorPicker, Color>(nameof(Color), Colors.Red);

    /// <summary>Identifies the <see cref="Red"/> styled property. The default value is 255.</summary>
    public static readonly StyledProperty<byte> RedProperty =
        AvaloniaProperty.Register<ColorPicker, byte>(nameof(Red), 255);

    /// <summary>Identifies the <see cref="Green"/> styled property. The default value is 0.</summary>
    public static readonly StyledProperty<byte> GreenProperty =
        AvaloniaProperty.Register<ColorPicker, byte>(nameof(Green), 0);

    /// <summary>Identifies the <see cref="Blue"/> styled property. The default value is 0.</summary>
    public static readonly StyledProperty<byte> BlueProperty =
        AvaloniaProperty.Register<ColorPicker, byte>(nameof(Blue), 0);

    /// <summary>Identifies the <see cref="Alpha"/> styled property. The default value is 255.</summary>
    public static readonly StyledProperty<byte> AlphaProperty =
        AvaloniaProperty.Register<ColorPicker, byte>(nameof(Alpha), 255);

    /// <summary>Identifies the <see cref="IsAlphaEnabled"/> styled property. The default value is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool> IsAlphaEnabledProperty =
        AvaloniaProperty.Register<ColorPicker, bool>(nameof(IsAlphaEnabled), true);

    /// <summary>Identifies the <see cref="HexValue"/> styled property. The registered default is <c>#FF0000</c>.</summary>
    public static readonly StyledProperty<string> HexValueProperty =
        AvaloniaProperty.Register<ColorPicker, string>(nameof(HexValue), "#FF0000");

    /// <summary>Set while the control updates its own values, so that those changes do not start another update.</summary>
    private bool _isUpdating;

    /// <summary>The red slider from the control template (<c>PART_RedSlider</c>), or <see langword="null"/> when there is none.</summary>
    private global::Avalonia.Controls.Slider? _redSlider;

    /// <summary>The green slider from the control template (<c>PART_GreenSlider</c>), or <see langword="null"/> when there is none.</summary>
    private global::Avalonia.Controls.Slider? _greenSlider;

    /// <summary>The blue slider from the control template (<c>PART_BlueSlider</c>), or <see langword="null"/> when there is none.</summary>
    private global::Avalonia.Controls.Slider? _blueSlider;

    /// <summary>The alpha slider from the control template (<c>PART_AlphaSlider</c>), or <see langword="null"/> when there is none.</summary>
    private global::Avalonia.Controls.Slider? _alphaSlider;

    /// <summary>The preview border from the control template (<c>PART_ColorPreview</c>), or <see langword="null"/> when there is none.</summary>
    private global::Avalonia.Controls.Border? _colorPreview;

    /// <summary>The hex text box from the control template (<c>PART_HexTextBox</c>), or <see langword="null"/> when there is none.</summary>
    private global::Avalonia.Controls.TextBox? _hexTextBox;

    /// <summary>Initializes a new instance of the <see cref="ColorPicker"/> class. The color starts as opaque red.</summary>
    public ColorPicker() => ShowColor(Color);

    /// <summary>Gets or sets the selected color. Setting it also updates the red, green, blue and alpha values and the hex text.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets or sets the red component of the color (0-255).</summary>
    public byte Red
    {
        get => GetValue(RedProperty);
        set => SetValue(RedProperty, value);
    }

    /// <summary>Gets or sets the green component of the color (0-255).</summary>
    public byte Green
    {
        get => GetValue(GreenProperty);
        set => SetValue(GreenProperty, value);
    }

    /// <summary>Gets or sets the blue component of the color (0-255).</summary>
    public byte Blue
    {
        get => GetValue(BlueProperty);
        set => SetValue(BlueProperty, value);
    }

    /// <summary>Gets or sets the alpha component of the color (0-255).</summary>
    public byte Alpha
    {
        get => GetValue(AlphaProperty);
        set => SetValue(AlphaProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether alpha editing is enabled. It also decides whether the hex text includes alpha.</summary>
    /// <remarks>Changing this value rebuilds <see cref="HexValue"/>. The default is <see langword="true"/>.</remarks>
    public bool IsAlphaEnabled
    {
        get => GetValue(IsAlphaEnabledProperty);
        set => SetValue(IsAlphaEnabledProperty, value);
    }

    /// <summary>Gets the current color as hex text: <c>#AARRGGBB</c> when alpha is enabled, otherwise <c>#RRGGBB</c>.</summary>
    public string HexValue
    {
        get => GetValue(HexValueProperty);
        private set => SetValue(HexValueProperty, value);
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change is null || _isUpdating)
        {
            return;
        }

        if (change.Property == ColorProperty || change.Property == IsAlphaEnabledProperty)
        {
            ShowColor(Color);
        }
        else if (change.Property == RedProperty
                 || change.Property == GreenProperty
                 || change.Property == BlueProperty
                 || change.Property == AlphaProperty)
        {
            ShowColor(new(Alpha, Red, Green, Blue));
        }
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (e is null)
        {
            return;
        }

        foreach (var slider in (ReadOnlySpan<global::Avalonia.Controls.Slider?>)[_redSlider, _greenSlider, _blueSlider, _alphaSlider])
        {
            slider?.PropertyChanged -= OnSliderValueChanged;
        }

        _redSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_RedSlider");
        _greenSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_GreenSlider");
        _blueSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_BlueSlider");
        _alphaSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_AlphaSlider");
        _colorPreview = e.NameScope.Find<global::Avalonia.Controls.Border>("PART_ColorPreview");
        _hexTextBox = e.NameScope.Find<global::Avalonia.Controls.TextBox>("PART_HexTextBox");

        ShowColor(Color);

        foreach (var slider in (ReadOnlySpan<global::Avalonia.Controls.Slider?>)[_redSlider, _greenSlider, _blueSlider, _alphaSlider])
        {
            slider?.PropertyChanged += OnSliderValueChanged;
        }
    }

    /// <summary>Reads a channel of the color from its slider.</summary>
    /// <param name="slider">The slider, or <see langword="null"/> when the template has none.</param>
    /// <param name="current">The value to use when there is no slider.</param>
    /// <returns>The nearest whole channel value.</returns>
    private static byte ReadChannel(global::Avalonia.Controls.Slider? slider, byte current) =>
        slider is null ? current : (byte)Math.Clamp(Math.Round(slider.Value), byte.MinValue, byte.MaxValue);

    /// <summary>When a template slider moves, shows the color of all the sliders.</summary>
    /// <param name="sender">The slider that raised the change.</param>
    /// <param name="e">The property change data. Changes other than the slider value are ignored.</param>
    private void OnSliderValueChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != RangeBase.ValueProperty || _isUpdating)
        {
            return;
        }

        ShowColor(
            new(
                ReadChannel(_alphaSlider, Alpha),
                ReadChannel(_redSlider, Red),
                ReadChannel(_greenSlider, Green),
                ReadChannel(_blueSlider, Blue)));
    }

    /// <summary>Copies a color to every property and template part that shows it.</summary>
    /// <param name="color">The color.</param>
    private void ShowColor(Color color)
    {
        _isUpdating = true;
        Color = color;
        Red = color.R;
        Green = color.G;
        Blue = color.B;
        Alpha = color.A;
        HexValue = IsAlphaEnabled
            ? $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}"
            : $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        _redSlider?.Value = color.R;
        _greenSlider?.Value = color.G;
        _blueSlider?.Value = color.B;
        _alphaSlider?.Value = color.A;
        _colorPreview?.Background = new SolidColorBrush(color);
        _hexTextBox?.Text = HexValue;
        _isUpdating = false;
    }
}
