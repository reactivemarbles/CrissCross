// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;
using NativeToggleButton = Microsoft.UI.Xaml.Controls.Primitives.ToggleButton;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows a color as a button that opens a full color picker.</summary>
/// <seealso cref="DualPickerControlBase" />
[TemplatePart(Name = TogglePart, Type = typeof(NativeToggleButton))]
[TemplatePart(Name = PopupPart, Type = typeof(Popup))]
[TemplatePart(Name = PickerPart, Type = typeof(StandardColorPicker))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class PortableColorPicker : DualPickerControlBase
{
    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(PortableColorPicker),
        new(1.0));

    /// <summary>Property for <see cref="ShowAlpha"/>.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(PortableColorPicker),
        new(true));

    /// <summary>Property for <see cref="PickerType"/>.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(PortableColorPicker),
        new(PickerType.HSV));

    /// <summary>The name of the button in the template.</summary>
    private const string TogglePart = "PART_Toggle";

    /// <summary>The name of the popup in the template.</summary>
    private const string PopupPart = "PART_Popup";

    /// <summary>The name of the full picker in the template.</summary>
    private const string PickerPart = "PART_Picker";

    /// <summary>Shares the colors with the full picker.</summary>
    private readonly ColorStateLinks _links = new();

    /// <summary>The button in the current template.</summary>
    private NativeToggleButton? _toggle;

    /// <summary>The popup in the current template.</summary>
    private Popup? _popup;

    /// <summary>Initializes a new instance of the <see cref="PortableColorPicker"/> class.</summary>
    public PortableColorPicker() => DefaultStyleKey = typeof(PortableColorPicker);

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

    /// <summary>Gets or sets the color model of the full picker. The default is HSV.</summary>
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
        if (_toggle is not null)
        {
            _toggle.Checked -= OnToggleChecked;
        }

        if (_popup is not null)
        {
            _popup.Closed -= OnPopupClosed;
            _popup.IsOpen = false;
        }

        _toggle = GetTemplateChild(TogglePart) as NativeToggleButton;
        _popup = GetTemplateChild(PopupPart) as Popup;
        if (_toggle is not null)
        {
            _toggle.Checked += OnToggleChecked;
        }

        if (_popup is not null)
        {
            _popup.PlacementTarget = this;
            _popup.Closed += OnPopupClosed;
        }

        var picker = GetTemplateChild(PickerPart);
        _links.Clear();
        _links.Add(this, picker, ColorStateProperty);
        _links.Add(this, picker, SecondColorStateProperty);
        _links.Add(this, picker, HintColorStateProperty);
    }

    /// <summary>Opens the full picker. The button stays off until it closes.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="e">The check data. The handler does not use it.</param>
    private void OnToggleChecked(object sender, RoutedEventArgs e)
    {
        if (_popup is null || _toggle is null)
        {
            return;
        }

        _toggle.IsEnabled = false;
        _popup.IsOpen = true;
    }

    /// <summary>Resets the button when the full picker closes.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data. The handler does not use it.</param>
    private void OnPopupClosed(object? sender, object e)
    {
        if (_toggle is null)
        {
            return;
        }

        _toggle.IsEnabled = true;
        _toggle.IsChecked = false;
    }
}
