// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

global using System.Windows.Input;
#if REACTIVE_SHIM
global using CrissCross.Reactive.Maui.UI.Resources.Styles;
#else
global using CrissCross.Maui.UI.Resources.Styles;
#endif
global using Microsoft.Maui.Controls;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI;
#else
namespace CrissCross.Maui.UI;
#endif

/// <summary>Provides registration helpers for CrissCross MAUI UI resources.</summary>
public static class MauiUiAppBuilderExtensions
{
    /// <summary>Adds CrissCross MAUI UI setup methods to a MAUI app builder.</summary>
    /// <param name="builder">The MAUI app builder to configure.</param>
    extension(MauiAppBuilder builder)
    {
        /// <summary>Registers the fonts that CrissCross MAUI UI uses: <c>OpenSans-Regular.ttf</c> with the alias <c>OpenSansRegular</c>.</summary>
        /// <returns>The same builder, so that you can chain more calls.</returns>
        /// <exception cref="ArgumentNullException">The builder is <see langword="null"/>.</exception>
        public MauiAppBuilder UseCrissCrossMauiUi()
        {
            ArgumentNullException.ThrowIfNull(builder);
            return builder.ConfigureFonts(static fonts => fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"));
        }
    }

    /// <summary>Adds methods that load CrissCross MAUI UI styles and theme colors into a resource dictionary.</summary>
    /// <param name="resources">The resource dictionary to update.</param>
    extension(ResourceDictionary resources)
    {
        /// <summary>
        /// Adds the base CrissCross resources and a theme that follows the application's requested theme (light or dark).
        /// The theme changes when the requested theme changes. If there is no current application, the light theme is used and no changes are followed.
        /// </summary>
        /// <returns>The same resource dictionary.</returns>
        /// <exception cref="ArgumentNullException">The resource dictionary is <see langword="null"/>.</exception>
        public ResourceDictionary UseCrissCrossMauiUiResources()
        {
            ArgumentNullException.ThrowIfNull(resources);
            EnsureBaseResources(resources);
            UseSystemThemeResources(resources, ThemeChoice.Light, useApplicationTheme: true);
            return resources;
        }

        /// <summary>
        /// Adds the base CrissCross resources and the theme described by a saved theme preference.
        /// For the system choice, the effective choice is applied first, then the theme follows later changes to the application's requested theme.
        /// Any other choice applies the effective choice and stops following changes.
        /// </summary>
        /// <param name="themeState">The theme preference. If <see langword="null"/>, the theme follows the application's requested theme.</param>
        /// <returns>The same resource dictionary.</returns>
        /// <exception cref="ArgumentNullException">The resource dictionary is <see langword="null"/>.</exception>
        public ResourceDictionary UseCrissCrossMauiUiResources(ThemePreferenceState? themeState)
        {
            if (themeState is null)
            {
                return resources.UseCrissCrossMauiUiResources();
            }

            if (themeState.SelectedChoice == ThemeChoice.System)
            {
                ArgumentNullException.ThrowIfNull(resources);
                EnsureBaseResources(resources);
                UseSystemThemeResources(resources, themeState.EffectiveChoice, useApplicationTheme: false);
                return resources;
            }

            return resources.UseCrissCrossMauiUiResources(themeState.EffectiveChoice);
        }

        /// <summary>
        /// Adds the base CrissCross resources and the chosen theme, replacing any CrissCross theme added before.
        /// A fixed choice stops the dictionary following the application's requested theme. The system choice follows it.
        /// </summary>
        /// <param name="themeChoice">The theme to apply: system, light, dark or high contrast. Unrecognised values use the light theme.</param>
        /// <returns>The same resource dictionary.</returns>
        /// <exception cref="ArgumentNullException">The resource dictionary is <see langword="null"/>.</exception>
        public ResourceDictionary UseCrissCrossMauiUiResources(ThemeChoice themeChoice)
        {
            ArgumentNullException.ThrowIfNull(resources);
            EnsureBaseResources(resources);
            if (themeChoice == ThemeChoice.System)
            {
                UseSystemThemeResources(resources, ThemeChoice.Light, useApplicationTheme: true);
                return resources;
            }

            RemoveSystemThemeSubscription(resources);
            ApplyThemeResources(resources, themeChoice);
            return resources;
        }
    }

    /// <summary>Links each resource dictionary to its theme change subscription, without keeping the dictionary in memory.</summary>
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ResourceDictionary, MauiUiThemeSubscription> ThemeSubscriptions = new();

    /// <summary>Adds the base CrissCross MAUI UI resource dictionary if it is not already merged.</summary>
    /// <param name="resources">The resource dictionary to update.</param>
    private static void EnsureBaseResources(ResourceDictionary resources)
    {
        foreach (var dictionary in resources.MergedDictionaries)
        {
            if (dictionary is CrissCrossMauiUi)
            {
                return;
            }
        }

        resources.MergedDictionaries.Add(new CrissCrossMauiUi());
    }

