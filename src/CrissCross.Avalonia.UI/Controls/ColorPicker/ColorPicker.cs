// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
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
    public ColorPicker()
    {
        UpdateColorFromComponents();
        UpdateHexValue();
    }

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
    /// <remarks>Changing this value does not rebuild <see cref="HexValue"/>. The next color change applies the new format. The default is <see langword="true"/>.</remarks>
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

        if (change.Property == ColorProperty)
        {
            UpdateComponentsFromColor();
            UpdateHexValue();
        }
        else if (change.Property == RedProperty
                 || change.Property == GreenProperty
                 || change.Property == BlueProperty
                 || change.Property == AlphaProperty)
        {
            UpdateColorFromComponents();
            UpdateHexValue();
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

        // Unsubscribe from old sliders
        if (_redSlider is not null)
        {
            _redSlider.PropertyChanged -= OnSliderValueChanged;
        }

        if (_greenSlider is not null)
        {
            _greenSlider.PropertyChanged -= OnSliderValueChanged;
        }

        if (_blueSlider is not null)
        {
            _blueSlider.PropertyChanged -= OnSliderValueChanged;
        }

        if (_alphaSlider is not null)
        {
            _alphaSlider.PropertyChanged -= OnSliderValueChanged;
        }

        // Get template parts - use Avalonia.Controls types
        _redSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_RedSlider");
        _greenSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_GreenSlider");
        _blueSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_BlueSlider");
        _alphaSlider = e.NameScope.Find<global::Avalonia.Controls.Slider>("PART_AlphaSlider");
        _colorPreview = e.NameScope.Find<global::Avalonia.Controls.Border>("PART_ColorPreview");
        _hexTextBox = e.NameScope.Find<global::Avalonia.Controls.TextBox>("PART_HexTextBox");

        // Subscribe to slider changes
        if (_redSlider is not null)
        {
            _redSlider.PropertyChanged += OnSliderValueChanged;
        }

        if (_greenSlider is not null)
        {
            _greenSlider.PropertyChanged += OnSliderValueChanged;
        }

        if (_blueSlider is not null)
        {
            _blueSlider.PropertyChanged += OnSliderValueChanged;
        }

        if (_alphaSlider is not null)
        {
            _alphaSlider.PropertyChanged += OnSliderValueChanged;
        }

        // Initialize values
        UpdateSlidersFromComponents();
        UpdatePreview();
        UpdateHexTextBox();
    }

    /// <summary>When a template slider moves, updates the matching color part, the color, the preview and the hex text.</summary>
    /// <param name="sender">The slider that raised the change.</param>
    /// <param name="e">The property change data. Changes other than the slider value are ignored.</param>
    private void OnSliderValueChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != RangeBase.ValueProperty || _isUpdating)
        {
            return;
        }

        _isUpdating = true;

        if (sender == _redSlider)
        {
            Red = (byte)_redSlider!.Value;
        }
        else if (sender == _greenSlider)
        {
            Green = (byte)_greenSlider!.Value;
        }
        else if (sender == _blueSlider)
        {
            Blue = (byte)_blueSlider!.Value;
        }
        else if (sender == _alphaSlider)
        {
            Alpha = (byte)_alphaSlider!.Value;
        }

        Color = new(Alpha, Red, Green, Blue);
        UpdatePreview();
        UpdateHexValue();
        UpdateHexTextBox();

        _isUpdating = false;
    }

    /// <summary>Builds the color from the alpha, red, green and blue values and updates the preview.</summary>
    private void UpdateColorFromComponents()
    {
        _isUpdating = true;
        Color = new(Alpha, Red, Green, Blue);
        UpdatePreview();
        _isUpdating = false;
    }

    /// <summary>Copies the parts of the color to the red, green, blue and alpha values, then updates the sliders and preview.</summary>
    private void UpdateComponentsFromColor()
    {
        _isUpdating = true;
        Red = Color.R;
        Green = Color.G;
        Blue = Color.B;
        Alpha = Color.A;
        UpdateSlidersFromComponents();
        UpdatePreview();
        _isUpdating = false;
    }

    /// <summary>Moves each template slider that exists to match its color value.</summary>
    private void UpdateSlidersFromComponents()
    {
        _redSlider?.Value = Red;

        _greenSlider?.Value = Green;

        _blueSlider?.Value = Blue;

        _alphaSlider?.Value = Alpha;
    }

    /// <summary>Fills the preview border, if the template has one, with the current color.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdatePreview() => _colorPreview?.Background = new SolidColorBrush(Color);

    /// <summary>Rebuilds <see cref="HexValue"/> from the current color values.</summary>
    private void UpdateHexValue() => HexValue = IsAlphaEnabled
        ? $"#{Alpha:X2}{Red:X2}{Green:X2}{Blue:X2}"
        : $"#{Red:X2}{Green:X2}{Blue:X2}";

    /// <summary>Shows <see cref="HexValue"/> in the hex text box, if the template has one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateHexTextBox() => _hexTextBox?.Text = HexValue;
}
