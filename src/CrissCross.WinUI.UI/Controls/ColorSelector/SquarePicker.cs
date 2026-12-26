// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Picks a hue on a ring, and saturation with value or lightness in the square inside it.</summary>
/// <seealso cref="PickerControlBase" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class SquarePicker : PickerControlBase
{
    /// <summary>Property for <see cref="SmallChange"/>.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(SquarePicker),
        new(1.0));

    /// <summary>Property for <see cref="PickerType"/>.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(SquarePicker),
        new(PickerType.HSV, static (d, _) => ((SquarePicker)d).ReadSquare()));

    /// <summary>Property for <see cref="SquareX"/>.</summary>
    public static readonly DependencyProperty SquareXProperty = DependencyProperty.Register(
        nameof(SquareX),
        typeof(double),
        typeof(SquarePicker),
        new(0D, static (d, _) => ((SquarePicker)d).WriteSquare()));

    /// <summary>Property for <see cref="SquareY"/>.</summary>
    public static readonly DependencyProperty SquareYProperty = DependencyProperty.Register(
        nameof(SquareY),
        typeof(double),
        typeof(SquarePicker),
        new(0D, static (d, _) => ((SquarePicker)d).WriteSquare()));

    /// <summary>The scale between a component from 0 to 1 and a position in the square.</summary>
    private const double PercentageScale = 100D;

    /// <summary>Whether the picker copies the color to the square, so that the square must not write the color.</summary>
    private bool _isReading;

    /// <summary>Initializes a new instance of the <see cref="SquarePicker"/> class.</summary>
    public SquarePicker() => DefaultStyleKey = typeof(SquarePicker);

    /// <summary>Gets or sets the color model of the square. The default is HSV.</summary>
    public PickerType PickerType
    {
        get => (PickerType)GetValue(PickerTypeProperty);
        set => SetValue(PickerTypeProperty, value);
    }

    /// <summary>Gets or sets the hue step of a wheel notch in degrees. The default is 1.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets or sets the horizontal position in the square, which is the saturation from 0 to 100.</summary>
    public double SquareX
    {
        get => (double)GetValue(SquareXProperty);
        set => SetValue(SquareXProperty, value);
    }

    /// <summary>Gets or sets the vertical position in the square, which is the HSV value or the HSL lightness from 0 to 100.</summary>
    public double SquareY
    {
        get => (double)GetValue(SquareYProperty);
        set => SetValue(SquareYProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Finds the position of a color in the square.</summary>
    /// <param name="state">The color.</param>
    /// <param name="pickerType">The color model of the square.</param>
    /// <returns>The horizontal and vertical positions from 0 to 100.</returns>
    internal static (double X, double Y) GetSquare(ColorState state, PickerType pickerType) =>
        pickerType == PickerType.HSL
            ? (state.HSL_S * PercentageScale, state.HSL_L * PercentageScale)
            : (state.HSV_S * PercentageScale, state.HSV_V * PercentageScale);

    /// <summary>Moves a color to a position in the square.</summary>
    /// <param name="state">The color. Its hue and opacity stay the same.</param>
    /// <param name="pickerType">The color model of the square.</param>
    /// <param name="x">The horizontal position from 0 to 100.</param>
    /// <param name="y">The vertical position from 0 to 100.</param>
    /// <returns>The moved color.</returns>
    internal static ColorState WithSquare(ColorState state, PickerType pickerType, double x, double y)
    {
        var (oldX, oldY) = GetSquare(state, pickerType);
        var moveX = !DoubleComparison.AreClose(oldX, x);
        var moveY = !DoubleComparison.AreClose(oldY, y);
        if (pickerType == PickerType.HSL)
        {
            state.HSL_S = moveX ? x / PercentageScale : state.HSL_S;
            state.HSL_L = moveY ? y / PercentageScale : state.HSL_L;
            return state;
        }

        state.HSV_S = moveX ? x / PercentageScale : state.HSV_S;
        state.HSV_V = moveY ? y / PercentageScale : state.HSV_V;
        return state;
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => base.MeasureOverride(SquareLayout.Constrain(availableSize));

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) => SquareLayout.Arrange(this, finalSize);

    /// <inheritdoc />
    private protected override void OnComponentsChanged() => ReadSquare();

    /// <summary>Moves the square to the current color.</summary>
    private void ReadSquare()
    {
        _isReading = true;
        try
        {
            (SquareX, SquareY) = GetSquare(ColorState, PickerType);
        }
        finally
        {
            _isReading = false;
        }
    }

    /// <summary>Changes the color to the position in the square.</summary>
    private void WriteSquare()
    {
        if (_isReading)
        {
            return;
        }

        ColorState = WithSquare(ColorState, PickerType, SquareX, SquareY);
    }
}
