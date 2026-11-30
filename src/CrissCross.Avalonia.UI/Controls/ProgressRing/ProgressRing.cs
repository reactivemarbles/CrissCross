// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A ring that shows loading progress, either as a percentage or as an animation for work of unknown length.</summary>
[System.Diagnostics.DebuggerDisplay("ProgressRing: {Progress}")]
public class ProgressRing : TemplatedControl
{
    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly StyledProperty<double> ProgressProperty = AvaloniaProperty.Register<ProgressRing, double>(
        nameof(Progress),
        50D);

    /// <summary>Property for <see cref="IsIndeterminate"/>.</summary>
    public static readonly StyledProperty<bool> IsIndeterminateProperty = AvaloniaProperty.Register<ProgressRing, bool>(
        nameof(IsIndeterminate),
        false);

    /// <summary>Property for backward compatibility with common ProgressRing templates expecting IsActive.</summary>
    public static readonly StyledProperty<bool> IsActiveProperty = AvaloniaProperty.Register<ProgressRing, bool>(
        nameof(IsActive),
        false);

    /// <summary>Property for <see cref="EngAngle"/>.</summary>
    public static readonly StyledProperty<double> EngAngleProperty = AvaloniaProperty.Register<ProgressRing, double>(
        nameof(EngAngle),
        180.0D);

    /// <summary>Property for <see cref="IndeterminateAngle"/>.</summary>
    public static readonly StyledProperty<double> IndeterminateAngleProperty = AvaloniaProperty.Register<
        ProgressRing,
        double
    >(nameof(IndeterminateAngle), 180.0D);

    /// <summary>Property for <see cref="CoverRingStroke"/>.</summary>
    public static readonly StyledProperty<IBrush> CoverRingStrokeProperty = AvaloniaProperty.Register<
        ProgressRing,
        IBrush
    >(nameof(CoverRingStroke), Brushes.Black);

    /// <summary>Property for <see cref="CoverRingVisibility"/>.</summary>
    public static readonly StyledProperty<bool> CoverRingVisibilityProperty = AvaloniaProperty.Register<
        ProgressRing,
        bool
    >(nameof(CoverRingVisibility), true);

    /// <summary>Minimum accepted progress percentage.</summary>
    private const double MinimumProgress = 0D;

    /// <summary>Maximum accepted progress percentage.</summary>
    private const double MaximumProgress = 100D;

    /// <summary>Degrees represented by one percentage point.</summary>
    private const double DegreesPerPercent = 3.6D;

    /// <summary>Degrees in a full circle.</summary>
    private const double FullCircleDegrees = 360D;

    /// <summary>Maximum rendered arc angle.</summary>
    private const double MaximumArcDegrees = 359D;

    /// <summary>Initializes static members of the <see cref="ProgressRing"/> class.</summary>
    static ProgressRing()
    {
        _ = ProgressProperty.Changed.AddClassHandler<ProgressRing>(static (x, e) => x.UpdateProgressAngle());
        _ = IsIndeterminateProperty.Changed.AddClassHandler<ProgressRing>(
            static (x, e) => x.SetCurrentValue(IsActiveProperty, (bool)e.NewValue!));
        _ = IsActiveProperty.Changed.AddClassHandler<ProgressRing>(
            static (x, e) => x.SetCurrentValue(IsIndeterminateProperty, (bool)e.NewValue!));
    }

    /// <summary>Gets or sets the progress as a percentage. The arc treats values below 0 as 0 and above 100 as 100. The default is 50.</summary>
    public double Progress
    {
        get => GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the ring shows an animation instead of a percentage. The default is <see langword="false"/>.
    /// A change also sets <see cref="IsActive"/> to the same value.
    /// </summary>
    public bool IsIndeterminate
    {
        get => GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the ring is active. This is another name for <see cref="IsIndeterminate"/>, and the two stay equal.
    /// </summary>
    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    /// <summary>Gets or sets the end angle of the progress arc, in degrees. The default is 180. A change to <see cref="Progress"/> replaces this value.</summary>
    public double EngAngle
    {
        get => GetValue(EngAngleProperty);
        set => SetValue(EngAngleProperty, value);
    }

    /// <summary>Gets or sets the end angle of the arc in indeterminate mode, in degrees. The default is 180.</summary>
    public double IndeterminateAngle
    {
        get => GetValue(IndeterminateAngleProperty);
        set => SetValue(IndeterminateAngleProperty, value);
    }

    /// <summary>Gets or sets the brush for the background ring. The default is black.</summary>
    public IBrush CoverRingStroke
    {
        get => GetValue(CoverRingStrokeProperty);
        set => SetValue(CoverRingStrokeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the background ring is visible. The default is <see langword="true"/>.</summary>
    public bool CoverRingVisibility
    {
        get => GetValue(CoverRingVisibilityProperty);
        set => SetValue(CoverRingVisibilityProperty, value);
    }

    /// <summary>Sets <see cref="EngAngle"/> from <see cref="Progress"/>. A full circle is limited to 359 degrees.</summary>
    protected void UpdateProgressAngle()
    {
        var percentage = Progress;
        if (percentage > MaximumProgress)
        {
            percentage = MaximumProgress;
        }

        if (percentage < MinimumProgress)
        {
            percentage = MinimumProgress;
        }

        var endAngle = DegreesPerPercent * percentage;
        if (endAngle >= FullCircleDegrees)
        {
            endAngle = MaximumArcDegrees;
        }

        EngAngle = endAngle;
    }
}
