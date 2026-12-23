// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
#if REACTIVELIST_REACTIVE
using DecimalConverter = CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters.DecimalConverter;
#else
using DecimalConverter = CrissCross.WinUI.UI.Controls.Gauges.Converters.DecimalConverter;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Handles the template, the pointer and the reading of the gauge.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed partial class CircularGauge
{
    /// <summary>The name of the pointer path in the gauge template.</summary>
    private const string Pointer = nameof(Pointer);

    /// <summary>The layer that keeps the pointer above ticks and range segments.</summary>
    private const int PointerZIndex = 100_000;

    /// <summary>The layer just above the pointer where its cap appears.</summary>
    private const int PointerCapZIndex = PointerZIndex + 1;

    /// <summary>The divisor that finds the middle of the pointer.</summary>
    private const double PointerCenterDivisor = 2.0;

    /// <summary>The delay between reading change checks, in milliseconds.</summary>
    private const int DetectionIntervalMilliseconds = 500;

    /// <summary>Turns the pointer around the dial center.</summary>
    private readonly RotateTransform _pointerRotation = new();

    /// <summary>Moves the pivot of the pointer to the dial center.</summary>
    private readonly TranslateTransform _pointerTranslation = new();

    /// <summary>The timer that checks whether the reading changes. It is null before the first use.</summary>
    private DispatcherQueueTimer? _detectionTimer;

    /// <summary>The number of checks in a row that found the same reading.</summary>
    private int _unchangedChecks;

    /// <summary>Indicates whether the reading changed since the last check.</summary>
    private bool _hasReadingChanged;

    /// <summary>Indicates whether the gauge ever received a reading. The range light stays off until then.</summary>
    private bool _hasReading;

    /// <summary>The angle to which the pointer points or moves.</summary>
    private double _pointerAngle;

    /// <summary>The running pointer animation, or null if the pointer rests.</summary>
    private Storyboard? _pointerStoryboard;

    /// <summary>The template light whose color shows the reading's range.</summary>
    private Ellipse? _lightIndicator;

    /// <summary>The template grid that receives the scale and range elements.</summary>
    private Microsoft.UI.Xaml.Controls.Grid? _rootGrid;

    /// <summary>Initializes a new instance of the <see cref="CircularGauge"/> class.</summary>
    public CircularGauge()
    {
        DefaultStyleKey = typeof(CircularGauge);
        Loaded += OnWindowChanged;
        Unloaded += OnWindowChanged;
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Moves the pointer to the new reading, limited to the scale range.</summary>
    /// <param name="e">The property change data. The new value must be a double.</param>
    public void OnValueChanged(DependencyPropertyChangedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        MovePointer(ScaleStartAngle + GetSweepOffset((double)e.NewValue));
    }

    /// <summary>Locates the dial parts, draws the scale and range, and shows the reading.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        RemoveElements(_scaleElements);
        RemoveElements(_rangeElements);
        _rootGrid = GetTemplateChild("LayoutRoot") as Microsoft.UI.Xaml.Controls.Grid;
        _lightIndicator = GetTemplateChild("RangeIndicatorLight") as Ellipse;
        if (GetTemplateChild(Pointer) is UIElement pointer)
        {
            var transform = new TransformGroup();
            transform.Children.Add(_pointerRotation);
            transform.Children.Add(_pointerTranslation);
            pointer.RenderTransform = transform;
            Canvas.SetZIndex(pointer, PointerZIndex);
        }

        if (GetTemplateChild("PointerCap") is UIElement cap)
        {
            Canvas.SetZIndex(cap, PointerCapZIndex);
        }

        UpdatePointerTranslation();
        DrawScale();
        DrawRangeIndicator();

        var readingAngle = ScaleStartAngle + GetSweepOffset(Value);
        SetPointer(ResetPointerOnStartUp ? ScaleStartAngle : readingAngle);
        MovePointer(readingAngle);
    }

    /// <summary>Redraws the scale when a setting of its ticks or labels changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnScalePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        (d as CircularGauge)?.RefreshDialRange();

    /// <summary>Redraws the ranges and updates the light when a range setting changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    private static void OnRangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CircularGauge gauge)
        {
            return;
        }

        gauge.RefreshRangeIndicator();
        gauge.UpdateLight();
    }

    /// <summary>Redraws the whole dial and moves the pointer when a limit or an angle of the scale changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    private static void OnDialPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CircularGauge gauge)
        {
            return;
        }

        gauge.RefreshDialRange();
        gauge.RefreshRangeIndicator();
        gauge.MovePointer(gauge.ScaleStartAngle + gauge.GetSweepOffset(gauge.Value));
    }

    /// <summary>Keeps the pivot of the pointer in the dial center when its length changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPointerLengthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        (d as CircularGauge)?.UpdatePointerTranslation();

    /// <summary>Formats the reading again when the number of decimal places changes.</summary>
    /// <param name="d">The gauge.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnDecimalsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        (d as CircularGauge)?.UpdateValueText();

    /// <summary>Records a reading change for detection, and updates the text and the pointer.</summary>
    /// <param name="d">The gauge whose reading changed.</param>
    /// <param name="e">The property change data containing the new reading.</param>
    private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CircularGauge gauge)
        {
            return;
        }

        gauge._hasReading = true;
        gauge._hasReadingChanged = true;
        gauge.UpdateValueText();
        gauge.OnValueChanged(e);
    }

    /// <summary>Starts or stops checking for a reading that has stopped changing.</summary>
    /// <param name="d">The gauge whose detection setting changed.</param>
    /// <param name="e">The property change data containing the new detection setting.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnDetectValueOrErrorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        (d as CircularGauge)?.UpdateDetection();

    /// <summary>Runs the reading checks only while the gauge is in a window, so that the timer does not keep it alive.</summary>
    /// <param name="sender">The gauge.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnWindowChanged(object sender, RoutedEventArgs e) => UpdateDetection();

    /// <summary>Finds how far a value is along the scale.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The angle from the start of the scale.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double GetSweepOffset(double value) => GaugeGeometry.GetSweepOffset(value, MinValue, MaxValue, ScaleSweepAngle);

    /// <summary>Formats the reading for display.</summary>
    private void UpdateValueText() => ValueText = DecimalConverter.Format(Value, Decimals, CultureInfo.CurrentCulture);

    /// <summary>Moves the pivot of the pointer to the dial center.</summary>
    private void UpdatePointerTranslation() => _pointerTranslation.X = PointerLength / PointerCenterDivisor;

    /// <summary>Points the pointer at an angle without an animation.</summary>
    /// <param name="angle">The angle in degrees.</param>
    private void SetPointer(double angle)
    {
        if (_pointerStoryboard is { } storyboard)
        {
            _pointerStoryboard = null;
            storyboard.Completed -= OnPointerArrived;
            storyboard.Stop();
        }

        _pointerAngle = angle;
        _pointerRotation.Angle = angle;
    }

    /// <summary>Turns the pointer to an angle. The time grows with the distance.</summary>
    /// <param name="angle">The target angle in degrees.</param>
    private void MovePointer(double angle)
    {
        if (_rootGrid is null)
        {
            return;
        }

        var from = _pointerAngle;
        if (DoubleComparison.AreClose(angle, from))
        {
            UpdateLight();
            return;
        }

        SetPointer(from);
        _pointerAngle = angle;
        var animation = new DoubleAnimation { From = from, To = angle, Duration = new(GaugeGeometry.GetPointerDuration(from, angle)) };
        Storyboard.SetTarget(animation, _pointerRotation);
        Storyboard.SetTargetProperty(animation, nameof(RotateTransform.Angle));
        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);
        storyboard.Completed += OnPointerArrived;
        _pointerStoryboard = storyboard;
        storyboard.Begin();
    }

    /// <summary>Keeps the pointer at its target and updates the range light when the animation ends.</summary>
    /// <param name="sender">The animation.</param>
    /// <param name="e">The event data.</param>
    private void OnPointerArrived(object? sender, object e)
    {
        SetPointer(_pointerAngle);
        UpdateLight();
    }

    /// <summary>Gives the range light the color of the range that holds the reading, unless the pointer still moves.</summary>
    private void UpdateLight()
    {
        if (_lightIndicator is null || !_hasReading || _pointerStoryboard is not null)
        {
            return;
        }

        var optimalRange = GaugeGeometry.GetOptimalRange(MinValue, MaxValue, OptimalRangeStartValue, OptimalRangeEndValue);
        _lightIndicator.Fill = CreateLightBrush(
            GaugeGeometry.GetRange(Value, optimalRange) switch
            {
                GaugeRange.Above => AboveOptimalRangeColor,
                GaugeRange.Below => BelowOptimalRangeColor,
                _ => OptimalRangeColor,
            });
    }

    /// <summary>Runs the detection timer only while detection is on and the gauge is in a window.</summary>
    private void UpdateDetection()
    {
        if (!DetectValueOrError || !IsLoaded)
        {
            _detectionTimer?.Stop();
            return;
        }

        if (_detectionTimer is null)
        {
            _detectionTimer = DispatcherQueue.CreateTimer();
            _detectionTimer.Interval = TimeSpan.FromMilliseconds(DetectionIntervalMilliseconds);
            _detectionTimer.Tick += OnDetectionTick;
        }

        _unchangedChecks = 0;
        _detectionTimer.Start();
    }

    /// <summary>Shows an error when the reading has not changed for too long, and hides it after a change.</summary>
    /// <param name="sender">The timer.</param>
    /// <param name="args">The event data.</param>
    private void OnDetectionTick(DispatcherQueueTimer sender, object args)
    {
        var (unchangedChecks, isError) = GaugeGeometry.CheckReading(_hasReadingChanged, _unchangedChecks, DetectionTimeOut);
        _unchangedChecks = unchangedChecks;
        _hasReadingChanged = false;
        if (isError is not { } showError)
        {
            return;
        }

        ShowError = showError ? Visibility.Visible : Visibility.Collapsed;
    }
}
