// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>Provides a slider whose gradient and end colors preview changes to a color component.</summary>
[System.Diagnostics.DebuggerDisplay("PreviewColorSlider: {SmallChangeBindable}")]
public abstract class PreviewColorSlider : Slider, INotifyPropertyChanged
{
    /// <summary>Identifies the dependency property for the color used to draw the preview.</summary>
    public static readonly DependencyProperty CurrentColorStateProperty = DependencyProperty.Register(
        nameof(CurrentColorState),
        typeof(ColorState),
        typeof(PreviewColorSlider),
        new(ColorStateChangedCallback));

    /// <summary>Identifies the dependency property for the slider's small step. The default is 1.</summary>
    public static readonly DependencyProperty SmallChangeBindableProperty = DependencyProperty.Register(
        nameof(SmallChangeBindable),
        typeof(double),
        typeof(PreviewColorSlider),
        new(1.0, SmallChangeBindableChangedCallback));

    /// <summary>The scale used to convert normalized color channels to byte channel values.</summary>
    private protected const double ColorChannelScale = byte.MaxValue;

    /// <summary>The minimum value for an ARGB byte channel.</summary>
    private protected const int MinimumColorChannelValue = byte.MinValue;

    /// <summary>The maximum value for an ARGB byte channel.</summary>
    private protected const int MaximumColorChannelValue = byte.MaxValue;

    /// <summary>The midpoint value for an ARGB byte channel.</summary>
    private protected const int MidpointColorChannelValue = 128;

    /// <summary>The minimum hue angle in degrees.</summary>
    private protected const int MinimumHueDegrees = 0;

    /// <summary>The full hue-circle angle in degrees.</summary>
    private protected const int FullHueDegrees = 360;

    /// <summary>The yellow hue stop angle in degrees.</summary>
    private protected const int YellowHueDegrees = 60;

    /// <summary>The green hue stop angle in degrees.</summary>
    private protected const int GreenHueDegrees = 120;

    /// <summary>The cyan hue stop angle in degrees.</summary>
    private protected const int CyanHueDegrees = 180;

    /// <summary>The blue hue stop angle in degrees.</summary>
    private protected const int BlueHueDegrees = 240;

    /// <summary>The magenta hue stop angle in degrees.</summary>
    private protected const int MagentaHueDegrees = 300;

    /// <summary>The gradient offset for the yellow hue stop.</summary>
    private protected const double YellowGradientOffset = 1D / 6D;

    /// <summary>The gradient offset for the green hue stop.</summary>
    private protected const double GreenGradientOffset = 2D / 6D;

    /// <summary>The gradient offset for the cyan hue stop.</summary>
    private protected const double CyanGradientOffset = 0.5D;

    /// <summary>The gradient offset for the blue hue stop.</summary>
    private protected const double BlueGradientOffset = 4D / 6D;

    /// <summary>The gradient offset for the magenta hue stop.</summary>
    private protected const double MagentaGradientOffset = 5D / 6D;

    /// <summary>The default large-change step for preview sliders.</summary>
    private const double DefaultLargeChange = 10D;

    /// <summary>The default minimum height for preview sliders.</summary>
    private const double DefaultMinimumHeight = 12D;

    /// <summary>The WPF mouse wheel delta value for one wheel notch.</summary>
    private const int MouseWheelDelta = 120;

    /// <summary>The reusable brush that holds the preview's gradient stops.</summary>
    private readonly LinearGradientBrush _backgroundBrush = new();

    /// <summary>Initializes a new instance of the <see cref="PreviewColorSlider"/> class.</summary>
    /// <remarks>The initial range is 0 to 255. The small step is 1, the large step is 10, and the minimum height is 12 device-independent units.</remarks>
    protected PreviewColorSlider()
    {
        Minimum = MinimumColorChannelValue;
        Maximum = MaximumColorChannelValue;
        SmallChange = 1;
        LargeChange = DefaultLargeChange;
        MinHeight = DefaultMinimumHeight;
        PreviewMouseWheel += OnPreviewMouseWheel;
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
        get => field;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LeftCapColor)));
        }
    } = new();

    /// <summary>Gets or sets the brush at the high end of the slider's color preview.</summary>
    public SolidColorBrush RightCapColor
    {
        get => field;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RightCapColor)));
        }
    } = new();

    /// <inheritdoc />
    public override void EndInit()
    {
        base.EndInit();
        Background = _backgroundBrush;
        GenerateBackground();
    }

    /// <summary>Rebuilds the gradient when the current color changes.</summary>
    /// <param name="d">The slider that received the new color state.</param>
    /// <param name="e">The property change data. The callback reads the current state from the slider.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void ColorStateChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PreviewColorSlider)d).GenerateBackground();

    /// <summary>Updates the end colors and gradient stops to preview the slider's component range.</summary>
    protected abstract void GenerateBackground();

    /// <summary>Replaces the gradient stops while retaining the exposed collection instance.</summary>
    /// <param name="gradientStops">The stops to add in order after clearing the existing collection.</param>
    protected void SetBackgroundGradient(IEnumerable<GradientStop> gradientStops)
    {
        BackgroundGradient.Clear();
        foreach (var gradientStop in gradientStops)
        {
            BackgroundGradient.Add(gradientStop);
        }
    }

    /// <summary>Copies a new bindable step to the base slider.</summary>
    /// <param name="d">The slider whose step changed.</param>
    /// <param name="e">The property change data that supplies the new step.</param>
    private static void SmallChangeBindableChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((PreviewColorSlider)d).SmallChange = (double)e.NewValue;

    /// <summary>Moves the value by the small step per wheel notch and keeps it within the slider's bounds.</summary>
    /// <param name="sender">The slider that received the wheel event.</param>
    /// <param name="args">The wheel movement. The handler marks the event as handled.</param>
    private void OnPreviewMouseWheel(object sender, MouseWheelEventArgs args)
    {
        Value = MathExtensions.Clamp(Value + (SmallChange * args.Delta / MouseWheelDelta), Minimum, Maximum);
        args.Handled = true;
    }
}
