// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Lets the user pick saturation and either value or lightness from a two-dimensional color gradient.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplatePart(Name = PartImage, Type = typeof(Microsoft.UI.Xaml.Controls.Image))]
[TemplatePart(Name = PartSurface, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PartHeadOffset, Type = typeof(TranslateTransform))]
public sealed partial class SquareSlider : Control, INotifyPropertyChanged
{
    /// <summary>Identifies the <see cref="Hue"/> dependency property.</summary>
    public static readonly DependencyProperty HueProperty = DependencyProperty.Register(
        nameof(Hue),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).RecalculateGradient()));

    /// <summary>Identifies the <see cref="HeadX"/> dependency property.</summary>
    public static readonly DependencyProperty HeadXProperty = DependencyProperty.Register(
        nameof(HeadX),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).UpdateHead()));

    /// <summary>Identifies the <see cref="HeadY"/> dependency property.</summary>
    public static readonly DependencyProperty HeadYProperty = DependencyProperty.Register(
        nameof(HeadY),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).UpdateHead()));

    /// <summary>Identifies the <see cref="PickerType"/> dependency property.</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType),
        typeof(PickerType),
        typeof(SquareSlider),
        new(PickerType.HSV, static (d, _) => ((SquareSlider)d).RecalculateGradient()));

    /// <summary>Identifies the <see cref="RangeX"/> dependency property.</summary>
    public static readonly DependencyProperty RangeXProperty = DependencyProperty.Register(
        nameof(RangeX),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).OnRangeChanged(nameof(RangeX))));

    /// <summary>Identifies the <see cref="RangeY"/> dependency property.</summary>
    public static readonly DependencyProperty RangeYProperty = DependencyProperty.Register(
        nameof(RangeY),
        typeof(double),
        typeof(SquareSlider),
        new(0D, static (d, _) => ((SquareSlider)d).OnRangeChanged(nameof(RangeY))));

    /// <summary>The template part that shows the colors.</summary>
    private const string PartImage = "PART_Image";

    /// <summary>The template part that takes the pointer input.</summary>
    private const string PartSurface = "PART_Surface";

    /// <summary>The template part that moves the marker.</summary>
    private const string PartHeadOffset = "PART_HeadOffset";

    /// <summary>The width and the height of the gradient bitmap in pixels.</summary>
    private const int GradientBitmapDimension = 32;

    /// <summary>The distance from the edge of the marker to its center.</summary>
    private const double HeadRadius = 7D;

    /// <summary>The template part that shows the colors.</summary>
    private Microsoft.UI.Xaml.Controls.Image? _image;

    /// <summary>The template part that takes the pointer input.</summary>
    private FrameworkElement? _surface;

    /// <summary>The template part that moves the marker.</summary>
    private TranslateTransform? _headOffset;

    /// <summary>True while the user drags the marker.</summary>
    private bool _isDragging;

    /// <summary>Initializes a new instance of the <see cref="SquareSlider"/> class.</summary>
    public SquareSlider()
    {
        DefaultStyleKey = typeof(SquareSlider);
        GradientBitmap = new(GradientBitmapDimension, GradientBitmapDimension);
        SizeChanged += static (sender, _) => ((SquareSlider)sender).UpdateHead();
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

    /// <summary>Gets or sets whether the vertical axis shows value (HSV, the default) or lightness (HSL).</summary>
    public PickerType PickerType
    {
        get => (PickerType)GetValue(PickerTypeProperty);
        set => SetValue(PickerTypeProperty, value);
    }

    /// <summary>Gets or sets the horizontal selection value at full saturation.</summary>
    public double RangeX
    {
        get => (double)GetValue(RangeXProperty);
        set => SetValue(RangeXProperty, value);
    }

    /// <summary>Gets or sets the vertical selection value at full value or lightness.</summary>
    public double RangeY
    {
        get => (double)GetValue(RangeYProperty);
        set => SetValue(RangeYProperty, value);
    }

    /// <summary>Gets or sets the bitmap that displays the gradient, with blue, green, red and alpha bytes.</summary>
    /// <value>The bitmap. A change of the hue or the color space draws in it again.</value>
    public WriteableBitmap? GradientBitmap
    {
        get;
        set
        {
            field = value;
            ShowBitmap();
            PropertyChanged?.Invoke(this, new(nameof(GradientBitmap)));
        }
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_surface is not null)
        {
            _surface.PointerPressed -= OnSurfacePointerPressed;
            _surface.PointerMoved -= OnSurfacePointerMoved;
            _surface.PointerReleased -= OnSurfacePointerReleased;
            _surface.PointerCaptureLost -= OnSurfacePointerCaptureLost;
        }

        _isDragging = false;
        _image = GetTemplateChild(PartImage) as Microsoft.UI.Xaml.Controls.Image;
        _surface = GetTemplateChild(PartSurface) as FrameworkElement;
        _headOffset = GetTemplateChild(PartHeadOffset) as TranslateTransform;
        if (_surface is not null)
        {
            _surface.PointerPressed += OnSurfacePointerPressed;
            _surface.PointerMoved += OnSurfacePointerMoved;
            _surface.PointerReleased += OnSurfacePointerReleased;
            _surface.PointerCaptureLost += OnSurfacePointerCaptureLost;
        }

        ShowBitmap();
        UpdateHead();
    }

    /// <summary>Moves the marker and tells listeners that a range changed.</summary>
    /// <param name="property">The name of the range.</param>
    private void OnRangeChanged(string property)
    {
        UpdateHead();
        PropertyChanged?.Invoke(this, new(property));
    }

    /// <summary>Shows the bitmap in the template.</summary>
    private void ShowBitmap()
    {
        if (_image is null)
        {
            return;
        }

        _image.Source = GradientBitmap;
    }

    /// <summary>Draws the colors of the current hue in the bitmap.</summary>
    private void RecalculateGradient()
    {
        if (GradientBitmap is not { } bitmap)
        {
            return;
        }

        SquareGradient.CreatePixels(bitmap.PixelWidth, bitmap.PixelHeight, Hue, PickerType).CopyTo(bitmap.PixelBuffer);
        bitmap.Invalidate();
    }

    /// <summary>Puts the marker at the selected coordinates.</summary>
    private void UpdateHead()
    {
        if (_headOffset is null)
        {
            return;
        }

        _headOffset.X = SquareGradient.GetOffset(HeadX, RangeX, ActualWidth) - HeadRadius;
        _headOffset.Y = ActualHeight - SquareGradient.GetOffset(HeadY, RangeY, ActualHeight) - HeadRadius;
    }

    /// <summary>Captures the pointer and selects the color at the pointer.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnSurfacePointerPressed(object sender, PointerRoutedEventArgs e)
    {
        _isDragging = ((UIElement)sender).CapturePointer(e.Pointer);
        SelectColor(e.GetCurrentPoint(this).Position);
        e.Handled = true;
    }

    /// <summary>Selects the color at the pointer while the user drags.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnSurfacePointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (!_isDragging)
        {
            return;
        }

        SelectColor(e.GetCurrentPoint(this).Position);
        e.Handled = true;
    }

    /// <summary>Stops the drag.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnSurfacePointerReleased(object sender, PointerRoutedEventArgs e)
    {
        _isDragging = false;
        ((UIElement)sender).ReleasePointerCapture(e.Pointer);
    }

    /// <summary>Stops the drag when another element takes the pointer.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnSurfacePointerCaptureLost(object sender, PointerRoutedEventArgs e) => _isDragging = false;

    /// <summary>Clamps the pointer to the square and scales its position to both selection ranges.</summary>
    /// <param name="position">The pointer position relative to the control.</param>
    private void SelectColor(Point position)
    {
        HeadX = SquareGradient.GetCoordinate(position.X, ActualWidth, RangeX);
        HeadY = SquareGradient.GetCoordinate(ActualHeight - position.Y, ActualHeight, RangeY);
    }
}
