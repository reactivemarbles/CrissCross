// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Rotating loading ring.</summary>
[TemplateVisualState(GroupName = "ProgressStates", Name = "Determinate")]
[TemplateVisualState(GroupName = "ProgressStates", Name = "Indeterminate")]
[TemplateVisualState(GroupName = "ProgressStates", Name = "IndeterminateStopped")]
public partial class ProgressRing : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Property for <see cref="IsIndeterminate"/>.</summary>
    public static readonly DependencyProperty IsIndeterminateProperty = DependencyProperty.Register(
        nameof(IsIndeterminate),
        typeof(bool),
        typeof(ProgressRing),
        new(false, static (d, e) => ((ProgressRing)d).OnActiveChanged((bool)e.NewValue)));

    /// <summary>Property for backward compatibility with common ProgressRing templates expecting IsActive.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(ProgressRing),
        new(false, static (d, e) => ((ProgressRing)d).OnActiveChanged((bool)e.NewValue)));

    /// <summary>Property for <see cref="CoverRingStroke"/>.</summary>
    public static readonly DependencyProperty CoverRingStrokeProperty = DependencyProperty.Register(
        nameof(CoverRingStroke),
        typeof(Brush),
        typeof(ProgressRing),
        new(null));

    /// <summary>Property for <see cref="CoverRingVisibility"/>.</summary>
    public static readonly DependencyProperty CoverRingVisibilityProperty = DependencyProperty.Register(
        nameof(CoverRingVisibility),
        typeof(Visibility),
        typeof(ProgressRing),
        new(Microsoft.UI.Xaml.Visibility.Visible));

    /// <summary>Initializes a new instance of the <see cref="ProgressRing"/> class.</summary>
    public ProgressRing()
    {
        DefaultStyleKey = typeof(ProgressRing);
        IsEnabledChanged += static (sender, _) => ((ProgressRing)sender).UpdateStates();
    }

    /// <summary>Gets or sets the brush of the full ring behind the arc.</summary>
    public Brush? CoverRingStroke
    {
        get => (Brush?)GetValue(CoverRingStrokeProperty);
        set => SetValue(CoverRingStrokeProperty, value);
    }

    /// <summary>Gets the end of the arc for a progress value.</summary>
    /// <param name="progress">The progress in percent. Values outside 0 to 100 count as the nearest limit.</param>
    /// <returns>The angle in degrees. A full ring stops just short of a full circle, which would draw nothing.</returns>
    internal static double GetEndAngle(double progress)
    {
        var angle = DegreesPerProgressPercent * Math.Min(Math.Max(progress, MinimumProgress), MaximumProgress);
        return angle >= FullCircleDegrees ? MaximumArcDegrees : angle;
    }

    /// <summary>Gets the visual state of a ring.</summary>
    /// <param name="isIndeterminate">Whether the ring shows no value.</param>
    /// <param name="isEnabled">Whether the ring is enabled.</param>
    /// <returns>The state name.</returns>
    internal static string GetProgressState(bool isIndeterminate, bool isEnabled)
    {
        if (!isIndeterminate)
        {
            return "Determinate";
        }

        return isEnabled ? "Indeterminate" : "IndeterminateStopped";
    }

    /// <summary>Re-draws end angle depending on <see cref="Progress"/>.</summary>
    protected void UpdateProgressAngle() => EngAngle = GetEndAngle(Progress);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Copies the new value to the other property, because both have the same meaning.</summary>
    /// <param name="isActive">The new value.</param>
    private void OnActiveChanged(bool isActive)
    {
        if (IsActive != isActive)
        {
            IsActive = isActive;
        }

        if (IsIndeterminate != isActive)
        {
            IsIndeterminate = isActive;
        }

        UpdateStates();
    }

    /// <summary>Shows the value, or turns the ring.</summary>
    private void UpdateStates() => _ = VisualStateManager.GoToState(this, GetProgressState(IsIndeterminate, IsEnabled), false);
}
