// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Designer;
#else
using CrissCross.WinUI.UI.Designer;
#endif
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Applies design-time brushes in the XAML designer without changing the runtime appearance.</summary>
public static class Design
{
    /// <summary>Gets the attached property that holds a design-time background brush.</summary>
    public static DependencyProperty BackgroundProperty { get; } =
        DependencyProperty.RegisterAttached(
            "Background",
            typeof(Brush),
            typeof(Design),
            new(null, OnBackgroundPropertyChanged));

    /// <summary>Gets the attached property that holds a design-time foreground brush.</summary>
    public static DependencyProperty ForegroundProperty { get; } =
        DependencyProperty.RegisterAttached(
            "Foreground",
            typeof(Brush),
            typeof(Design),
            new(null, OnForegroundPropertyChanged));

    /// <summary>Gets the design-time background brush.</summary>
    /// <param name="dependencyObject">The object whose attached brush to read.</param>
    /// <returns>The attached brush, or <see langword="null"/> if none is set.</returns>
    public static Brush? GetBackground(DependencyObject dependencyObject) =>
        dependencyObject?.GetValue(BackgroundProperty) as Brush;

    /// <summary>Sets the background brush to apply in the XAML designer.</summary>
    /// <param name="dependencyObject">The object on which to set the attached brush.</param>
    /// <param name="value">The brush to apply, or <see langword="null"/> for no brush.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetBackground(DependencyObject dependencyObject, Brush? value) =>
        dependencyObject?.SetValue(BackgroundProperty, value);

    /// <summary>Gets the design-time foreground brush.</summary>
    /// <param name="dependencyObject">The object whose attached brush to read.</param>
    /// <returns>The attached brush, or <see langword="null"/> if none is set.</returns>
    public static Brush? GetForeground(DependencyObject dependencyObject) =>
        dependencyObject?.GetValue(ForegroundProperty) as Brush;

    /// <summary>Sets the foreground brush to apply in the XAML designer.</summary>
    /// <param name="dependencyObject">The object on which to set the attached brush.</param>
    /// <param name="value">The brush to apply, or <see langword="null"/> for no brush.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetForeground(DependencyObject dependencyObject, Brush? value) =>
        dependencyObject?.SetValue(ForegroundProperty, value);

    /// <summary>Copies the attached brush to the object's background property in design mode.</summary>
    /// <param name="d">The object whose attached background changed.</param>
    /// <param name="e">The change that supplies the new brush.</param>
    private static void OnBackgroundPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (!DesignerHelper.IsInDesignMode)
        {
            return;
        }

        Apply(d, FindBackgroundProperty(d), e.NewValue as Brush);
    }

    /// <summary>Copies the attached brush to the object's foreground property in design mode.</summary>
    /// <param name="d">The object whose attached foreground changed.</param>
    /// <param name="e">The change that supplies the new brush.</param>
    private static void OnForegroundPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (!DesignerHelper.IsInDesignMode)
        {
            return;
        }

        Apply(d, FindForegroundProperty(d), e.NewValue as Brush);
    }

    /// <summary>Sets the brush of an element, or returns to the brush of its style.</summary>
    /// <param name="target">The element.</param>
    /// <param name="property">The property of the element that takes the brush, or null when it has none.</param>
    /// <param name="brush">The brush, or null to return to the style.</param>
    private static void Apply(DependencyObject target, DependencyProperty? property, Brush? brush)
    {
        if (property is null)
        {
            return;
        }

        if (brush is null)
        {
            target.ClearValue(property);
            return;
        }

        target.SetValue(property, brush);
    }

    /// <summary>Finds the property that holds the background of an element.</summary>
    /// <param name="target">The element.</param>
    /// <returns>The property, or null when the element has no background.</returns>
    private static DependencyProperty? FindBackgroundProperty(DependencyObject target) => target switch
    {
        Control => Control.BackgroundProperty,
        Panel => Panel.BackgroundProperty,
        Microsoft.UI.Xaml.Controls.Border => Microsoft.UI.Xaml.Controls.Border.BackgroundProperty,
        ContentPresenter => ContentPresenter.BackgroundProperty,
        _ => null,
    };

    /// <summary>Finds the property that holds the text or fill color of an element.</summary>
    /// <param name="target">The element.</param>
    /// <returns>The property, or null when the element has no foreground.</returns>
    private static DependencyProperty? FindForegroundProperty(DependencyObject target) => target switch
    {
        Control => Control.ForegroundProperty,
        Microsoft.UI.Xaml.Controls.TextBlock => Microsoft.UI.Xaml.Controls.TextBlock.ForegroundProperty,
        RichTextBlock => RichTextBlock.ForegroundProperty,
        ContentPresenter => ContentPresenter.ForegroundProperty,
        IconElement => IconElement.ForegroundProperty,
        TextElement => TextElement.ForegroundProperty,
        _ => null,
    };
}
