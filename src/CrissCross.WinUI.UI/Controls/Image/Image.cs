// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays an image with a border and independently rounded corners.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "StretchDirectionStates", Name = "BothDirections")]
[TemplateVisualState(GroupName = "StretchDirectionStates", Name = "OneDirection")]
public partial class Image : Control
{
    /// <summary>Identifies the dependency property for the displayed image source.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(ImageSource),
        typeof(Image),
        new(null));

    /// <summary>Identifies the dependency property that controls how the image fills its bounds.</summary>
    /// <seealso cref="Viewbox.Stretch" />
    public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
        nameof(Stretch),
        typeof(Stretch),
        typeof(Image),
        new(Stretch.Uniform));

    /// <summary>Identifies the dependency property that limits the directions in which the image can scale.</summary>
    public static readonly DependencyProperty StretchDirectionProperty = DependencyProperty.Register(
        nameof(StretchDirection),
        typeof(StretchDirection),
        typeof(Image),
        new(StretchDirection.Both, static (d, _) => ((Image)d).UpdateStates()));

    /// <summary>Identifies the dependency property for the corner radii inside the border.</summary>
    public static readonly DependencyProperty InnerCornerRadiusProperty = DependencyProperty.Register(
        nameof(InnerCornerRadius),
        typeof(CornerRadius),
        typeof(Image),
        new(default(CornerRadius)));

    /// <summary>The share of the two adjacent border sides that reaches into a corner.</summary>
    private const double AdjacentSidesShare = 0.25D;

    /// <summary>Initializes a new instance of the <see cref="Image"/> class.</summary>
    public Image()
    {
        DefaultStyleKey = typeof(Image);
        _ = RegisterPropertyChangedCallback(CornerRadiusProperty, OnBorderChanged);
        _ = RegisterPropertyChangedCallback(BorderThicknessProperty, OnBorderChanged);
    }

    /// <summary>Gets or sets the image to display. It is unset by default.</summary>
    public ImageSource? Source
    {
        get => (ImageSource?)GetValue(SourceProperty);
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

    /// <summary>Gets the rounded corners of the image inside its border.</summary>
    public CornerRadius InnerCornerRadius => (CornerRadius)GetValue(InnerCornerRadiusProperty);

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Gets the radius of a corner inside the border.</summary>
    /// <param name="outerRadius">The radius outside the border.</param>
    /// <param name="firstSide">The thickness of one side at the corner.</param>
    /// <param name="secondSide">The thickness of the other side at the corner.</param>
    /// <returns>The outer radius less half the border thickness, in whole units and never negative.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double GetInnerRadius(double outerRadius, double firstSide, double secondSide) =>
        Math.Max(0D, Math.Round(outerRadius - ((firstSide + secondSide) * AdjacentSidesShare), 0));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Updates the inner corners after a change of the border.</summary>
    /// <param name="sender">The image.</param>
    /// <param name="property">The property that changed.</param>
    private static void OnBorderChanged(DependencyObject sender, DependencyProperty property)
    {
        var image = (Image)sender;
        var outer = image.CornerRadius;
        var border = image.BorderThickness;
        image.SetValue(
            InnerCornerRadiusProperty,
            new CornerRadius(
                GetInnerRadius(outer.TopLeft, border.Left, border.Top),
                GetInnerRadius(outer.TopRight, border.Top, border.Right),
                GetInnerRadius(outer.BottomRight, border.Right, border.Bottom),
                GetInnerRadius(outer.BottomLeft, border.Bottom, border.Left)));
    }

    /// <summary>Uses the element that can limit the scale only when the direction is limited.</summary>
    private void UpdateStates() =>
        _ = VisualStateManager.GoToState(this, StretchDirection == StretchDirection.Both ? "BothDirections" : "OneDirection", false);
}
