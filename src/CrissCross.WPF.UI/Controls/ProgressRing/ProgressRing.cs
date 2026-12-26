// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Rotating loading ring.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(ProgressRing), "ProgressRing.bmp")]
public partial class ProgressRing : System.Windows.Controls.Control
{
    /// <summary>Property for <see cref="IsIndeterminate"/>.</summary>
    public static readonly DependencyProperty IsIndeterminateProperty = DependencyProperty.Register(
        nameof(IsIndeterminate),
        typeof(bool),
        typeof(ProgressRing),
        new(false, Callbacks.OnIsIndeterminateChanged));

    /// <summary>Property for backward compatibility with common ProgressRing templates expecting IsActive.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(ProgressRing),
        new(false, Callbacks.OnIsActiveChanged));

    /// <summary>Property for <see cref="CoverRingStroke"/>.</summary>
    public static readonly DependencyProperty CoverRingStrokeProperty = DependencyProperty.Register(
        nameof(CoverRingStroke),
        typeof(Brush),
        typeof(ProgressRing),
        new FrameworkPropertyMetadata(
            Brushes.Black,
            FrameworkPropertyMetadataOptions.AffectsRender
                | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender
                | FrameworkPropertyMetadataOptions.Inherits));

    /// <summary>Property for <see cref="CoverRingVisibility"/>.</summary>
    public static readonly DependencyProperty CoverRingVisibilityProperty = DependencyProperty.Register(
        nameof(CoverRingVisibility),
        typeof(Visibility),
        typeof(ProgressRing),
        new(System.Windows.Visibility.Visible));

    /// <summary>Gets or sets background ring fill.</summary>
    public Brush CoverRingStroke
    {
        get => (Brush)GetValue(CoverRingStrokeProperty);
        set => SetValue(CoverRingStrokeProperty, value);
    }

    /// <summary>Re-draws end angle depending on <see cref="Progress"/>.</summary>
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

        var endAngle = DegreesPerProgressPercent * percentage;
        if (endAngle >= FullCircleDegrees)
        {
            endAngle = MaximumArcDegrees;
        }

        EngAngle = endAngle;
    }

    /// <summary>Contains dependency-property callbacks that must run after static field initialization.</summary>
    private static class Callbacks
    {
        /// <summary>Keeps <see cref="IsActive"/> synchronized with <see cref="IsIndeterminate"/>.</summary>
        /// <param name="dependencyObject">The progress ring.</param>
        /// <param name="e">The property-change data.</param>
        public static void OnIsIndeterminateChanged(
            DependencyObject dependencyObject,
            DependencyPropertyChangedEventArgs e)
        {
            if (dependencyObject is not ProgressRing progressRing || e.NewValue is not bool isIndeterminate)
            {
                return;
            }

            progressRing.SetCurrentValue(IsActiveProperty, isIndeterminate);
        }

        /// <summary>Keeps <see cref="IsIndeterminate"/> synchronized with <see cref="IsActive"/>.</summary>
        /// <param name="dependencyObject">The progress ring.</param>
        /// <param name="e">The property-change data.</param>
        public static void OnIsActiveChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            if (dependencyObject is not ProgressRing progressRing || e.NewValue is not bool isActive)
            {
                return;
            }

            progressRing.SetCurrentValue(IsIndeterminateProperty, isActive);
        }
    }
}
