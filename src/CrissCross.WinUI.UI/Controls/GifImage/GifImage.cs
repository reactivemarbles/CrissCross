// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using NativeImage = Microsoft.UI.Xaml.Controls.Image;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a GIF with playback controls, an optional border and rounded corners.</summary>
/// <remarks>
/// To follow downloads, failures and playback, add handlers to the control with <see cref="AnimationBehavior"/>.
/// </remarks>
[TemplatePart(Name = ImagePartName, Type = typeof(NativeImage))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class GifImage : Control
{
    /// <summary>Property for <see cref="Source"/>.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(Uri),
        typeof(GifImage),
        new(null, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="Stretch"/>.</summary>
    public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
        nameof(Stretch),
        typeof(Stretch),
        typeof(GifImage),
        new(Stretch.Uniform));

    /// <summary>Property for <see cref="StretchDirection"/>.</summary>
    public static readonly DependencyProperty StretchDirectionProperty = DependencyProperty.Register(
        nameof(StretchDirection),
        typeof(StretchDirection),
        typeof(GifImage),
        new(StretchDirection.Both));

    /// <summary>Property for <see cref="InnerCornerRadius"/>. The control sets it.</summary>
    public static readonly DependencyProperty InnerCornerRadiusProperty = DependencyProperty.Register(
        nameof(InnerCornerRadius),
        typeof(CornerRadius),
        typeof(GifImage),
        new(default(CornerRadius)));

    /// <summary>Property for <see cref="RepeatBehavior"/>.</summary>
    public static readonly DependencyProperty RepeatBehaviorProperty = DependencyProperty.Register(
        nameof(RepeatBehavior),
        typeof(RepeatBehavior),
        typeof(GifImage),
        new(default(RepeatBehavior), OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AnimationSpeedRatio"/>.</summary>
    public static readonly DependencyProperty AnimationSpeedRatioProperty = DependencyProperty.Register(
        nameof(AnimationSpeedRatio),
        typeof(double?),
        typeof(GifImage),
        new(null, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AnimationDuration"/>.</summary>
    public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.Register(
        nameof(AnimationDuration),
        typeof(Duration?),
        typeof(GifImage),
        new(null, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AnimateInDesignMode"/>.</summary>
    public static readonly DependencyProperty AnimateInDesignModeProperty = DependencyProperty.Register(
        nameof(AnimateInDesignMode),
        typeof(bool),
        typeof(GifImage),
        new(false, OnPlaybackSettingChanged));

    /// <summary>Property for <see cref="AutoStart"/>.</summary>
    public static readonly DependencyProperty AutoStartProperty = DependencyProperty.Register(
        nameof(AutoStart),
        typeof(bool),
        typeof(GifImage),
        new(true, OnPlaybackSettingChanged));

    /// <summary>The name of the image in the template.</summary>
    private const string ImagePartName = "PART_Image";

    /// <summary>The template image that shows the animation.</summary>
    private NativeImage? _image;

    /// <summary>Initializes a new instance of the <see cref="GifImage"/> class.</summary>
    public GifImage()
    {
        DefaultStyleKey = typeof(GifImage);
        _ = RegisterPropertyChangedCallback(CornerRadiusProperty, OnBorderShapeChanged);
        _ = RegisterPropertyChangedCallback(BorderThicknessProperty, OnBorderShapeChanged);
    }

    /// <summary>Gets or sets the file, application file or web address of the image.</summary>
    /// <value>The image URI, or null to clear the source.</value>
    /// <remarks>
    /// Use <c>ms-appx:///</c> for a file of the application. A relative address starts at the markup that holds the control.
    /// </remarks>
    public Uri? Source
    {
        get => (Uri?)GetValue(SourceProperty);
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

    /// <summary>Gets or sets how long or how often the animation repeats.</summary>
    /// <value>A repeat count, a time limit or continuous playback. The default follows the GIF's repeat setting.</value>
    public RepeatBehavior RepeatBehavior
    {
        get => (RepeatBehavior)GetValue(RepeatBehaviorProperty);
        set => SetValue(RepeatBehaviorProperty, value);
    }

    /// <summary>Gets or sets the playback speed multiplier.</summary>
    /// <value>The multiplier, or null for normal speed. Two plays twice as fast.</value>
    public double? AnimationSpeedRatio
    {
        get => (double?)GetValue(AnimationSpeedRatioProperty);
        set => SetValue(AnimationSpeedRatioProperty, value);
    }

    /// <summary>Gets or sets the duration of one pass through the frames.</summary>
    /// <value>The duration, or null to use the delays in the GIF.</value>
    public Duration? AnimationDuration
    {
        get => (Duration?)GetValue(AnimationDurationProperty);
        set => SetValue(AnimationDurationProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the GIF plays in a XAML designer.</summary>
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

    /// <summary>Gets the radii that round the image inside the border.</summary>
    public CornerRadius InnerCornerRadius
    {
        get => (CornerRadius)GetValue(InnerCornerRadiusProperty);
        private set => SetValue(InnerCornerRadiusProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Subtracts half the border thickness from the outer radii.</summary>
    /// <param name="outer">The outer radii.</param>
    /// <param name="thickness">The border thickness. Each corner uses the side that starts at it, clockwise.</param>
    /// <returns>The inner radii in whole units. They are not below zero.</returns>
    internal static CornerRadius GetInnerCornerRadius(CornerRadius outer, Thickness thickness) =>
        new(
            GetInnerRadius(outer.TopLeft, thickness.Left),
            GetInnerRadius(outer.TopRight, thickness.Top),
            GetInnerRadius(outer.BottomRight, thickness.Right),
            GetInnerRadius(outer.BottomLeft, thickness.Bottom));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _image = GetTemplateChild(ImagePartName) as NativeImage;
        UpdateImage();
    }

    /// <summary>Subtracts half the border thickness from an outer radius.</summary>
    /// <param name="outer">The outer radius.</param>
    /// <param name="thickness">The border thickness.</param>
    /// <returns>The inner radius in whole units. It is not below zero.</returns>
    private static double GetInnerRadius(double outer, double thickness)
    {
        const double borderMidpointDivisor = 2.0;

        return Math.Max(0, Math.Round(outer - (thickness / borderMidpointDivisor)));
    }

    /// <summary>Updates the inner radii after the border changed.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="property">The changed property.</param>
    private static void OnBorderShapeChanged(DependencyObject sender, DependencyProperty property)
    {
        var control = (GifImage)sender;
        control.InnerCornerRadius = GetInnerCornerRadius(control.CornerRadius, control.BorderThickness);
    }

    /// <summary>Passes a changed setting to the template image.</summary>
    /// <param name="d">The control.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPlaybackSettingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        (d as GifImage)?.UpdateImage();

    /// <summary>Copies the playback settings to the template image. Settings that did not change have no effect.</summary>
    private void UpdateImage()
    {
        if (_image is null)
        {
            return;
        }

        AnimationBehavior.SetAnimateInDesignMode(_image, AnimateInDesignMode);
        AnimationBehavior.SetAutoStart(_image, AutoStart);
        AnimationBehavior.SetRepeatBehavior(_image, RepeatBehavior);
        AnimationBehavior.SetAnimationSpeedRatio(_image, AnimationSpeedRatio);
        AnimationBehavior.SetAnimationDuration(_image, AnimationDuration);
        var source = UriLoader.Resolve(Source, BaseUri);
        if (AnimationBehavior.GetSourceUri(_image) == source)
        {
            // The framework treats an equal address as a change, which would load the image again.
            return;
        }

        AnimationBehavior.SetSourceUri(_image, source);
    }
}
