// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>Provides a slider whose gradient and end colors preview changes to a color component.</summary>
[DebuggerDisplay("PreviewColorSlider: {SmallChangeBindable}")]
public abstract class PreviewColorSlider : Slider, INotifyPropertyChanged
{
    /// <summary>Identifies the dependency property for the color used to draw the preview.</summary>
    public static readonly DependencyProperty CurrentColorStateProperty = DependencyProperty.Register(
        nameof(CurrentColorState),
        typeof(ColorState),
        typeof(PreviewColorSlider),
        new(default(ColorState), ColorStateChangedCallback));

    /// <summary>Identifies the dependency property for the slider's small step. The default is 1.</summary>
    public static readonly DependencyProperty SmallChangeBindableProperty = DependencyProperty.Register(
        nameof(SmallChangeBindable),
        typeof(double),
        typeof(PreviewColorSlider),
        new(1.0, static (d, e) => ((PreviewColorSlider)d).SmallChange = (double)e.NewValue));

    /// <summary>Property for <see cref="LeftCapColor"/>.</summary>
    public static readonly DependencyProperty LeftCapColorProperty = DependencyProperty.Register(
        nameof(LeftCapColor),
        typeof(SolidColorBrush),
        typeof(PreviewColorSlider),
        new(null, static (d, _) => ((PreviewColorSlider)d).OnPropertyChanged(nameof(LeftCapColor))));

    /// <summary>Property for <see cref="RightCapColor"/>.</summary>
    public static readonly DependencyProperty RightCapColorProperty = DependencyProperty.Register(
        nameof(RightCapColor),
        typeof(SolidColorBrush),
        typeof(PreviewColorSlider),
        new(null, static (d, _) => ((PreviewColorSlider)d).OnPropertyChanged(nameof(RightCapColor))));

    /// <summary>The number of equal hue sections in a gradient that shows every hue.</summary>
    private protected const int HueSectionCount = 6;

    /// <summary>The default large-change step for preview sliders.</summary>
    private const double DefaultLargeChange = 10D;

    /// <summary>The default minimum height for preview sliders.</summary>
    private const double DefaultMinimumHeight = 12D;

    /// <summary>The finest step of a drag. It lets the thumb follow the pointer between whole units.</summary>
    private const double DragStep = 0.01D;

    /// <summary>The pointer wheel delta value for one wheel notch.</summary>
    private const int WheelNotch = 120;

    /// <summary>The reusable brush that holds the preview's gradient stops.</summary>
    private readonly LinearGradientBrush _backgroundBrush = new() { StartPoint = new(0D, 0D), EndPoint = new(1D, 0D) };

    /// <summary>Initializes a new instance of the <see cref="PreviewColorSlider"/> class.</summary>
    /// <remarks>The initial range is 0 to 255. The small step is 1, the large step is 10, and the minimum height is 12 device-independent units.</remarks>
    protected PreviewColorSlider()
    {
        Minimum = byte.MinValue;
        Maximum = byte.MaxValue;
        SmallChange = 1D;
        LargeChange = DefaultLargeChange;
        StepFrequency = DragStep;
        MinHeight = DefaultMinimumHeight;
        IsThumbToolTipEnabled = false;
        LeftCapColor = new();
        RightCapColor = new();
        Background = _backgroundBrush;
    }

    /// <summary>Occurs when the slider receives a new brush for either end.</summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets or sets the small step in slider units. One wheel notch moves the slider by this amount.</summary>
    /// <value>The step copied to the base slider. The default is 1.</value>
    public double SmallChangeBindable
    {
        get => (double)GetValue(SmallChangeBindableProperty);
        set => SetValue(SmallChangeBindableProperty, value);
    }

    /// <summary>Gets or sets the color used to draw the gradient. A change rebuilds the preview.</summary>
    public ColorState CurrentColorState
    {
        get => (ColorState)GetValue(CurrentColorStateProperty);
        set => SetValue(CurrentColorStateProperty, value);
    }

    /// <summary>Gets the live collection of gradient stops in the slider track.</summary>
    public GradientStopCollection BackgroundGradient => _backgroundBrush.GradientStops;

    /// <summary>Gets or sets the brush at the low end of the slider's color preview.</summary>
    public SolidColorBrush LeftCapColor
    {
        get => (SolidColorBrush)GetValue(LeftCapColorProperty);
        set => SetValue(LeftCapColorProperty, value);
    }

    /// <summary>Gets or sets the brush at the high end of the slider's color preview.</summary>
    public SolidColorBrush RightCapColor
    {
        get => (SolidColorBrush)GetValue(RightCapColorProperty);
        set => SetValue(RightCapColorProperty, value);
    }

    /// <summary>Moves a value by the wheel and keeps it in a range.</summary>
    /// <param name="value">The current value.</param>
    /// <param name="step">The distance for one wheel notch.</param>
    /// <param name="wheelDelta">The wheel movement. One notch is 120.</param>
    /// <param name="minimum">The lowest value.</param>
    /// <param name="maximum">The highest value.</param>
    /// <returns>The new value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double MoveByWheel(double value, double step, int wheelDelta, double minimum, double maximum) =>
        MathExtensions.Clamp(value + (step * wheelDelta / WheelNotch), minimum, maximum);

    /// <summary>Rebuilds the gradient when a property that decides it changes.</summary>
    /// <param name="d">The slider that received the new value.</param>
    /// <param name="e">The property change data. The callback reads the current state from the slider.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void ColorStateChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((PreviewColorSlider)d).GenerateBackground();

    /// <summary>Updates the end colors and gradient stops to preview the slider's component range.</summary>
    protected abstract void GenerateBackground();

    /// <summary>Replaces the gradient stops while retaining the exposed collection instance.</summary>
    /// <param name="gradientStops">The stops to add in order after clearing the existing collection.</param>
    protected void SetBackgroundGradient(IEnumerable<GradientStop> gradientStops)
    {
        ArgumentExceptionHelper.ThrowIfNull(gradientStops);

        BackgroundGradient.Clear();
        foreach (var gradientStop in gradientStops)
        {
            BackgroundGradient.Add(gradientStop);
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        GenerateBackground();
    }

    /// <summary>Moves the value by the small step per wheel notch and keeps it within the slider's bounds.</summary>
    /// <param name="e">The wheel movement. The slider marks the event as handled.</param>
    protected override void OnPointerWheelChanged(PointerRoutedEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        Value = MoveByWheel(Value, SmallChange, e.GetCurrentPoint(this).Properties.MouseWheelDelta, Minimum, Maximum);
        e.Handled = true;
    }

    /// <summary>Shows evenly spaced colors, and uses the first and last for the ends of the slider.</summary>
    /// <param name="colors">At least two colors, from the low end to the high end.</param>
    private protected void ShowPreview(ReadOnlySpan<Color> colors)
    {
        LeftCapColor.Color = colors[0];
        RightCapColor.Color = colors[^1];
        var stops = new GradientStop[colors.Length];
        for (var index = 0; index < stops.Length; index++)
        {
            stops[index] = new() { Color = colors[index], Offset = index / (double)(stops.Length - 1) };
        }

        SetBackgroundGradient(stops);
    }

    /// <summary>Reports a new end brush.</summary>
    /// <param name="propertyName">The name of the changed property.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new(propertyName));
}
