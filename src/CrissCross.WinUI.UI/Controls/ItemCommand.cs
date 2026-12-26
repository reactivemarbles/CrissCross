// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Connects a button in an item template to a command of the control that shows the items.</summary>
/// <remarks>WinUI markup cannot bind to an ancestor, so the button finds the control when it loads.</remarks>
/// <example>
/// <code lang="xml">
/// &lt;Button
///     ui:ItemCommand.CommandName="RemoveFilterCommand"
///     CommandParameter="{Binding}"
///     Content="Remove" /&gt;
/// </code>
/// </example>
public static class ItemCommand
{
    /// <summary>The name of the command property on the control that shows the items.</summary>
    public static readonly DependencyProperty CommandNameProperty = DependencyProperty.RegisterAttached(
        "CommandName",
        typeof(string),
        typeof(ItemCommand),
        new(null, OnCommandNameChanged));

    /// <summary>Reads the command name of a button.</summary>
    /// <param name="button">The button to read.</param>
    /// <returns>The name of the command property, or <see langword="null"/> when none is set.</returns>
    public static string? GetCommandName(ButtonBase button)
    {
        ArgumentExceptionHelper.ThrowIfNull(button);
        return (string?)button.GetValue(CommandNameProperty);
    }

    /// <summary>Connects a button to a command of the control that shows it.</summary>
    /// <param name="button">The button to connect.</param>
    /// <param name="value">The name of the command property.</param>
    public static void SetCommandName(ButtonBase button, string? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(button);
        button.SetValue(CommandNameProperty, value);
    }

    /// <summary>Connects the button now, and each time it loads.</summary>
    /// <param name="d">The button.</param>
    /// <param name="e">The property change.</param>
    private static void OnCommandNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ButtonBase button)
        {
            return;
        }

        button.Loaded -= OnButtonLoaded;
        if (e.NewValue is not string)
        {
            button.ClearValue(ButtonBase.CommandProperty);
            return;
        }

        button.Loaded += OnButtonLoaded;
        Connect(button);
    }

    /// <summary>Connects a button that joined the visual tree.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="e">The event data, which is not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnButtonLoaded(object sender, RoutedEventArgs e) => Connect((ButtonBase)sender);

    /// <summary>Binds the button to the command of the nearest control that has it.</summary>
    /// <param name="button">The button to bind.</param>
    private static void Connect(ButtonBase button)
    {
        var name = GetCommandName(button);
        if (name is null)
        {
            return;
        }

        for (var parent = VisualTreeHelper.GetParent(button); parent is not null; parent = VisualTreeHelper.GetParent(parent))
        {
            if (parent is not IItemCommandSource source || !source.HasItemCommand(name))
            {
                continue;
            }

            button.SetBinding(ButtonBase.CommandProperty, new Binding { Source = parent, Path = new(name) });
            return;
        }
    }
}
