// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Markup;
#else
namespace CrissCross.WPF.UI.Markup;
#endif

/// <summary>Applies design-time brushes in the XAML designer without changing the runtime appearance.</summary>
public static class Design
{
    /// <summary>The process name prefix used to detect Visual Studio.</summary>
    private const string DesignProcessName = "devenv";

    /// <summary>The cached design mode result, or null before the first check.</summary>
    private static bool? _inDesignMode;

    /// <summary>Gets the attached property that holds a design-time background brush.</summary>
    public static DependencyProperty BackgroundProperty { get; } =
        DependencyProperty.RegisterAttached(
            "Background",
            typeof(Brush),
            typeof(Design),
            new(OnBackgroundPropertyChanged));

    /// <summary>Gets the attached property that holds a design-time foreground brush.</summary>
    public static DependencyProperty ForegroundProperty { get; } =
        DependencyProperty.RegisterAttached(
            "Foreground",
            typeof(Brush),
            typeof(Design),
            new(OnForegroundPropertyChanged));

    /// <summary>Gets a value indicating whether WPF reports design mode or the process name identifies Visual Studio.</summary>
    private static bool InDesignMode
    {
        get
        {
            if (_inDesignMode.HasValue)
            {
                return _inDesignMode.Value;
            }

            var inDesignMode = (bool)
                DependencyPropertyDescriptor
                    .FromProperty(DesignerProperties.IsInDesignModeProperty, typeof(FrameworkElement))
                    .Metadata.DefaultValue;

            if (
                !inDesignMode
                && Process
                    .GetCurrentProcess()
                    .ProcessName.StartsWith(DesignProcessName, System.StringComparison.Ordinal))
            {
                inDesignMode = true;
            }

            _inDesignMode = inDesignMode;
            return inDesignMode;
        }
    }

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
    private static void OnBackgroundPropertyChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e)
    {
        if (!InDesignMode)
        {
            return;
        }

        d?.GetType()?.GetProperty("Background")?.SetValue(d, e.NewValue, null);
    }

    /// <summary>Copies the attached brush to the object's foreground property in design mode.</summary>
    /// <param name="d">The object whose attached foreground changed.</param>
    /// <param name="e">The change that supplies the new brush.</param>
    private static void OnForegroundPropertyChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e)
    {
        if (!InDesignMode)
        {
            return;
        }

        d?.GetType()?.GetProperty("Foreground")?.SetValue(d, e.NewValue, null);
    }
}
