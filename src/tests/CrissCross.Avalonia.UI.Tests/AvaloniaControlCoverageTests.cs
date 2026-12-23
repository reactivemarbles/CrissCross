// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCrossExpander = CrissCross.Reactive.Avalonia.UI.Controls.Expander;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCrossExpander = CrissCross.Avalonia.UI.Controls.Expander;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Covers the constructible Avalonia control catalog's public initialization paths.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class AvaloniaControlCoverageTests
{
    /// <summary>The number of controls in the lightweight construction catalog.</summary>
    private const int ControlCount = 14;

    /// <summary>The number of optional actions in the empty-state template.</summary>
    private const int EmptyStateActionCount = 2;

    /// <summary>Verifies lightweight controls can be constructed without a visual host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ConstructibleControls_WhenCreated_ExposeNativeAvaloniaControlBase()
    {
        Control[] controls =
        [
            new AppBar(),
            new Arc(),
            new Badge(),
            new BezelButton(),
            new Card(),
            new CardAction(),
            new CardColor(),
            new CardControl(),
            new CardExpander(),
            new Chip(),
            new ChipGroup(),
            new EmptyState(),
            new CrissCrossExpander(),
            new FilterBar(),
        ];

        await Assert.That(controls.Length).IsEqualTo(ControlCount);
        foreach (var control in controls)
        {
            await Assert.That(control).IsNotNull();
        }
    }

    /// <summary>Verifies every public parameterless Avalonia styled element can be constructed from the UI assembly.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task PublicParameterlessStyledElements_WhenConstructed_ProduceStyledElements() => AvaloniaTestUiThread.RunAsync(static async () =>
    {
        var assembly = typeof(AppBar).Assembly;
        var constructedCount = 0;
        var roundTrippedPropertyCount = 0;

        foreach (var type in assembly.GetExportedTypes())
        {
            if (type.IsAbstract || type.ContainsGenericParameters || !typeof(StyledElement).IsAssignableFrom(type) || type.GetConstructor(Type.EmptyTypes) is null)
            {
                continue;
            }

            var element = (StyledElement)Activator.CreateInstance(type)!;
            await Assert.That(element is StyledElement).IsTrue();
            constructedCount++;

            foreach (var property in type.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public))
            {
                if (!IsRoundTrippableCrissCrossProperty(property))
                {
                    continue;
                }

                var value = property.GetValue(element);
                property.SetValue(element, value);
                roundTrippedPropertyCount++;
            }
        }

        await Assert.That(constructedCount).IsGreaterThan(ControlCount);
        await Assert.That(roundTrippedPropertyCount).IsGreaterThan(0);
    });

    /// <summary>Verifies card, badge, and chip public styled properties retain state and derived flags.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task CommonControls_WhenStyledPropertiesChange_ExposeExpectedState()
    {
        var badge = new Badge { Appearance = ControlAppearance.Success };
        var card = new Card { Header = "header", Footer = "footer" };
        var chip = new Chip { Icon = "icon", IsRemovable = true, IsSelected = true, Text = "chip" };

        await Assert.That(badge.Appearance).IsEqualTo(ControlAppearance.Success);
        await Assert.That(card.HasHeader).IsTrue();
        await Assert.That(card.HasFooter).IsTrue();
        await Assert.That(chip.Text).IsEqualTo("chip");
        await Assert.That(chip.Icon).IsEqualTo("icon");
        await Assert.That(chip.IsSelected).IsTrue();
        await Assert.That(chip.IsRemovable).IsTrue();
    }

    /// <summary>Verifies missing empty-state models never expose blank action buttons.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task EmptyState_WhenModelIsCleared_HidesBothActions()
    {
        var control = new EmptyState();
        var window = new global::Avalonia.Controls.Window { Content = control };
        try
        {
            window.Show();
            window.UpdateLayout();
            var actionCount = 0;
            foreach (var descendant in control.GetVisualDescendants())
            {
                if (descendant is not global::Avalonia.Controls.Button action)
                {
                    continue;
                }

                await Assert.That(action.IsVisible).IsFalse();
                actionCount++;
            }

            await Assert.That(actionCount).IsEqualTo(EmptyStateActionCount);
            control.Model = new("No results");
            control.Model = null;
            window.UpdateLayout();
            foreach (var descendant in control.GetVisualDescendants())
            {
                if (descendant is global::Avalonia.Controls.Button action)
                {
                    await Assert.That(action.IsVisible).IsFalse();
                }
            }
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Determines whether a property can safely be round-tripped by the construction catalog.</summary>
    /// <param name="property">The candidate property.</param>
    /// <returns><see langword="true" /> when the property belongs to CrissCross and can be read and written.</returns>
    private static bool IsRoundTrippableCrissCrossProperty(System.Reflection.PropertyInfo property) =>
        property is { CanRead: true, CanWrite: true }
        && property.GetIndexParameters().Length == 0
        && property.DeclaringType?.Namespace?.StartsWith("CrissCross.", StringComparison.Ordinal) == true;
}
