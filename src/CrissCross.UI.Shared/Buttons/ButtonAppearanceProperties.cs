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

/// <summary>Registers a button's appearance properties with its own dependency-property owner.</summary>
internal sealed class ButtonAppearanceProperties
{
    /// <summary>The outer corner radius of the default bezel.</summary>
    private const double OuterCornerRadius = 3D;

    /// <summary>The inner corner radius of the default bezel.</summary>
    private const double InnerCornerRadius = 2D;

    /// <summary>The default focus outline thickness.</summary>
    private const double OutlineThickness = 2D;

    /// <summary>Initializes a new instance of the <see cref="ButtonAppearanceProperties"/> class.</summary>
    /// <param name="ownerType">The button type owning the registrations.</param>
    /// <param name="focusThicknessMetadata">The platform's focus thickness and change callback.</param>
    /// <param name="focusBrushMetadata">The platform's focus brush default.</param>
    /// <param name="minorBrushMetadata">The platform's inner border brush default.</param>
    internal ButtonAppearanceProperties(Type ownerType, PropertyMetadata focusThicknessMetadata, PropertyMetadata focusBrushMetadata, PropertyMetadata minorBrushMetadata)
    {
        CornerRadius1 = DependencyProperty.Register(nameof(CornerRadius1), typeof(CornerRadius), ownerType, new(new CornerRadius(OuterCornerRadius)));
        CornerRadius2 = DependencyProperty.Register(nameof(CornerRadius2), typeof(CornerRadius), ownerType, new(new CornerRadius(InnerCornerRadius)));
        GlareBrush = DependencyProperty.Register(nameof(GlareBrush), typeof(Brush), ownerType, new(null));
        MinorBorderThickness1 = DependencyProperty.Register(nameof(MinorBorderThickness1), typeof(Thickness), ownerType, new(new Thickness(0.0)));
        FocusBorderThickness = DependencyProperty.Register(nameof(FocusBorderThickness), typeof(Thickness), ownerType, focusThicknessMetadata);
        FocusBrush = DependencyProperty.Register(nameof(FocusBrush), typeof(Brush), ownerType, focusBrushMetadata);
        MinorBorderBrush1 = DependencyProperty.Register(nameof(MinorBorderBrush1), typeof(Brush), ownerType, minorBrushMetadata);
    }

    /// <summary>Gets the outer corner radii property.</summary>
    internal DependencyProperty CornerRadius1 { get; }

    /// <summary>Gets the inner corner radii property.</summary>
    internal DependencyProperty CornerRadius2 { get; }

    /// <summary>Gets the glare highlight property.</summary>
    internal DependencyProperty GlareBrush { get; }

    /// <summary>Gets the inner border thickness property.</summary>
    internal DependencyProperty MinorBorderThickness1 { get; }

    /// <summary>Gets the hover and focus outline thickness property.</summary>
    internal DependencyProperty FocusBorderThickness { get; }

    /// <summary>Gets the focus outline brush property.</summary>
    internal DependencyProperty FocusBrush { get; }

    /// <summary>Gets the inner border brush property.</summary>
    internal DependencyProperty MinorBorderBrush1 { get; }

#if CRISSCROSS_WINUI
    /// <summary>Registers the appearance with WinUI brush factories.</summary>
    /// <param name="ownerType">The button type owning the registrations.</param>
    /// <param name="updateOutline">Updates the template after the focus outline changes.</param>
    /// <returns>The appearance properties owned by the button type.</returns>
    internal static ButtonAppearanceProperties CreateWithSystemBrushes(Type ownerType, PropertyChangedCallback updateOutline) => new(
        ownerType,
        new(new Thickness(OutlineThickness), updateOutline),
        PropertyMetadata.Create(static () => new SolidColorBrush(Microsoft.UI.Colors.Orange)),
        PropertyMetadata.Create(static () => new SolidColorBrush(Microsoft.UI.Colors.DimGray)));
#else
    /// <summary>Registers the appearance with WPF system brush defaults.</summary>
    /// <param name="ownerType">The button type owning the registrations.</param>
    /// <returns>The appearance properties owned by the button type.</returns>
    internal static ButtonAppearanceProperties CreateWithSystemBrushes(Type ownerType)
    {
        const double GradientAngle = 45D;
        var borderColor = SystemColors.ControlDarkDarkColor;
        return new(ownerType, new(new Thickness(OutlineThickness)), new(Brushes.Orange), new(new LinearGradientBrush(borderColor, borderColor, GradientAngle)));
    }
#endif
}
