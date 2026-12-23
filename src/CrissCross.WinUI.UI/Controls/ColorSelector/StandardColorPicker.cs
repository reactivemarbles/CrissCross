// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using NativeComboBox = Microsoft.UI.Xaml.Controls.ComboBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Combines a square, a color display, hexadecimal text and sliders to edit two colors.</summary>
/// <seealso cref="DualPickerControlBase" />
[TemplatePart(Name = SquarePart, Type = typeof(SquarePicker))]
[TemplatePart(Name = DisplayPart, Type = typeof(ColorDisplay))]
[TemplatePart(Name = HexPart, Type = typeof(HexColorTextBox))]
[TemplatePart(Name = SlidersPart, Type = typeof(ColorSliders))]
[TemplatePart(Name = PickerTypePart, Type = typeof(NativeComboBox))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class StandardColorPicker : DualPickerControlBase
{
    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(StandardColorPicker),
        new(1.0));

    /// <summary>Property for <see cref="ShowAlpha"/>.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(StandardColorPicker),
        new(true));

    /// <summary>Property for <see cref="ShowHex"/>.</summary>
    public static readonly DependencyProperty ShowHexProperty = DependencyProperty.Register(
        nameof(ShowHex),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="ShowColorSwap"/>.</summary>
    public static readonly DependencyProperty ShowColorSwapProperty = DependencyProperty.Register(
        nameof(ShowColorSwap),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="ShowSliders"/>.</summary>
    public static readonly DependencyProperty ShowSlidersProperty = DependencyProperty.Register(
        nameof(ShowSliders),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="ShowPickerType"/>.</summary>
    public static readonly DependencyProperty ShowPickerTypeProperty = DependencyProperty.Register(
        nameof(ShowPickerType),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

    /// <summary>Property for <see cref="PickerType"/>.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(StandardColorPicker),
        new(PickerType.HSV, static (d, _) => ((StandardColorPicker)d).ShowSelectedType()));

    /// <summary>The name of the square in the template.</summary>
    private const string SquarePart = "PART_Square";

    /// <summary>The name of the color display in the template.</summary>
    private const string DisplayPart = "PART_Display";

    /// <summary>The name of the hexadecimal text box in the template.</summary>
    private const string HexPart = "PART_Hex";

    /// <summary>The name of the sliders in the template.</summary>
    private const string SlidersPart = "PART_Sliders";

    /// <summary>The name of the color model list in the template.</summary>
    private const string PickerTypePart = "PART_PickerType";

    /// <summary>Shares the colors with the parts.</summary>
    private readonly ColorStateLinks _links = new();

    /// <summary>The color model list in the current template.</summary>
    private NativeComboBox? _pickerTypes;

    /// <summary>Initializes a new instance of the <see cref="StandardColorPicker"/> class.</summary>
    public StandardColorPicker() => DefaultStyleKey = typeof(StandardColorPicker);

    /// <summary>Gets or sets the step of an arrow key or a wheel notch, in the units of each slider. The default is 1.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can see and edit the opacity. The default is true.</summary>
    public bool ShowAlpha
    {
        get => (bool)GetValue(ShowAlphaProperty);
        set => SetValue(ShowAlphaProperty, value);
    }

    /// <summary>Gets or sets the visibility of the hexadecimal text. The default is visible.</summary>
    public Visibility ShowHex
    {
        get => (Visibility)GetValue(ShowHexProperty);
        set => SetValue(ShowHexProperty, value);
    }

    /// <summary>Gets or sets the visibility of the sliders. The default is visible.</summary>
    public Visibility ShowSliders
    {
        get => (Visibility)GetValue(ShowSlidersProperty);
        set => SetValue(ShowSlidersProperty, value);
    }

    /// <summary>Gets or sets the visibility of the two colors and the button that swaps them. The default is visible.</summary>
    public Visibility ShowColorSwap
    {
        get => (Visibility)GetValue(ShowColorSwapProperty);
        set => SetValue(ShowColorSwapProperty, value);
    }

    /// <summary>Gets or sets the visibility of the color model list. The default is visible.</summary>
    public Visibility ShowPickerType
    {
        get => (Visibility)GetValue(ShowPickerTypeProperty);
        set => SetValue(ShowPickerTypeProperty, value);
    }

    /// <summary>Gets or sets the color model of the square. The default is HSV.</summary>
    public PickerType PickerType
    {
        get => (PickerType)GetValue(PickerTypeProperty);
        set => SetValue(PickerTypeProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        var display = GetTemplateChild(DisplayPart);
        _links.Clear();
        _links.Add(this, GetTemplateChild(SquarePart), ColorStateProperty);
        _links.Add(this, display, ColorStateProperty);
        _links.Add(this, display, SecondColorStateProperty);
        _links.Add(this, display, HintColorStateProperty);
        _links.Add(this, GetTemplateChild(HexPart), ColorStateProperty);
        _links.Add(this, GetTemplateChild(SlidersPart), ColorStateProperty);
        if (_pickerTypes is not null)
        {
            _pickerTypes.SelectionChanged -= OnPickerTypeSelected;
        }

        _pickerTypes = GetTemplateChild(PickerTypePart) as NativeComboBox;
        ShowSelectedType();
        if (_pickerTypes is not null)
        {
            _pickerTypes.SelectionChanged += OnPickerTypeSelected;
        }
    }

    /// <summary>Selects the current color model in the list.</summary>
    private void ShowSelectedType()
    {
        if (_pickerTypes is null)
        {
            return;
        }

        _pickerTypes.SelectedIndex = (int)PickerType;
    }

    /// <summary>Uses the color model that the user selects.</summary>
    /// <param name="sender">The color model list.</param>
    /// <param name="e">The selection data. The handler does not use it.</param>
    private void OnPickerTypeSelected(object sender, SelectionChangedEventArgs e)
    {
        if (_pickerTypes is not { SelectedIndex: >= 0 } pickerTypes)
        {
            return;
        }

        PickerType = (PickerType)pickerTypes.SelectedIndex;
    }
}
