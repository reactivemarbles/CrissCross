// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks every public control can be created and shown with its own template in every theme.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ControlTemplateTests
{
    /// <summary>Lists the public controls that markup can create.</summary>
    /// <returns>The control types.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Type> GetControlTypes() => Array.FindAll(
        typeof(BreadcrumbBar).Assembly.GetExportedTypes(),
        static type => type.IsAssignableTo(typeof(Control))
            && !type.IsAssignableTo(typeof(TopLevel))
            && type is { IsAbstract: false, ContainsGenericParameters: false }
            && type.GetConstructor(Type.EmptyTypes) is not null);

    /// <summary>Checks a control loads, builds its template, and survives a change of theme.</summary>
    /// <param name="type">The control type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetControlTypes))]
    public async Task Control_ShowsItsTemplateInEveryTheme(Type type)
    {
        var control = (Control)Activator.CreateInstance(type)!;
        using var host = new ControlHost(control);
        await Assert.That(control.IsLoaded).IsTrue();

        foreach (var theme in (ThemeVariant[])[ThemeVariant.Light, ThemeVariant.Dark, ApplicationThemeManager.HighContrastThemeVariant])
        {
            host.Window.RequestedThemeVariant = theme;
            Dispatcher.UIThread.RunJobs();

            await Assert.That(control.ActualThemeVariant).IsEqualTo(theme);
            await Assert.That(control.IsMeasureValid && control.IsArrangeValid).IsTrue();
        }

        if (control is TemplatedControl { Template: not null, IsVisible: true })
        {
            await Assert.That(control.GetVisualDescendants()).IsNotEmpty();
        }
    }
}
