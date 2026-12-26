// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Markup;
#else
using CrissCross.WinUI.UI.Markup;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Finds the library's own resources from code.</summary>
internal static class ThemeResources
{
    /// <summary>The key of the theme dictionary for every theme but light.</summary>
    private const string DefaultTheme = "Default";

    /// <summary>The control dictionary, for an application that did not merge it.</summary>
    private static ResourceDictionary? _controls;

    /// <summary>Finds a style that does not depend on the theme.</summary>
    /// <param name="key">The style key.</param>
    /// <returns>The style, or <see langword="null"/> when no style has the key.</returns>
    internal static Style? FindStyle(string key) =>
        (Find(UiApplication.Current.Resources, DefaultTheme, key)
            ?? Find(_controls ??= new() { Source = new(LibraryResources.ControlsUri) }, DefaultTheme, key)) as Style;

    /// <summary>Finds a resource for the theme of an element.</summary>
    /// <param name="element">The element that will show the resource.</param>
    /// <param name="key">The resource key.</param>
    /// <returns>The resource, or <see langword="null"/> when nothing has the key.</returns>
    internal static object? Find(FrameworkElement element, string key)
    {
        var theme = element.ActualTheme == ElementTheme.Light ? "Light" : DefaultTheme;
        return Find(UiApplication.Current.Resources, theme, key)
            ?? Find(_controls ??= new() { Source = new(LibraryResources.ControlsUri) }, theme, key);
    }

    /// <summary>Finds a resource in a dictionary and in those merged in it.</summary>
    /// <param name="resources">The dictionary to search.</param>
    /// <param name="theme">The key of the theme dictionary to use.</param>
    /// <param name="key">The resource key.</param>
    /// <returns>The resource, or <see langword="null"/> when nothing has the key.</returns>
    internal static object? Find(ResourceDictionary resources, string theme, string key)
    {
        // The last merged dictionary wins, as it does in markup.
        for (var index = resources.MergedDictionaries.Count - 1; index >= 0; index--)
        {
            if (Find(resources.MergedDictionaries[index], theme, key) is { } merged)
            {
                return merged;
            }
        }

        if (resources.ThemeDictionaries.TryGetValue(theme, out var value)
            && value is ResourceDictionary themed
            && themed.TryGetValue(key, out var resource))
        {
            return resource;
        }

        return resources.TryGetValue(key, out var own) ? own : null;
    }
}
