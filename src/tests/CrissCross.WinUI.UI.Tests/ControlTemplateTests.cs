// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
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

    /// <summary>Public dependency-property getters expose the same value as the property system used by XAML.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(GetControls))]
    public async Task DependencyPropertyGetters_ReturnRegisteredValues(string name)
    {
        const string PropertySuffix = "Property";
        var mismatches = await WinUiThread.Run(() =>
        {
            var type = typeof(ControlsDictionary).Assembly.GetType(name, true)!;
            var control = (Control)Activator.CreateInstance(type)!;
            using var disposable = control as IDisposable;
            List<string> unexpectedValues = [];
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (!field.Name.EndsWith(PropertySuffix, StringComparison.Ordinal)
                    || field.FieldType != typeof(DependencyProperty)
                    || field.GetValue(null) is not DependencyProperty dependencyProperty)
                {
                    continue;
                }

                var property = type.GetProperty(
                    field.Name[..^PropertySuffix.Length],
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
                if (property?.GetMethod is null || property.GetIndexParameters().Length != 0)
                {
                    continue;
                }

                var actualValue = property.GetValue(control);
                var registeredValue = control.GetValue(dependencyProperty);
                if (!DependencyValuesMatch(registeredValue, actualValue))
                {
                    unexpectedValues.Add($"{property.Name} returned '{actualValue}' for the registered value '{registeredValue}'");
                }
            }

            return unexpectedValues;
        });

        await Assert.That(mismatches).IsEmpty().Because(string.Join(", ", mismatches));
    }

    /// <summary>Public display, capability and styling settings write through to the property system used by XAML.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(GetControls))]
    public async Task DisplaySettings_WriteToTheirDependencyProperties(string name)
    {
        var mismatches = await WinUiThread.Run(() =>
        {
            var type = typeof(ControlsDictionary).Assembly.GetType(name, true)!;
            var control = (Control)Activator.CreateInstance(type)!;
            using var disposable = control as IDisposable;
            List<string> unexpectedValues = [];
            foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (property.SetMethod is not { IsPublic: true } || property.GetMethod is not { IsPublic: true }
                    || !IsDisplaySetting(property)
                    || type.GetField($"{property.Name}Property", BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                        ?.GetValue(null) is not DependencyProperty dependencyProperty)
                {
                    continue;
                }

                var previous = property.GetValue(control);
                var sample = NewDisplaySetting(property.PropertyType, previous);
                property.SetValue(control, sample);
                if (!DependencyValuesMatch(control.GetValue(dependencyProperty), sample))
                {
                    unexpectedValues.Add(property.Name);
                }

                property.SetValue(control, previous);
            }

            return unexpectedValues;
        });

        await Assert.That(mismatches).IsEmpty().Because(string.Join(", ", mismatches));
    }

    /// <summary>A content control retains its content when it leaves and rejoins the visual tree.</summary>
    /// <param name="name">The full name of the control type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodDataSource(nameof(GetContentControls))]
    public async Task Content_ReattachesThroughNativeLifecycle(string name)
    {
        const string ContentText = "Reattached content";
        var unloaded = false;
        var contentRetained = false;
        var visualRetained = false;
        await WinUiThread.Run(async () =>
        {
            var type = typeof(ControlsDictionary).Assembly.GetType(name, true)!;
            var control = (ContentControl)Activator.CreateInstance(type)!;
            using var disposable = control as IDisposable;
            control.Content = ContentText;
            control.Visibility = Visibility.Visible;
            if (control is Expander expander)
            {
                expander.IsExpanded = true;
            }

            var host = new Grid { Children = { control } };
            await TestWindow.Show(host, async () =>
            {
                var initialContent = control.Content;
                var displayedText = initialContent as string ?? ContentText;
                var initiallyVisible = ShowsText(control, displayedText);
                host.Children.Clear();
                unloaded = await TestWindow.WaitUntil(() => !control.IsLoaded);
                host.Children.Add(control);
                visualRetained = await TestWindow.WaitUntil(() => control.IsLoaded && ShowsText(control, displayedText) == initiallyVisible);
                contentRetained = Equals(control.Content, initialContent);
            });
        });

        await Assert.That(unloaded).IsTrue();
        await Assert.That(contentRetained).IsTrue();
        await Assert.That(visualRetained).IsTrue();
    }

    /// <summary>Compares managed values and the public values of projected native brushes.</summary>
    /// <param name="registeredValue">The value read from the XAML property system.</param>
    /// <param name="actualValue">The value returned by the public wrapper.</param>
    /// <returns>Whether both values represent the same property value.</returns>
    private static bool DependencyValuesMatch(object? registeredValue, object? actualValue)
    {
        const double OpacityTolerance = 0.000001;
        return registeredValue is SolidColorBrush registeredBrush && actualValue is SolidColorBrush actualBrush
            ? registeredBrush.Color == actualBrush.Color && Math.Abs(registeredBrush.Opacity - actualBrush.Opacity) < OpacityTolerance
            : Equals(registeredValue, actualValue);
    }

    /// <summary>Identifies display and styling settings a caller can change on an unattached control.</summary>
    /// <param name="property">The declared dependency-property wrapper.</param>
    /// <returns>True for a supported display or styling setting.</returns>
    private static bool IsDisplaySetting(PropertyInfo property)
    {
        var type = property.PropertyType;
        return type == typeof(bool)
            ? IsFeatureSetting(property.Name)
            : type == typeof(Thickness)
            || type == typeof(CornerRadius)
            || type == typeof(Brush)
            || type == typeof(Windows.UI.Color)
            || (type == typeof(double) && IsLayoutDimension(property.Name));
    }

    /// <summary>Identifies settings that show or enable a visual feature.</summary>
    /// <param name="name">The property name.</param>
    /// <returns>True for a feature setting.</returns>
    private static bool IsFeatureSetting(string name) =>
        name.StartsWith("Show", StringComparison.Ordinal)
        || name.StartsWith("Use", StringComparison.Ordinal)
        || name.StartsWith("Can", StringComparison.Ordinal)
        || name.EndsWith("Enabled", StringComparison.Ordinal);

    /// <summary>Identifies double-valued lengths intended for styling.</summary>
    /// <param name="name">The property name.</param>
    /// <returns>True for a layout dimension.</returns>
    private static bool IsLayoutDimension(string name) =>
        name.EndsWith("Radius", StringComparison.Ordinal)
        || name.EndsWith("Spacing", StringComparison.Ordinal)
        || name.EndsWith("FontSize", StringComparison.Ordinal)
        || name.EndsWith("IconSize", StringComparison.Ordinal)
        || name.EndsWith("StrokeThickness", StringComparison.Ordinal);

    /// <summary>Chooses a display setting distinct from the current value.</summary>
    /// <param name="type">The declared CLR property type.</param>
    /// <param name="previous">The value currently held by the control.</param>
    /// <returns>A concrete value that a XAML theme could assign.</returns>
    private static object NewDisplaySetting(Type type, object? previous)
    {
        if (type == typeof(bool))
        {
            return previous is false;
        }

        if (type == typeof(Thickness))
        {
            return new Thickness(NewDisplaySize(previous));
        }

        if (type == typeof(CornerRadius))
        {
            return new CornerRadius(NewDisplaySize(previous));
        }

        if (type == typeof(Brush))
        {
            return new SolidColorBrush(NewDisplayColor(previous));
        }

        return type == typeof(Windows.UI.Color) ? NewDisplayColor(previous) : NewDisplaySize(previous);
    }

    /// <summary>Chooses a second color for a brush or color property.</summary>
    /// <param name="previous">The control's current value.</param>
    /// <returns>A different color.</returns>
    private static Windows.UI.Color NewDisplayColor(object? previous)
    {
        var color = previous is SolidColorBrush brush ? brush.Color : previous as Windows.UI.Color?;
        return color == Microsoft.UI.Colors.DarkCyan ? Microsoft.UI.Colors.DarkMagenta : Microsoft.UI.Colors.DarkCyan;
    }

    /// <summary>Chooses a second positive value for a layout dimension.</summary>
    /// <param name="previous">The control's current value.</param>
    /// <returns>A different size.</returns>
    private static double NewDisplaySize(object? previous)
    {
        const double InteriorSize = 7D;
        const double AlternateSize = 11D;
        const double SizeTolerance = 0.000001D;
        var size = previous switch
        {
            double number => number,
            Thickness thickness => thickness.Left,
            CornerRadius corner => corner.TopLeft,
            _ => 0D,
        };

        return Math.Abs(size - InteriorSize) < SizeTolerance ? AlternateSize : InteriorSize;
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
