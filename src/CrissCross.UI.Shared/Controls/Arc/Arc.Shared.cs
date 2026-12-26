// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws an arc between two angles.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class Arc
{
    /// <summary>Identifies the <see cref="StartAngle"/> dependency property.</summary>
    public static readonly DependencyProperty StartAngleProperty = DependencyProperty.Register(
        nameof(StartAngle),
        typeof(double),
        typeof(Arc),
        new(0.0D, PropertyChangedCallback));

    /// <summary>Identifies the <see cref="EndAngle"/> dependency property.</summary>
    public static readonly DependencyProperty EndAngleProperty = DependencyProperty.Register(
        nameof(EndAngle),
        typeof(double),
        typeof(Arc),
        new(0.0D, PropertyChangedCallback));

    /// <summary>Identifies the <see cref="SweepDirection"/> dependency property.</summary>
    public static readonly DependencyProperty SweepDirectionProperty = DependencyProperty.Register(
        nameof(SweepDirection),
        typeof(SweepDirection),
        typeof(Arc),
        new(SweepDirection.Clockwise, PropertyChangedCallback));

    /// <summary>The number of degrees in a full circle.</summary>
    private const double DegreesInFullCircle = 360D;

    /// <summary>The number of degrees in a half circle.</summary>
    private const double DegreesInHalfCircle = 180D;

    /// <summary>The number of degrees in a right angle.</summary>
    private const double DegreesInRightAngle = 90D;

    /// <summary>The divisor used to convert a diameter to a radius.</summary>
    private const double RadiusDivisor = 2D;

    /// <summary>Gets or sets the arc's start angle in degrees. The default is zero.</summary>
    public double StartAngle
    {
        get => (double)GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    /// <summary>Gets or sets the arc's end angle in degrees. The default is zero.</summary>
    public double EndAngle
    {
        get => (double)GetValue(EndAngleProperty);
        set => SetValue(EndAngleProperty, value);
    }

    /// <summary>Gets or sets the direction of the arc. The default is clockwise.</summary>
    public SweepDirection SweepDirection
    {
        get => (SweepDirection)GetValue(SweepDirectionProperty);
        set => SetValue(SweepDirectionProperty, value);
    }

    /// <summary>Gets a value indicating whether the larger arc sweep is selected.</summary>
    /// <value><c>true</c> when the start and end angles differ by more than 180 degrees; otherwise, <c>false</c>.</value>
    public bool IsLargeArc { get; internal set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
