// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains CircularGauge template behavior and value handling.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class CircularGauge
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Locates the dial parts, draws the scale and range, and optionally resets the pointer.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Get reference to known elements on the control template
        _rootGrid = GetTemplateChild("LayoutRoot") as Grid;
        _pointer = GetTemplateChild(Pointer) as Path;
        _pointerCap = GetTemplateChild("PointerCap") as Ellipse;
        _lightIndicator = GetTemplateChild("RangeIndicatorLight") as Ellipse;

        // Draw scale and range indicator
        DrawScale();
        DrawRangeIndicator();

        // Set Z index of pointer and pointer cap to a really high number so that it stays on top
        // of the scale and the range indicator
        Panel.SetZIndex(_pointer, PointerZIndex);
        Panel.SetZIndex(_pointerCap, PointerCapZIndex);

        // Reset Pointer
        if (!ResetPointerOnStartUp)
        {
            return;
        }

        MovePointer(ScaleStartAngle);
    }

    /// <summary>Moves the pointer to the new reading, limited to the scale range.</summary>
    /// <param name="e">The property change data. The new value must be a double.</param>
    public void OnValueChanged(DependencyPropertyChangedEventArgs e)
    {
        // Validate and set the new value
        var newValue = (double)e.NewValue;

        if (newValue > MaxValue)
        {
            newValue = MaxValue;
        }
        else if (newValue < MinValue)
        {
            newValue = MinValue;
        }

        if (_pointer is null)
        {
            return;
        }

        var newcurrRealworldunit = ((newValue - MinValue) / (MaxValue - MinValue)) * ScaleSweepAngle;

        if (newcurrRealworldunit.Equals(double.NaN))
        {
            newcurrRealworldunit = 0;
        }

        // Animate the pointer from the old value to the new value
        AnimatePointer(ScaleStartAngle + _oldcurrRealworldunit, ScaleStartAngle + newcurrRealworldunit);
        _oldcurrRealworldunit = newcurrRealworldunit;
    }

    /// <summary>Replaces the scale ticks and labels using the current dial settings.</summary>
    public void RefreshDialRange()
    {
        try
        {
            foreach (var item in _ht.Values)
            {
                if (item is TextBlock textBlock)
                {
                    _rootGrid?.Children.Remove(textBlock);
                }

                if (item is Rectangle element)
                {
                    _rootGrid?.Children.Remove(element);
                }
            }

            _ht.Clear();
            DrawScale();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    /// <summary>Replaces the three range segments using the current limits and colors.</summary>
    public void RefreshRangeIndicator()
    {
        try
        {
            if (_rangeIndicator1 is not null && _rootGrid is not null)
            {
                _rootGrid.Children.Remove(_rangeIndicator1);
            }

            if (_rangeIndicator2 is not null && _rootGrid is not null)
            {
                _rootGrid.Children.Remove(_rangeIndicator2);
            }

            if (_rangeIndicator3 is not null && _rootGrid is not null)
            {
                _rootGrid.Children.Remove(_rangeIndicator3);
            }

            DrawRangeIndicator();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    /// <summary>Redraws the dial and updates the pointer when the scale limits or division counts change.</summary>
    /// <param name="d">The gauge whose scale setting changed.</param>
    /// <param name="e">The property change data.</param>
    private static void AMajorValueHasChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not CircularGauge gauge)
        {
            return;
        }

        gauge.RefreshDialRange();
        gauge.RefreshRangeIndicator();
        lock (gauge._lockObject)
        {
            var g = gauge.Value;
            gauge.AnimatePointer(gauge.ScaleStartAngle + gauge._oldcurrRealworldunit, gauge.ScaleStartAngle);
            gauge._oldcurrRealworldunit = gauge.ScaleStartAngle;

            gauge.Value = gauge.MinValue;
            gauge.Value = g;
        }
    }

    /// <summary>Creates the diagonal fill for the range indicator light.</summary>
    /// <param name="gradientColor">The solid brush for the active range.</param>
    /// <returns>A gradient with a light gray highlight, or a transparent gradient for the transparent brush.</returns>
    private static LinearGradientBrush GetRangeIndicatorGradEffect(Brush gradientColor)
    {
        var gradient = new LinearGradientBrush { StartPoint = new(0, 0), EndPoint = new(1, 1) };

        var color1 = new GradientStop { Offset = RangeGradientStartOffset, Color = Equals(gradientColor, Brushes.Transparent) ? Colors.Transparent : Colors.LightGray, };
        gradient.GradientStops.Add(color1);
        gradient.GradientStops.Add(
            new GradientStop { Color = ((SolidColorBrush)gradientColor).Color, Offset = RangeGradientMiddleOffset });
        gradient.GradientStops.Add(
            new GradientStop { Color = ((SolidColorBrush)gradientColor).Color, Offset = RangeGradientEndOffset });
        return gradient;
    }

    /// <summary>Starts or stops checking for a reading that has stopped changing.</summary>
    /// <param name="d">The gauge whose detection setting changed.</param>
    /// <param name="e">The property change data containing the new detection setting.</param>
    private static void OnDetectValueOrErrorPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var gauge = d as CircularGauge;
        if ((bool)e.NewValue)
        {
            // Start checking
            _ = gauge!.DetectectingThread();
        }
        else
        {
            // Stop checking
            gauge?._detectValuesChanging = false;
        }
    }

    /// <summary>Limits the upper bound to the valid range and redraws the segments.</summary>
    /// <param name="d">The gauge whose optimal range end changed.</param>
    /// <param name="e">The property change data containing the requested upper bound.</param>
    private static void OnOptimalRangeEndValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // Get access to the instance of CircularGaugeConrol whose property value changed
        if (d is not CircularGauge gauge)
        {
            return;
        }

        if ((double)e.NewValue > gauge.MaxValue)
        {
            gauge.OptimalRangeEndValue = gauge.MaxValue;
        }

        if ((double)e.NewValue < gauge.OptimalRangeStartValue)
        {
            gauge.OptimalRangeEndValue = Math.Min(gauge.OptimalRangeStartValue, gauge.MaxValue);
        }

        gauge.RefreshRangeIndicator();
    }

    /// <summary>Limits the lower bound to the valid range and redraws the segments.</summary>
    /// <param name="d">The gauge whose optimal range start changed.</param>
    /// <param name="e">The property change data containing the requested lower bound.</param>
    private static void OnOptimalRangeStartValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        // Get access to the instance of CircularGaugeConrol whose property value changed
        if (d is not CircularGauge gauge)
        {
            return;
        }

        if ((double)e.NewValue < gauge.MinValue)
        {
            gauge.OptimalRangeStartValue = gauge.MinValue;
        }
        else if ((double)e.NewValue > gauge.OptimalRangeEndValue)
        {
            gauge.OptimalRangeStartValue = gauge.OptimalRangeEndValue;
        }
        else
        {
            gauge.OptimalRangeStartValue = (double)e.NewValue;
        }

        gauge.RefreshRangeIndicator();
    }

    /// <summary>Records a reading change for detection and updates the pointer.</summary>
    /// <param name="d">The gauge whose reading changed.</param>
    /// <param name="e">The property change data containing the new reading.</param>
    private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // Get access to the instance of CircularGauge whose property value changed
        if (d is not CircularGauge gauge)
        {
            return;
        }

        lock (gauge._lockObject)
        {
            gauge._valueChanged = true;
            gauge.OnValueChanged(e);
        }
    }

    /// <summary>Redraws the dial when a scale appearance setting changes.</summary>
    /// <param name="d">The gauge whose scale appearance changed.</param>
    /// <param name="e">The property change data.</param>
    private static void ScalePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not CircularGauge gauge)
        {
            return;
        }

        gauge.RefreshDialRange();
    }

    /// <summary>Rotates the pointer using a duration proportional to the angle change.</summary>
    /// <param name="oldValueAngle">The starting angle in degrees.</param>
    /// <param name="newValueAngle">The target angle in degrees.</param>
    private void AnimatePointer(double oldValueAngle, double newValueAngle)
    {
        if (_pointer is null || DoubleComparison.AreClose(newValueAngle, oldValueAngle))
        {
            return;
        }

        var da = new DoubleAnimation { From = oldValueAngle, To = newValueAngle, Duration = new(TimeSpan.FromMilliseconds(Math.Abs(oldValueAngle - newValueAngle) * AnimatingSpeedFactor)), };

        var sb = new Storyboard();
        sb.Completed += Sb_Completed;
        sb.Children.Add(da);
        Storyboard.SetTarget(da, _pointer);
        Storyboard.SetTargetProperty(
            da,
            new("(Path.RenderTransform).(TransformGroup.Children)[0].(RotateTransform.Angle)"));
        sb.Begin();
    }

    /// <summary>Checks for reading changes every half second and shows an error after the wait expires.</summary>
    /// <returns>A task that normally ends when detection is turned off.</returns>
    private async Task DetectectingThread()
    {
        _detectValuesChanging = true;
        var count = 0;
        while (_detectValuesChanging)
        {
            if (_valueChanged)
            {
                count = 0;
                _valueChanged = false;
                ShowError = Visibility.Collapsed;
            }
            else
            {
                count++;
                if (count >= DetectionTimeOut * DetectionPollsPerTimeoutUnit)
                {
                    count = 0;
                    ShowError = Visibility.Visible;
                }
            }

            await Task.Delay(DetectionPollIntervalMilliseconds).ConfigureAwait(false);
        }
    }
}
