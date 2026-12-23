// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a square-shaped 2D slider control for selecting X/Y values.</summary>
/// <remarks>
/// The user presses and drags on the square to move a thumb, which is the marker for the selected point.
/// X increases from left to right. Y increases from bottom to top.
/// The control template must supply a <c>Canvas</c> named <c>PART_Canvas</c> and a <c>Border</c> named <c>PART_Thumb</c>.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("SquareSlider: {ValueX}")]
public class SquareSlider : TemplatedControl
{
    /// <summary>Identifies the <see cref="ValueX"/> styled property. The default is 0.5.</summary>
    public static readonly StyledProperty<double> ValueXProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(ValueX), 0.5, coerce: static (control, value) => Limit(value, ((SquareSlider)control).MinimumX, ((SquareSlider)control).MaximumX));

    /// <summary>Identifies the <see cref="ValueY"/> styled property. The default is 0.5.</summary>
    public static readonly StyledProperty<double> ValueYProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(ValueY), 0.5, coerce: static (control, value) => Limit(value, ((SquareSlider)control).MinimumY, ((SquareSlider)control).MaximumY));

    /// <summary>Identifies the <see cref="MinimumX"/> styled property. The default is 0.0.</summary>
    public static readonly StyledProperty<double> MinimumXProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(MinimumX), 0.0);

    /// <summary>Identifies the <see cref="MaximumX"/> styled property. The default is 1.0.</summary>
    public static readonly StyledProperty<double> MaximumXProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(MaximumX), 1.0);

    /// <summary>Identifies the <see cref="MinimumY"/> styled property. The default is 0.0.</summary>
    public static readonly StyledProperty<double> MinimumYProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(MinimumY), 0.0);

    /// <summary>Identifies the <see cref="MaximumY"/> styled property. The default is 1.0.</summary>
    public static readonly StyledProperty<double> MaximumYProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(MaximumY), 1.0);

    /// <summary>Identifies the <see cref="ThumbSize"/> styled property. The default is 16.</summary>
    public static readonly StyledProperty<double> ThumbSizeProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(ThumbSize), 16.0);

    /// <summary>Identifies the <see cref="ThumbBrush"/> styled property. The default is white.</summary>
    public static readonly StyledProperty<IBrush> ThumbBrushProperty =
        AvaloniaProperty.Register<SquareSlider, IBrush>(nameof(ThumbBrush), Brushes.White);

    /// <summary>Divisor used to calculate half the thumb size.</summary>
    private const double HalfSizeDivisor = 2D;

    /// <summary>The template canvas that receives pointer input, or <see langword="null"/> when the template has none.</summary>
    private Canvas? _canvas;

    /// <summary>The template element that marks the selected point, or <see langword="null"/> when the template has none.</summary>
    private global::Avalonia.Controls.Border? _thumb;

    /// <summary>Gets or sets the X value (0.0 to 1.0 by default). The default value is 0.5.</summary>
    /// <exception cref="ArgumentException">The value is set while <see cref="MinimumX"/> is greater than <see cref="MaximumX"/>.</exception>
    /// <remarks>The setter limits the value to the range from <see cref="MinimumX"/> to <see cref="MaximumX"/>.</remarks>
    public double ValueX
    {
        get => GetValue(ValueXProperty);
        set => SetValue(ValueXProperty, value);
    }

    /// <summary>Gets or sets the Y value (0.0 to 1.0 by default). The default value is 0.5.</summary>
    /// <exception cref="ArgumentException">The value is set while <see cref="MinimumY"/> is greater than <see cref="MaximumY"/>.</exception>
    /// <remarks>The setter limits the value to the range from <see cref="MinimumY"/> to <see cref="MaximumY"/>.</remarks>
    public double ValueY
    {
        get => GetValue(ValueYProperty);
        set => SetValue(ValueYProperty, value);
    }

    /// <summary>Gets or sets the minimum X value, found at the left edge of the square. The default is 0.0.</summary>
    public double MinimumX
    {
        get => GetValue(MinimumXProperty);
        set => SetValue(MinimumXProperty, value);
    }

    /// <summary>Gets or sets the maximum X value, found at the right edge of the square. The default is 1.0.</summary>
    public double MaximumX
    {
        get => GetValue(MaximumXProperty);
        set => SetValue(MaximumXProperty, value);
    }

    /// <summary>Gets or sets the minimum Y value, found at the bottom edge of the square. The default is 0.0.</summary>
    public double MinimumY
    {
        get => GetValue(MinimumYProperty);
        set => SetValue(MinimumYProperty, value);
    }

    /// <summary>Gets or sets the maximum Y value, found at the top edge of the square. The default is 1.0.</summary>
    public double MaximumY
    {
        get => GetValue(MaximumYProperty);
        set => SetValue(MaximumYProperty, value);
    }

    /// <summary>Gets or sets the thumb size in device-independent pixels, used to centre the thumb on the selected point. The default is 16.</summary>
    public double ThumbSize
    {
        get => GetValue(ThumbSizeProperty);
        set => SetValue(ThumbSizeProperty, value);
    }

    /// <summary>Gets or sets the brush used to paint the thumb. The default is white.</summary>
    public IBrush ThumbBrush
    {
        get => GetValue(ThumbBrushProperty);
        set => SetValue(ThumbBrushProperty, value);
    }

    /// <summary>Keeps a value inside a range. The minimum wins when the range is the wrong way round.</summary>
    /// <param name="value">The requested value.</param>
    /// <param name="minimum">The smallest value.</param>
    /// <param name="maximum">The largest value.</param>
    /// <returns>The value to use.</returns>
    internal static double Limit(double value, double minimum, double maximum) => double.IsNaN(value) ? minimum : Math.Max(minimum, Math.Min(value, maximum));

    /// <summary>Works out how far along a range a value is.</summary>
    /// <param name="value">The value.</param>
    /// <param name="minimum">The smallest value.</param>
    /// <param name="maximum">The largest value.</param>
    /// <returns>A fraction from 0 to 1, or 0 when the range is empty.</returns>
    internal static double GetFraction(double value, double minimum, double maximum) => maximum > minimum ? (value - minimum) / (maximum - minimum) : 0;

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        _canvas = e.NameScope.Find<Canvas>("PART_Canvas");
        _thumb = e.NameScope.Find<global::Avalonia.Controls.Border>("PART_Thumb");

        if (_canvas is not null)
        {
            _canvas.PointerPressed += OnCanvasPointerPressed;
            _canvas.PointerMoved += OnCanvasPointerMoved;
        }

        UpdateThumbPosition();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property == MinimumXProperty || change.Property == MaximumXProperty)
        {
            CoerceValue(ValueXProperty);
        }
        else if (change.Property == MinimumYProperty || change.Property == MaximumYProperty)
        {
            CoerceValue(ValueYProperty);
        }
        else if (change.Property != ValueXProperty
            && change.Property != ValueYProperty
            && change.Property != ThumbSizeProperty
            && change.Property != BoundsProperty)
        {
            return;
        }

        UpdateThumbPosition();
    }

    /// <summary>Starts dragging the thumb. The pointer is released from the canvas when its button goes up.</summary>
    /// <param name="sender">The canvas.</param>
    /// <param name="e">The pointer data.</param>
    private void OnCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var canvas = (Canvas)sender!;
        e.Pointer.Capture(canvas);
        UpdateValueFromPointer(e.GetPosition(canvas), canvas.Bounds.Size);
    }

    /// <summary>Moves the thumb while it is dragged.</summary>
    /// <param name="sender">The canvas.</param>
    /// <param name="e">The pointer data.</param>
    private void OnCanvasPointerMoved(object? sender, PointerEventArgs e)
    {
        var canvas = (Canvas)sender!;
        if (e.Pointer.Captured != canvas)
        {
            return;
        }

        UpdateValueFromPointer(e.GetPosition(canvas), canvas.Bounds.Size);
    }

    /// <summary>Sets both values from a position on the canvas. The vertical value grows upwards.</summary>
    /// <param name="position">The position.</param>
    /// <param name="size">The size of the canvas.</param>
    private void UpdateValueFromPointer(Point position, Size size)
    {
        SetCurrentValue(ValueXProperty, MinimumX + (position.X / size.Width * (MaximumX - MinimumX)));
        SetCurrentValue(ValueYProperty, MinimumY + ((1 - (position.Y / size.Height)) * (MaximumY - MinimumY)));
    }

    /// <summary>Moves the thumb to the current values.</summary>
    private void UpdateThumbPosition()
    {
        if (_canvas is null || _thumb is null)
        {
            return;
        }

        var thumbHalfSize = ThumbSize / HalfSizeDivisor;
        Canvas.SetLeft(_thumb, (GetFraction(ValueX, MinimumX, MaximumX) * _canvas.Bounds.Width) - thumbHalfSize);
        Canvas.SetTop(_thumb, ((1 - GetFraction(ValueY, MinimumY, MaximumY)) * _canvas.Bounds.Height) - thumbHalfSize);
    }
}
