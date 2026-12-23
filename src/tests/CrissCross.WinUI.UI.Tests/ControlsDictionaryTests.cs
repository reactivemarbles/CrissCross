// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;
using LibraryTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
#else
using CrissCross.WinUI.UI.Markup;
using LibraryTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the markup that ships in <see cref="ControlsDictionary"/>.</summary>
public sealed class ControlsDictionaryTests
{
    /// <summary>Every resource can be created. WinUI creates them on first use, so an error in the markup is otherwise found late.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task EveryResource_CanBeCreated()
    {
        var failures = await WinUiThread.Run(static () => FindFailures(new ControlsDictionary()));

        await Assert.That(failures).IsEqualTo(string.Empty);
    }

    /// <summary>Every color and brush of a theme can be created.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("Dark")]
    [Arguments("Light")]
    [Arguments("HCBlack")]
    [Arguments("HCWhite")]
    [Arguments("HC1")]
    [Arguments("HC2")]
    public async Task EveryThemeResource_CanBeCreated(string theme)
    {
        var failures = await WinUiThread.Run(() => FindFailures(new() { Source = LibraryResources.GetThemeUri(theme) }));

        await Assert.That(failures).IsEqualTo(string.Empty);
    }

    /// <summary>The dictionary with the themes fills each theme that WinUI knows.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ThemesDictionary_HasEachTheme()
    {
        var found = await WinUiThread.Run(static () =>
        {
            var themes = new ThemesDictionary { Theme = LibraryTheme.Dark }.ThemeDictionaries;
            return (themes.ContainsKey("Default"), themes.ContainsKey("Light"), themes.ContainsKey("HighContrast"));
        });

        await Assert.That(found).IsEqualTo((true, true, true));
    }

    /// <summary>Creates each resource and lists the ones that fail.</summary>
    /// <param name="dictionary">The dictionary to read.</param>
    /// <returns>One line for each failure.</returns>
    private static string FindFailures(ResourceDictionary dictionary)
    {
        var failures = new System.Text.StringBuilder();
        if (dictionary.Count == 0)
        {
            _ = failures.AppendLine("The dictionary is empty.");
        }

        object[] keys = [.. dictionary.Keys];
        foreach (var key in keys)
        {
            try
            {
                if (dictionary[key] is null)
                {
                    _ = failures.AppendLine($"{key}: null");
                }
            }
            catch (Exception exception)
            {
                _ = failures.AppendLine($"{key}: {exception.Message}");
            }
        }

        return failures.ToString();
    }
}
