// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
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
public class Chip : Control
{
    /// <summary>Property for <see cref="Model"/>.</summary>
    public static readonly DependencyProperty ModelProperty = DependencyProperty.Register(
        nameof(Model),
        typeof(ChipModel),
        typeof(Chip),
        new(null, OnModelChanged));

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

    /// <summary>Gets or sets the model copied to the chip when assigned. A null model leaves the chip unchanged.</summary>
    public ChipModel? Model
    {
        get => (ChipModel?)GetValue(ModelProperty);
        set => SetValue(ModelProperty, value);
    }

    /// <summary>Gets or sets the label shown on the chip. The default is an empty string.</summary>
    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the icon content shown beside the label. The default is no icon.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the chip is selected.</summary>
    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the chip is removable.</summary>
    public bool IsRemovable
    {
        get => (bool)GetValue(IsRemovableProperty);
        set => SetValue(IsRemovableProperty, value);
    }

    /// <summary>Gets or sets the command invoked to select or toggle the chip.</summary>
    public ICommand? SelectCommand
    {
        get => (ICommand?)GetValue(SelectCommandProperty);
        set => SetValue(SelectCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked to remove the chip.</summary>
    public ICommand? RemoveCommand
    {
        get => (ICommand?)GetValue(RemoveCommandProperty);
        set => SetValue(RemoveCommandProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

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
