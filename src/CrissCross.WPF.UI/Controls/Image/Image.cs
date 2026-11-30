// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays an image with a border and independently rounded corners.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class Image : Control
{
    /// <summary>Identifies the dependency property for the displayed image source.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(ImageSource),
        typeof(Image),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
            null,
            null),
        null);

    /// <summary>Identifies the dependency property for the outer corner radii.</summary>
    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius),
        typeof(CornerRadius),
        typeof(Image),
        new(new CornerRadius(0), new PropertyChangedCallback(OnCornerRadiusChanged)));

    /// <summary>Identifies the dependency property that controls how the image fills its bounds.</summary>
    /// <seealso cref="Viewbox.Stretch" />
    public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
        nameof(Stretch),
        typeof(Stretch),
        typeof(Image),
        new FrameworkPropertyMetadata(
            Stretch.Uniform,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
        null);

    /// <summary>Identifies the dependency property that limits the directions in which the image can scale.</summary>
    public static readonly DependencyProperty StretchDirectionProperty = DependencyProperty.Register(
        nameof(StretchDirection),
        typeof(StretchDirection),
        typeof(Image),
        new FrameworkPropertyMetadata(
            StretchDirection.Both,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
        null);

    /// <summary>DependencyPropertyKey for InnerCornerRadius property.</summary>
    public static readonly DependencyPropertyKey InnerCornerRadiusPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(InnerCornerRadius),
        typeof(CornerRadius),
        typeof(Image),
        new(new CornerRadius(0)));

    /// <summary>DependencyProperty for InnerCornerRadius property.</summary>
    public static readonly DependencyProperty InnerCornerRadiusProperty =
        InnerCornerRadiusPropertyKey.DependencyProperty;

    /// <summary>Divisor used to offset corner radius by half of the border thickness.</summary>
    private const double CornerRadiusThicknessDivisor = 2.0;

    /// <summary>Gets or sets the image to display. It is unset by default.</summary>
    public ImageSource Source
    {
        get => (ImageSource)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Gets or sets how the image fills the space. The default preserves its proportions and fits it entirely.</summary>
    public Stretch Stretch
    {
        get => (Stretch)GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }

    /// <summary>Gets or sets whether the image can scale above or below its native size.</summary>
    /// <value>Both directions are allowed by default. Restrict the direction to prevent shrinking or growing.</value>
    public StretchDirection StretchDirection
    {
        get => (StretchDirection)GetValue(StretchDirectionProperty);
        set => SetValue(StretchDirectionProperty, value);
    }

    /// <summary>Gets or sets the outside radius for each corner. The default makes all corners square.</summary>
    /// <remarks>The border scales radii that are too large so adjacent curves meet. Changing a radius also updates the inner mask.</remarks>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>Gets the rounded corners for the mask inside the image border.</summary>
    internal CornerRadius InnerCornerRadius => (CornerRadius)GetValue(InnerCornerRadiusProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Updates the inner radii by subtracting half the border thickness and rounding to nonnegative values.</summary>
    /// <param name="d">The image whose outer radii changed.</param>
    /// <param name="e">The change data that supplies the new outer radii.</param>
    private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var thickness = (Thickness)d.GetValue(BorderThicknessProperty);
        var outerRarius = (CornerRadius)e.NewValue;

        d.SetValue(
            InnerCornerRadiusPropertyKey,
            new CornerRadius(
                topLeft: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.TopLeft - (thickness.Left / CornerRadiusThicknessDivisor), 0)),
                topRight: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.TopRight - (thickness.Top / CornerRadiusThicknessDivisor), 0)),
                bottomRight: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.BottomRight - (thickness.Right / CornerRadiusThicknessDivisor), 0)),
                bottomLeft: Math.Max(
                    0,
                    (int)Math.Round(outerRarius.BottomLeft - (thickness.Bottom / CornerRadiusThicknessDivisor), 0))));
    }
}
