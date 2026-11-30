// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a GIF with playback controls, an optional border and rounded corners.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class GifImage : Control
{
    /// <summary>Property for <see cref="Source"/>.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(Uri),
        typeof(GifImage),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
            null,
            null),
        null);

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius),
        typeof(CornerRadius),
        typeof(GifImage),
        new(new CornerRadius(0), new PropertyChangedCallback(OnCornerRadiusChanged)));

    /// <summary>Property for <see cref="Stretch"/>.</summary>
    /// <seealso cref="Viewbox.Stretch" />
    public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
        nameof(Stretch),
        typeof(Stretch),
        typeof(GifImage),
        new FrameworkPropertyMetadata(
            Stretch.Uniform,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
        null);

    /// <summary>Property for <see cref="StretchDirection"/>.</summary>
    public static readonly DependencyProperty StretchDirectionProperty = DependencyProperty.Register(
        nameof(StretchDirection),
        typeof(StretchDirection),
        typeof(GifImage),
        new FrameworkPropertyMetadata(
            StretchDirection.Both,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
        null);

    /// <summary>Key used to update the read-only radius for the image mask.</summary>
    public static readonly DependencyPropertyKey InnerCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(InnerCornerRadius),
        typeof(CornerRadius),
        typeof(GifImage),
        new(new CornerRadius(0)));

    /// <summary>Property for the corner radii of the inner image mask.</summary>
    public static readonly DependencyProperty InnerCornerRadiusProperty =
        InnerCornerRadiusPropertyKey.DependencyProperty;

    /// <summary>Property for <see cref="RepeatBehavior"/>.</summary>
    public static readonly DependencyProperty RepeatBehaviorProperty = DependencyProperty.Register(
        nameof(RepeatBehavior),
        typeof(RepeatBehavior),
        typeof(GifImage),
        new(default(RepeatBehavior)));

    /// <summary>Property for <see cref="AnimationSpeedRatio"/>.</summary>
    public static readonly DependencyProperty AnimationSpeedRatioProperty = DependencyProperty.Register(
        nameof(AnimationSpeedRatio),
        typeof(double?),
        typeof(GifImage),
        new(null));

    /// <summary>Property for <see cref="AnimationDuration"/>.</summary>
    public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.Register(
        nameof(AnimationDuration),
        typeof(Duration?),
        typeof(GifImage),
        new(null));

    /// <summary>Property for <see cref="AnimateInDesignMode"/>.</summary>
    public static readonly DependencyProperty AnimateInDesignModeProperty = DependencyProperty.Register(
        nameof(AnimateInDesignMode),
        typeof(bool),
        typeof(GifImage),
        new FrameworkPropertyMetadata(false));

    /// <summary>Property for <see cref="AutoStart"/>.</summary>
    public static readonly DependencyProperty AutoStartProperty = DependencyProperty.Register(
        nameof(AutoStart),
        typeof(bool),
        typeof(GifImage),
        new(true));

    /// <summary>Gets or sets the file, application resource or web address of the image.</summary>
    /// <value>The image URI, or null to clear the source.</value>
    public Uri Source
    {
        get => (Uri)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Gets or sets how the image fills the available area. The default preserves its proportions.</summary>
    public Stretch Stretch
    {
        get => (Stretch)GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    /// <summary>Gets or sets whether the image can scale up, down or both. The default allows both directions.</summary>
    /// <remarks>Use one direction to keep the image from growing above or shrinking below its native size.</remarks>
    public StretchDirection StretchDirection
    {
        get => (StretchDirection)GetValue(StretchDirectionProperty);
        set => SetValue(StretchDirectionProperty, value);
    }

    /// <summary>Gets or sets the outer radius of each corner. The default gives square corners.</summary>
    /// <value>The four radii in device-independent pixels. The template border scales large radii to fit.</value>
    /// <remarks>Changing these radii also adjusts the image mask for the border thickness.</remarks>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>Gets or sets how long or how often the animation repeats.</summary>
    /// <value>A repeat count, a time limit or continuous playback. The default follows the GIF's repeat setting.</value>
    public RepeatBehavior RepeatBehavior
    {
        get => (RepeatBehavior)GetValue(RepeatBehaviorProperty);
        set => SetValue(RepeatBehaviorProperty, value);
    }

    /// <summary>Gets or sets the optional animation speed ratio for a custom template.</summary>
    /// <value>The speed multiplier, or null if none is set.</value>
    /// <remarks>The default template does not use this property.</remarks>
    public double? AnimationSpeedRatio
    {
        get => (double?)GetValue(AnimationSpeedRatioProperty);
        set => SetValue(AnimationSpeedRatioProperty, value);
    }

    /// <summary>Gets or sets the optional animation duration for a custom template.</summary>
    /// <value>The requested duration, or null if none is set.</value>
    /// <remarks>The default template does not use this property.</remarks>
    public Duration? AnimationDuration
    {
        get => (Duration?)GetValue(AnimationDurationProperty);
        set => SetValue(AnimationDurationProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the GIF plays in the XAML designer.</summary>
    /// <value>True to enable playback in the designer; otherwise, false. The default is false.</value>
    public bool AnimateInDesignMode
    {
        get => (bool)GetValue(AnimateInDesignModeProperty);
        set => SetValue(AnimateInDesignModeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether playback starts when the animation loads.</summary>
    /// <value>True to start without a separate play request; otherwise, false. The default is true.</value>
    public bool AutoStart
    {
        get => (bool)GetValue(AutoStartProperty);
        set => SetValue(AutoStartProperty, value);
    }

    /// <summary>Gets the radii used to round the image mask inside the border.</summary>
    internal CornerRadius InnerCornerRadius => (CornerRadius)GetValue(InnerCornerRadiusProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Updates the mask radii by subtracting half the border thickness from the corresponding outer radii.</summary>
    /// <param name="d">The image control whose outer corner radii changed.</param>
    /// <param name="e">The property change containing the new outer radii.</param>
    private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        const double borderMidpointDivisor = 2.0;

        var thickness = (Thickness)d.GetValue(BorderThicknessProperty);
        var outerRarius = (CornerRadius)e.NewValue;

        d.SetValue(
            InnerCornerRadiusPropertyKey,
            new CornerRadius(
                topLeft: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.TopLeft - (thickness.Left / borderMidpointDivisor), 0)),
                topRight: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.TopRight - (thickness.Top / borderMidpointDivisor), 0)),
                bottomRight: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.BottomRight - (thickness.Right / borderMidpointDivisor), 0)),
                bottomLeft: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.BottomLeft - (thickness.Bottom / borderMidpointDivisor), 0))));
    }
}
