// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>A selectable or removable chip button that takes its values from a <see cref="ChipModel"/>. A chip is a small, compact label.</summary>
[System.Diagnostics.DebuggerDisplay("Chip: {Model}")]
public class Chip : Button
{
    /// <summary>Bindable property for <see cref="Model"/>.</summary>
    public static readonly BindableProperty ModelProperty = BindableProperty.Create(
        nameof(Model),
        typeof(ChipModel),
        typeof(Chip),
        propertyChanged: static (bindable, _, newValue) => OnModelChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="IsSelected"/>.</summary>
    public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create(
        nameof(IsSelected),
        typeof(bool),
        typeof(Chip));

    /// <summary>Bindable property for <see cref="RemoveCommand"/>.</summary>
    public static readonly BindableProperty RemoveCommandProperty = BindableProperty.Create(
        nameof(RemoveCommand),
        typeof(ICommand),
        typeof(Chip));

    /// <summary>Gets or sets the model that supplies the chip text, enabled state, selected state and remove command.</summary>
    /// <remarks>The values are copied when the model is set. Setting <see langword="null"/> leaves the earlier values in place.</remarks>
    public ChipModel? Model
    {
        get => (ChipModel?)GetValue(ModelProperty);
        set => SetValue(ModelProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the chip is selected.</summary>
    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>Gets or sets the command that removes the chip, or <see langword="null"/> for none. The chip does not run the command itself.</summary>
    public ICommand? RemoveCommand
    {
        get => (ICommand?)GetValue(RemoveCommandProperty);
        set => SetValue(RemoveCommandProperty, value);
    }

    /// <summary>Copies the values of a new model to the chip.</summary>
    /// <param name="bindable">The chip whose model changed. Other object types are ignored.</param>
    /// <param name="newValue">The new model. A value that is not a chip model is ignored.</param>
    private static void OnModelChanged(BindableObject bindable, object newValue)
    {
        if (bindable is not Chip chip || newValue is not ChipModel model)
        {
            return;
        }

        chip.Text = model.Text;
        chip.IsEnabled = model.IsInteractive;
        chip.SetValue(IsSelectedProperty, model.IsSelected);
        chip.SetValue(RemoveCommandProperty, model.RemoveCommand);
    }
}
