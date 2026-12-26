// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a compact label with an optional icon and actions to select or remove it.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class Chip : Control
{
    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(Chip),
        new(string.Empty));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(object),
        typeof(Chip),
        new(null));

    /// <summary>Property for <see cref="IsSelected"/>.</summary>
    public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
        nameof(IsSelected),
        typeof(bool),
        typeof(Chip),
        new(false));

    /// <summary>Property for <see cref="IsRemovable"/>.</summary>
    public static readonly DependencyProperty IsRemovableProperty = DependencyProperty.Register(
        nameof(IsRemovable),
        typeof(bool),
        typeof(Chip),
        new(false));

    /// <summary>Property for <see cref="SelectCommand"/>.</summary>
    public static readonly DependencyProperty SelectCommandProperty = DependencyProperty.Register(
        nameof(SelectCommand),
        typeof(ICommand),
        typeof(Chip),
        new(null));

    /// <summary>Property for <see cref="RemoveCommand"/>.</summary>
    public static readonly DependencyProperty RemoveCommandProperty = DependencyProperty.Register(
        nameof(RemoveCommand),
        typeof(ICommand),
        typeof(Chip),
        new(null));

    /// <summary>Copies the new model's values to the chip without replacing property bindings.</summary>
    /// <param name="dependencyObject">The chip whose model changed.</param>
    /// <param name="args">The property change. If it contains no new model, the chip keeps its current values.</param>
    private static void OnModelChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not Chip chip || args.NewValue is not ChipModel model)
        {
            return;
        }

        chip.SetCurrentValue(TextProperty, model.Text);
        chip.SetCurrentValue(IconProperty, model.Icon);
        chip.SetCurrentValue(IsSelectedProperty, model.IsSelected);
        chip.SetCurrentValue(IsEnabledProperty, model.IsEnabled);
        chip.SetCurrentValue(IsRemovableProperty, model.IsRemovable);
        chip.SetCurrentValue(SelectCommandProperty, model.SelectCommand);
        chip.SetCurrentValue(RemoveCommandProperty, model.RemoveCommand);
    }
}
