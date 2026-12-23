// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;
#else
using CrissCross.WinUI.UI.Markup;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that each control can be created and shown with its own template.</summary>
public sealed class ControlTemplateTests
{
    /// <summary>Lists the controls that a user can create without arguments.</summary>
    /// <returns>The full type names.</returns>
    public static IEnumerable<string> GetControls()
    {
        foreach (var type in typeof(ControlsDictionary).Assembly.GetExportedTypes())
        {
            if (type is { IsAbstract: false, ContainsGenericParameters: false, FullName: { } name }
                && type.IsSubclassOf(typeof(Control))
                && type.GetConstructor(Type.EmptyTypes) is not null)
            {
                yield return name;
            }
        }
    }

    /// <summary>Lists the controls that show content.</summary>
    /// <returns>The full type names.</returns>
    public static IEnumerable<string> GetContentControls()
    {
        foreach (var name in GetControls())
        {
            if (typeof(ControlsDictionary).Assembly.GetType(name, true)!.IsSubclassOf(typeof(ContentControl)))
            {
                yield return name;
            }
        }
    }

    /// <summary>Lists the controls that use their own content template.</summary>
    /// <returns>The full type names.</returns>
    public static IEnumerable<string> GetTemplatedContentControls()
    {
        foreach (var name in GetContentControls())
        {
            // A breadcrumb item uses the item template of its bar. A tool bar is a command bar, and WinUI owns its content.
            var type = typeof(ControlsDictionary).Assembly.GetType(name, true)!;
            if (type != typeof(Controls.BreadcrumbBarItem) && type != typeof(Controls.ToolBar))
            {
                yield return name;
            }
        }
    }

    /// <summary>A control in a window shows the content of its template in both themes.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(GetControls))]
    public async Task Control_ShowsItsTemplate(string name)
    {
        var hasTemplate = false;
        var children = 0;
        await WinUiThread.Run(async () =>
        {
            var control = (Control)Activator.CreateInstance(typeof(ControlsDictionary).Assembly.GetType(name, true)!)!;

            // Some controls stay hidden until they have something to show.
            control.Visibility = Visibility.Visible;
            await TestWindow.Show(
                control,
                () =>
                {
                    control.RequestedTheme = ElementTheme.Dark;
                    control.UpdateLayout();
                    control.RequestedTheme = ElementTheme.Light;
                    control.IsEnabled = false;
                    control.UpdateLayout();
                    hasTemplate = control.Template is not null;
                    children = VisualTreeHelper.GetChildrenCount(control);
                });
        });

        await Assert.That(children > 0 || !hasTemplate).IsTrue();
    }

    /// <summary>A control that shows its content uses the template that the selector returns.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(GetTemplatedContentControls))]
    public async Task ContentTemplateSelector_SelectsTheTemplate(string name)
    {
        const string PlainText = "Plain";
        var showsPlainText = true;
        await WinUiThread.Run(async () =>
        {
            var control = (ContentControl)Activator.CreateInstance(typeof(ControlsDictionary).Assembly.GetType(name, true)!)!;
            control.Visibility = Visibility.Visible;
            if (control is Expander expander)
            {
                expander.IsExpanded = true;
            }

            control.ContentTemplateSelector = new Controls.TextContentTemplateSelector
            {
                TextTemplate = (DataTemplate)XamlReader.Load(
                    "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><TextBlock Text=\"Selected\" /></DataTemplate>"),
            };
            control.Content = PlainText;
            await TestWindow.Show(control, () => showsPlainText = ShowsText(control, PlainText));
        });

        await Assert.That(showsPlainText).IsFalse();
    }

    /// <summary>A control shows its content once, also when it has no header or icon.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(GetContentControls))]
    public async Task Content_IsShownOnce(string name)
    {
        const string PlainText = "Plain";
        List<string> places = [];
        await WinUiThread.Run(async () =>
        {
            var control = (ContentControl)Activator.CreateInstance(typeof(ControlsDictionary).Assembly.GetType(name, true)!)!;
            control.Visibility = Visibility.Visible;
            control.Content = PlainText;
            await TestWindow.Show(control, () => FindText(control, PlainText, string.Empty, places));
        });

        await Assert.That(places.Count).IsLessThanOrEqualTo(1).Because(string.Join(", ", places));
    }

    /// <summary>Looks for the places that show a text.</summary>
    /// <param name="root">The element to search below.</param>
    /// <param name="text">The text.</param>
    /// <param name="owner">The name of the nearest named element.</param>
    /// <param name="places">Receives the name of the nearest named element of each match.</param>
    private static void FindText(DependencyObject root, string text, string owner, List<string> places)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            if (VisualTreeHelper.GetChild(root, index) is not FrameworkElement { Visibility: Visibility.Visible } child)
            {
                continue;
            }

            var place = child.Name is { Length: > 0 } name ? name : owner;
            if (child is TextBlock block && string.Equals(block.Text, text, StringComparison.Ordinal))
            {
                places.Add(place);
            }

            FindText(child, text, place, places);
        }
    }

    /// <summary>Looks for a text in the visual tree.</summary>
    /// <param name="root">The element to search below.</param>
    /// <param name="text">The text.</param>
    /// <returns>True if a text block shows the text.</returns>
    private static bool ShowsText(DependencyObject root, string text)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if ((child is TextBlock block && string.Equals(block.Text, text, StringComparison.Ordinal)) || ShowsText(child, text))
            {
                return true;
            }
        }

        return false;
    }
}
