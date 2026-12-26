// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shared properties of the standard color picker.</summary>
public partial class StandardColorPicker
{
    /// <summary>The small change property.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(StandardColorPicker),
        new(1.0));

    /// <summary>The show alpha property.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(StandardColorPicker),
        new(true));

    /// <summary>The show hexadecimal property.</summary>
    public static readonly DependencyProperty ShowHexProperty = DependencyProperty.Register(
        nameof(ShowHex),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

    /// <summary>The show color swap property.</summary>
    public static readonly DependencyProperty ShowColorSwapProperty = DependencyProperty.Register(
        nameof(ShowColorSwap),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

    /// <summary>The show sliders property.</summary>
    public static readonly DependencyProperty ShowSlidersProperty = DependencyProperty.Register(
        nameof(ShowSliders),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

    /// <summary>The show picker type property.</summary>
    public static readonly DependencyProperty ShowPickerTypeProperty = DependencyProperty.Register(
        nameof(ShowPickerType),
        typeof(Visibility),
        typeof(StandardColorPicker),
        new(Visibility.Visible));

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
}