    /// <summary>Applies a theme and, if there is a current application, follows its requested theme changes through a weak subscription.</summary>
    /// <param name="resources">The resource dictionary to update.</param>
    /// <param name="fallbackChoice">The theme to apply when there is no current application, or when <paramref name="useApplicationTheme"/> is <see langword="false"/>.</param>
    /// <param name="useApplicationTheme"><see langword="true"/> to apply the current application's requested theme straight away.</param>
    private static void UseSystemThemeResources(ResourceDictionary resources, ThemeChoice fallbackChoice, bool useApplicationTheme)
    {
        RemoveSystemThemeSubscription(resources);
        if (Application.Current is { } application)
        {
            var themeChoice = useApplicationTheme ? ResolveThemeChoice(application.RequestedTheme) : fallbackChoice;
            ApplyThemeResources(resources, themeChoice);
            ThemeSubscriptions.Add(resources, new(resources, application));
            return;
        }

        ApplyThemeResources(resources, fallbackChoice);
    }

    /// <summary>Replaces any CrissCross theme dictionary with the one for the chosen theme.</summary>
    /// <param name="resources">The resource dictionary to update.</param>
    /// <param name="themeChoice">The theme to apply. Values other than dark and high contrast apply the light theme.</param>
    private static void ApplyThemeResources(ResourceDictionary resources, ThemeChoice themeChoice)
    {
        RemoveThemeOverrideResources(resources);
        ResourceDictionary themeResources = themeChoice switch
        {
            ThemeChoice.Dark => new CrissCrossMauiDarkTheme(),
            ThemeChoice.HighContrast => new CrissCrossMauiHighContrastTheme(),
            _ => new CrissCrossMauiLightTheme(),
        };
        resources.MergedDictionaries.Add(themeResources);
    }

    /// <summary>Stops a resource dictionary following theme changes. Does nothing if it has no subscription.</summary>
    /// <param name="resources">The resource dictionary to unsubscribe.</param>
    private static void RemoveSystemThemeSubscription(ResourceDictionary resources)
    {
        if (!ThemeSubscriptions.TryGetValue(resources, out var subscription))
        {
            return;
        }

        subscription.Dispose();
        _ = ThemeSubscriptions.Remove(resources);
    }

    /// <summary>Removes all CrissCross theme dictionaries so that a new theme can be added.</summary>
    /// <param name="resources">The resource dictionary to update.</param>
    private static void RemoveThemeOverrideResources(ResourceDictionary resources)
    {
        var dictionaries = new List<ResourceDictionary>();
        foreach (var dictionary in resources.MergedDictionaries)
        {
            if (IsThemeOverrideDictionary(dictionary))
            {
                dictionaries.Add(dictionary);
            }
        }

        foreach (var dictionary in dictionaries)
        {
            _ = resources.MergedDictionaries.Remove(dictionary);
        }
    }

    /// <summary>Converts a MAUI app theme to a CrissCross theme choice.</summary>
    /// <param name="theme">The MAUI app theme.</param>
    /// <returns>The dark choice for the dark app theme; otherwise, the light choice.</returns>
    private static ThemeChoice ResolveThemeChoice(AppTheme theme) => theme == AppTheme.Dark ? ThemeChoice.Dark : ThemeChoice.Light;

    /// <summary>Checks whether a dictionary is a CrissCross light, dark or high contrast theme.</summary>
    /// <param name="dictionary">The resource dictionary to check.</param>
    /// <returns><c>true</c> when the dictionary is a CrissCross theme dictionary; otherwise, <c>false</c>.</returns>
    private static bool IsThemeOverrideDictionary(ResourceDictionary dictionary) =>
        dictionary is CrissCrossMauiLightTheme or CrissCrossMauiDarkTheme or CrissCrossMauiHighContrastTheme;

    /// <summary>Updates one resource dictionary when the application's requested theme changes, without keeping the dictionary in memory.</summary>
    private sealed class MauiUiThemeSubscription : IDisposable
    {
        /// <summary>A weak reference to the resource dictionary, so that it can still be garbage collected.</summary>
        private readonly WeakReference<ResourceDictionary> _resources;

        /// <summary>A weak reference to the application, so that the subscription does not keep the event source in memory.</summary>
        private readonly WeakReference<Application> _application;

        /// <summary>Initializes a new instance of the <see cref="MauiUiThemeSubscription"/> class. It subscribes to theme changes straight away.</summary>
        /// <param name="resources">The resource dictionary to update when the theme changes.</param>
        /// <param name="application">The application that raises requested theme changes.</param>
        public MauiUiThemeSubscription(ResourceDictionary resources, Application application)
        {
            _resources = new(resources);
            _application = new(application);
            application.RequestedThemeChanged += HandleRequestedThemeChanged;
        }

        /// <summary>Unsubscribes from the requested theme change event, if the application still exists.</summary>
        public void Dispose()
        {
            if (!_application.TryGetTarget(out var application))
            {
                return;
            }

            application.RequestedThemeChanged -= HandleRequestedThemeChanged;
        }

        /// <summary>Applies the light or dark theme when the requested theme changes. Unsubscribes if the resource dictionary has been garbage collected.</summary>
        /// <param name="sender">The application that raised the event.</param>
        /// <param name="args">The event data. This method does not use it.</param>
        private void HandleRequestedThemeChanged(object? sender, AppThemeChangedEventArgs args)
        {
            _ = args;
            if (!_resources.TryGetTarget(out var resources))
            {
                Dispose();
                return;
            }

            var theme = sender is Application application ? application.RequestedTheme : AppTheme.Unspecified;
            ApplyThemeResources(resources, ResolveThemeChoice(theme));
        }
    }
}
