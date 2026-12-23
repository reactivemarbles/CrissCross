// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Selects a hue on a color circle.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplatePart(Name = PartRing, Type = typeof(Microsoft.UI.Xaml.Controls.Image))]
[TemplatePart(Name = PartHitTarget, Type = typeof(FrameworkElement))]
[TemplatePart(Name = PartMarkerRotation, Type = typeof(RotateTransform))]
public sealed partial class HueSlider : Control
{
    /// <summary>Identifies the <see cref="Value"/> dependency property.</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(HueSlider),
        new(0D, static (d, _) => ((HueSlider)d).UpdateMarker()));

    /// <summary>Identifies the <see cref="SmallChange"/> dependency property.</summary>
    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(HueSlider),
        new(1D));

    /// <summary>The template part that shows the colors.</summary>
    private const string PartRing = "PART_Ring";

    /// <summary>The template part that takes the pointer input.</summary>
    private const string PartHitTarget = "PART_HitTarget";

    /// <summary>The template part that turns the marker.</summary>
    private const string PartMarkerRotation = "PART_MarkerRotation";

    /// <summary>The width and the height of the ring picture in pixels.</summary>
    private const int RingSize = 520;

    /// <summary>The mouse wheel delta for one notch.</summary>
    private const double MouseWheelDelta = 120D;

    /// <summary>The factor from a size to its center.</summary>
    private const double Half = 0.5D;

    /// <summary>The pixels of the ring, which are the same for each control.</summary>
    private static readonly Lazy<byte[]> RingPixels = new(static () => HueRing.CreatePixels(RingSize));

    /// <summary>The template part that takes the pointer input.</summary>
    private FrameworkElement? _hitTarget;

    /// <summary>The template part that turns the marker.</summary>
    private RotateTransform? _markerRotation;

    /// <summary>True while the user drags the marker.</summary>
    private bool _isDragging;

    /// <summary>Initializes a new instance of the <see cref="HueSlider"/> class.</summary>
    public HueSlider() => DefaultStyleKey = typeof(HueSlider);

    /// <summary>Gets or sets the selected hue angle in degrees, from 0 to 360. The default is zero.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the number of degrees to move for one mouse wheel notch. The default is one.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_hitTarget is not null)
        {
            _hitTarget.PointerPressed -= OnTargetPointerPressed;
            _hitTarget.PointerMoved -= OnTargetPointerMoved;
            _hitTarget.PointerReleased -= OnTargetPointerReleased;
            _hitTarget.PointerCaptureLost -= OnTargetPointerCaptureLost;
            _hitTarget.PointerWheelChanged -= OnTargetPointerWheelChanged;
        }

        _isDragging = false;
        _hitTarget = GetTemplateChild(PartHitTarget) as FrameworkElement;
        _markerRotation = GetTemplateChild(PartMarkerRotation) as RotateTransform;
        if (_hitTarget is not null)
        {
            _hitTarget.PointerPressed += OnTargetPointerPressed;
            _hitTarget.PointerMoved += OnTargetPointerMoved;
            _hitTarget.PointerReleased += OnTargetPointerReleased;
            _hitTarget.PointerCaptureLost += OnTargetPointerCaptureLost;
            _hitTarget.PointerWheelChanged += OnTargetPointerWheelChanged;
        }

        if (GetTemplateChild(PartRing) is Microsoft.UI.Xaml.Controls.Image ring)
        {
            var bitmap = new WriteableBitmap(RingSize, RingSize);
            RingPixels.Value.CopyTo(bitmap.PixelBuffer);
            ring.Source = bitmap;
        }

        UpdateMarker();
    }

    /// <summary>Captures the pointer and selects the hue at the pressed position.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnTargetPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        var target = (FrameworkElement)sender;
        _isDragging = target.CapturePointer(e.Pointer);
        SelectHue(target, e.GetCurrentPoint(target));
        e.Handled = true;
    }

    /// <summary>Selects the hue at the pointer while the user drags.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnTargetPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (!_isDragging)
        {
            return;
        }

        var target = (FrameworkElement)sender;
        SelectHue(target, e.GetCurrentPoint(target));
        e.Handled = true;
    }

    /// <summary>Stops the drag.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnTargetPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        _isDragging = false;
        ((UIElement)sender).ReleasePointerCapture(e.Pointer);
    }

    /// <summary>Stops the drag when another element takes the pointer.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnTargetPointerCaptureLost(object sender, PointerRoutedEventArgs e) => _isDragging = false;

    /// <summary>Changes the hue by the wheel step and wraps it around the color circle.</summary>
    /// <param name="sender">The part that takes the pointer input.</param>
    /// <param name="e">The event data.</param>
    private void OnTargetPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        var delta = e.GetCurrentPoint((UIElement)sender).Properties.MouseWheelDelta;
        Value = HueRing.Turn(Value, SmallChange * delta / MouseWheelDelta);
        e.Handled = true;
    }

    /// <summary>Selects the hue at a position. The center of the circle has no hue and changes nothing.</summary>
    /// <param name="target">The part that takes the pointer input.</param>
    /// <param name="point">The pointer.</param>
    private void SelectHue(FrameworkElement target, PointerPoint point)
    {
        var x = point.Position.X - (target.ActualWidth * Half);
        var y = point.Position.Y - (target.ActualHeight * Half);
        if (HueRing.GetHue(x, y) is not { } hue)
        {
            return;
        }

        Value = hue;
    }

    /// <summary>Turns the marker to the selected hue.</summary>
    private void UpdateMarker()
    {
        if (_markerRotation is null)
        {
            return;
        }

        _markerRotation.Angle = Value;
    }
}
