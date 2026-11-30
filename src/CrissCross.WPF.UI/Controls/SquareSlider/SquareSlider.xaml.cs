// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using WpfGrid = System.Windows.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Lets the user pick saturation and either value or lightness from a two-dimensional color gradient.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class SquareSlider : UserControl, INotifyPropertyChanged
{
    /// <summary>Identifies the <see cref="Hue"/> dependency property.</summary>
    public static readonly DependencyProperty HueProperty = DependencyProperty.Register(
        nameof(Hue),
        typeof(double),
        typeof(SquareSlider),
        new(0.0, OnHueChanged));

    /// <summary>Identifies the <see cref="HeadX"/> dependency property.</summary>
    public static readonly DependencyProperty HeadXProperty = DependencyProperty.Register(
        nameof(HeadX),
        typeof(double),
        typeof(SquareSlider),
        new(0.0));

    /// <summary>Identifies the <see cref="HeadY"/> dependency property.</summary>
    public static readonly DependencyProperty HeadYProperty = DependencyProperty.Register(
        nameof(HeadY),
        typeof(double),
        typeof(SquareSlider),
        new(0.0));

    /// <summary>Identifies the <see cref="PickerType"/> dependency property.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(SquareSlider),
        new(PickerType.HSV, OnColorSpaceChanged));

    /// <summary>Specifies the width and height of the initial gradient bitmap, in pixels.</summary>
    private const int GradientBitmapDimension = 32;

    /// <summary>Specifies the resolution of the initial bitmap, in dots per inch.</summary>
    private const double DefaultBitmapDpi = 96D;

    /// <summary>Specifies the number of bytes per RGB pixel.</summary>
    private const int RgbChannelCount = 3;

    /// <summary>Specifies the byte offset of the green channel in an RGB pixel.</summary>
    private const int GreenChannelOffset = 1;

    /// <summary>Specifies the byte offset of the blue channel in an RGB pixel.</summary>
    private const int BlueChannelOffset = 2;

    /// <summary>The upper limit for the horizontal selection coordinate.</summary>
    private double _rangeX;

    /// <summary>The upper limit for the vertical selection coordinate.</summary>
    private double _rangeY;

    /// <summary>Stores the bitmap that displays the color gradient.</summary>
    private WriteableBitmap? _gradientBitmap;

    /// <summary>Converts the selected color coordinates to red, green and blue components.</summary>
    private Func<double, double, double, Tuple<double, double, double>> _colorSpaceConversionMethod =
        ColorSpaceHelper.HsvToRgb;

    /// <summary>Initializes a new instance of the <see cref="SquareSlider"/> class.</summary>
    public SquareSlider()
    {
        GradientBitmap = new(
            GradientBitmapDimension,
            GradientBitmapDimension,
            DefaultBitmapDpi,
            DefaultBitmapDpi,
            PixelFormats.Rgb24,
            null);
        InitializeComponent();
        RecalculateGradient();
    }

    /// <summary>Occurs when the bitmap or either selection range changes.</summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets or sets the fixed hue of the gradient in degrees, from 0 up to but not including 360.</summary>
    public double Hue
    {
        get => (double)GetValue(HueProperty);
        set => SetValue(HueProperty, value);
    }

    /// <summary>Gets or sets the selected saturation, from zero at the left to <see cref="RangeX"/> at the right.</summary>
    public double HeadX
    {
        get => (double)GetValue(HeadXProperty);
        set => SetValue(HeadXProperty, value);
    }

    /// <summary>Gets or sets the selected value or lightness, from zero at the bottom to <see cref="RangeY"/> at the top.</summary>
    public double HeadY
    {
        get => (double)GetValue(HeadYProperty);
        set => SetValue(HeadYProperty, value);
    }

    /// <summary>Gets or sets whether the gradient uses hue, saturation, and value or hue, saturation, and lightness.</summary>
    /// <value>The color space. The default is HSV, which places value on the vertical axis.</value>
    public PickerType PickerType
    {
        get => (PickerType)GetValue(PickerTypeProperty);
        set => SetValue(PickerTypeProperty, value);
    }

    /// <summary>Gets or sets the horizontal selection value at full saturation.</summary>
    public double RangeX
    {
        get => _rangeX;
        set
        {
            _rangeX = value;
            RaisePropertyChanged(nameof(RangeX));
        }
    }

    /// <summary>Gets or sets the vertical selection value at full value or lightness.</summary>
    public double RangeY
    {
        get => _rangeY;
        set
        {
            _rangeY = value;
            RaisePropertyChanged(nameof(RangeY));
        }
    }

    /// <summary>Gets or sets the writable RGB bitmap that displays the gradient.</summary>
    /// <value>The bitmap. Keep it non-null while changing the hue or color space, because those changes redraw it.</value>
    public WriteableBitmap? GradientBitmap
    {
        get => _gradientBitmap;
        set
        {
            _gradientBitmap = value;
            RaisePropertyChanged(nameof(GradientBitmap));
        }
    }

    /// <summary>Gets the display text or type name for the debugger.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Selects the RGB conversion for the new color space and redraws the gradient.</summary>
    /// <param name="d">The slider whose color space changed.</param>
    /// <param name="args">The dependency property change with the new color space.</param>
    private static void OnColorSpaceChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var sender = (SquareSlider)d;
        if ((PickerType)args.NewValue == PickerType.HSV)
        {
            sender._colorSpaceConversionMethod = ColorSpaceHelper.HsvToRgb;
        }
        else
        {
            sender._colorSpaceConversionMethod = ColorSpaceHelper.HslToRgb;
        }

        sender.RecalculateGradient();
    }

    /// <summary>Redraws the gradient at the new hue.</summary>
    /// <param name="d">The slider whose hue changed.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnHueChanged(DependencyObject d, DependencyPropertyChangedEventArgs _) =>
        ((SquareSlider)d).RecalculateGradient();

    /// <summary>Fills the bitmap with RGB colors at the current hue across both selection axes.</summary>
    private void RecalculateGradient()
    {
        var w = GradientBitmap!.PixelWidth;
        var h = GradientBitmap.PixelHeight;
        var hue = Hue;
        var pixels = new byte[w * h * RgbChannelCount];
        for (var j = 0; j < h; j++)
        {
            for (var i = 0; i < w; i++)
            {
                var rgbtuple = _colorSpaceConversionMethod(hue, i / (double)(w - 1), (h - 1 - j) / (double)(h - 1));
                var r = rgbtuple.Item1;
                var g = rgbtuple.Item2;
                var b = rgbtuple.Item3;
                var pos = ((j * w) + i) * RgbChannelCount;
                pixels[pos] = (byte)(r * byte.MaxValue);
                pixels[pos + GreenChannelOffset] = (byte)(g * byte.MaxValue);
                pixels[pos + BlueChannelOffset] = (byte)(b * byte.MaxValue);
            }
        }

        GradientBitmap.WritePixels(new(0, 0, w, h), pixels, w * RgbChannelCount, 0);
    }

    /// <summary>Captures the mouse and selects the color at the pointer.</summary>
    /// <param name="sender">The element that receives the mouse press.</param>
    /// <param name="e">The mouse event with the pointer position.</param>
    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        _ = ((UIElement)sender).CaptureMouse();
        UpdatePos(e.GetPosition(this));
    }

    /// <summary>Updates the selection as the pointer moves while the slider has mouse capture.</summary>
    /// <param name="sender">The slider grid that receives the mouse movement.</param>
    /// <param name="e">The mouse event with the pointer position.</param>
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!((WpfGrid)sender).IsMouseCaptured)
        {
            return;
        }

        UpdatePos(e.GetPosition(this));
    }

    /// <summary>Clamps the pointer to the slider and scales its position to both selection ranges.</summary>
    /// <param name="pos">The pointer position relative to the slider.</param>
    private void UpdatePos(Point pos)
    {
        HeadX = MathExtensions.Clamp(pos.X / ActualWidth, 0, 1) * RangeX;
        HeadY = (1 - MathExtensions.Clamp(pos.Y / ActualHeight, 0, 1)) * RangeY;
    }

    /// <summary>Releases mouse capture when the user releases the mouse button.</summary>
    /// <param name="sender">The element that receives the mouse release.</param>
    /// <param name="_">Unused event arguments required by the mouse event handler.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMouseUp(object sender, MouseButtonEventArgs _) => ((UIElement)sender).ReleaseMouseCapture();

    /// <summary>Notifies listeners that a named property changed.</summary>
    /// <param name="property">The name of the property that changed.</param>
    private void RaisePropertyChanged(string property)
    {
        if (property is null)
        {
            return;
        }

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
    }
}
