// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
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
        AvaloniaProperty.Register<SquareSlider, double>(nameof(ValueX), 0.5);

    /// <summary>Identifies the <see cref="ValueY"/> styled property. The default is 0.5.</summary>
    public static readonly StyledProperty<double> ValueYProperty =
        AvaloniaProperty.Register<SquareSlider, double>(nameof(ValueY), 0.5);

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

    /// <summary>Whether a drag that started on the canvas is in progress.</summary>
    private bool _isDragging;

    /// <summary>Gets or sets the X value (0.0 to 1.0 by default). The default value is 0.5.</summary>
    /// <exception cref="ArgumentException">The value is set while <see cref="MinimumX"/> is greater than <see cref="MaximumX"/>.</exception>
    /// <remarks>The setter limits the value to the range from <see cref="MinimumX"/> to <see cref="MaximumX"/>.</remarks>
    public double ValueX
    {
        get => GetValue(ValueXProperty);
        set => SetValue(ValueXProperty, Math.Clamp(value, MinimumX, MaximumX));
    }

    /// <summary>Gets or sets the Y value (0.0 to 1.0 by default). The default value is 0.5.</summary>
    /// <exception cref="ArgumentException">The value is set while <see cref="MinimumY"/> is greater than <see cref="MaximumY"/>.</exception>
    /// <remarks>The setter limits the value to the range from <see cref="MinimumY"/> to <see cref="MaximumY"/>.</remarks>
    public double ValueY
    {
        get => GetValue(ValueYProperty);
        set => SetValue(ValueYProperty, Math.Clamp(value, MinimumY, MaximumY));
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

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnApplyTemplate(e);

        _canvas = e.NameScope.Find<Canvas>("PART_Canvas");
        _thumb = e.NameScope.Find<global::Avalonia.Controls.Border>("PART_Thumb");

        if (_canvas is not null)
        {
            _canvas.PointerPressed += OnCanvasPointerPressed;
            _canvas.PointerMoved += OnCanvasPointerMoved;
            _canvas.PointerReleased += OnCanvasPointerReleased;
        }

        UpdateThumbPosition();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentNullException.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property != ValueXProperty && change.Property != ValueYProperty
            && change.Property != BoundsProperty)
        {
            return;
        }

        UpdateThumbPosition();
    }

    /// <summary>Starts a drag, captures the pointer, and selects the pressed point.</summary>
    /// <param name="sender">The object that raised the event.</param>
    /// <param name="e">The pointer press data.</param>
    private void OnCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_canvas is null)
        {
            return;
        }

        _isDragging = true;
        e.Pointer.Capture(_canvas);
        UpdateValueFromPointer(e.GetPosition(_canvas));
    }

    /// <summary>Updates the selected point while a drag is in progress.</summary>
    /// <param name="sender">The object that raised the event.</param>
    /// <param name="e">The pointer movement data.</param>
    private void OnCanvasPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_isDragging || _canvas is null)
        {
            return;
        }

        UpdateValueFromPointer(e.GetPosition(_canvas));
    }

    /// <summary>Ends the drag and releases the pointer capture.</summary>
    /// <param name="sender">The object that raised the event.</param>
    /// <param name="e">The pointer release data.</param>
    private void OnCanvasPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _isDragging = false;
        e.Pointer.Capture(null);
    }

    /// <summary>Sets both values from a pointer position, limiting positions outside the canvas to its edges.</summary>
    /// <param name="position">The pointer position relative to the canvas.</param>
    private void UpdateValueFromPointer(Point position)
    {
        if (_canvas is null || _canvas.Bounds.Width == 0 || _canvas.Bounds.Height == 0)
        {
            return;
        }

        var normalizedX = Math.Clamp(position.X / _canvas.Bounds.Width, 0, 1);
        var normalizedY = Math.Clamp(1 - (position.Y / _canvas.Bounds.Height), 0, 1);

        ValueX = MinimumX + (normalizedX * (MaximumX - MinimumX));
        ValueY = MinimumY + (normalizedY * (MaximumY - MinimumY));
    }

    /// <summary>Moves the thumb to match the current values. Nothing happens until the template parts exist and the canvas has a size.</summary>
    private void UpdateThumbPosition()
    {
        if (_canvas is null || _thumb is null || _canvas.Bounds.Width == 0 || _canvas.Bounds.Height == 0)
        {
            return;
        }

        var rangeX = MaximumX - MinimumX;
        var rangeY = MaximumY - MinimumY;

        var normalizedX = rangeX > 0 ? (ValueX - MinimumX) / rangeX : 0;
        var normalizedY = rangeY > 0 ? (ValueY - MinimumY) / rangeY : 0;

        var thumbHalfSize = ThumbSize / HalfSizeDivisor;
        var x = (normalizedX * _canvas.Bounds.Width) - thumbHalfSize;
        var y = ((1 - normalizedY) * _canvas.Bounds.Height) - thumbHalfSize;

        Canvas.SetLeft(_thumb, x);
        Canvas.SetTop(_thumb, y);
    }
}
