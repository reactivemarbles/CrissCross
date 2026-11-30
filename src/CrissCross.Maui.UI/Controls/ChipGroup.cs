// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>A group of chip buttons built from a <see cref="ChipGroupState"/>. A chip is a small, compact label.</summary>
[System.Diagnostics.DebuggerDisplay("ChipGroup: {State}")]
public class ChipGroup : FlexLayout
{
    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(ChipGroupState),
        typeof(ChipGroup),
        propertyChanged: static (bindable, _, newValue) => OnStateChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="SelectionMode"/>.</summary>
    public static readonly BindableProperty SelectionModeProperty = BindableProperty.Create(
        nameof(SelectionMode),
        typeof(ChipGroupSelectionMode),
        typeof(ChipGroup),
        ChipGroupSelectionMode.None);

    /// <summary>Bindable property for <see cref="SelectionCommand"/>.</summary>
    public static readonly BindableProperty SelectionCommandProperty = BindableProperty.Create(
        nameof(SelectionCommand),
        typeof(ICommand),
        typeof(ChipGroup));

    /// <summary>Bindable property for <see cref="RemoveCommand"/>.</summary>
    public static readonly BindableProperty RemoveCommandProperty = BindableProperty.Create(
        nameof(RemoveCommand),
        typeof(ICommand),
        typeof(ChipGroup));

    /// <summary>Gets or sets the state that lists the chips to show, or <see langword="null"/> to show none.</summary>
    /// <remarks>Setting the state rebuilds the buttons and sets <see cref="SelectionMode"/> from the state.</remarks>
    public ChipGroupState? State
    {
        get => (ChipGroupState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the selection mode of the chip group. The default is <see cref="ChipGroupSelectionMode.None"/>.</summary>
    public ChipGroupSelectionMode SelectionMode
    {
        get => (ChipGroupSelectionMode)GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>Gets or sets the command run with the chip key when a chip without its own select command is selected.</summary>
    public ICommand? SelectionCommand
    {
        get => (ICommand?)GetValue(SelectionCommandProperty);
        set => SetValue(SelectionCommandProperty, value);
    }

    /// <summary>Gets or sets the command run with the chip key when a chip without its own remove command is removed.</summary>
    public ICommand? RemoveCommand
    {
        get => (ICommand?)GetValue(RemoveCommandProperty);
        set => SetValue(RemoveCommandProperty, value);
    }

    /// <summary>Selects a chip by key. It runs the chip select command, or <see cref="SelectionCommand"/> when the chip has none.</summary>
    /// <param name="key">The key of the chip.</param>
    /// <returns><c>true</c> when a command ran; <c>false</c> when the chip is missing or disabled, or no command can run.</returns>
    public bool SelectChip(string key)
    {
        var chip = State?.GetChip(key);
        if (chip?.IsEnabled != true)
        {
            return false;
        }

        var command = chip.SelectCommand ?? SelectionCommand;
        if (command?.CanExecute(chip.Key) != true)
        {
            return false;
        }

        command.Execute(chip.Key);
        return true;
    }

    /// <summary>Asks to remove a chip by key. It runs the chip remove command, or <see cref="RemoveCommand"/> when the chip has none.</summary>
    /// <param name="key">The key of the chip.</param>
    /// <returns><c>true</c> when a command ran; <c>false</c> when the chip is missing, disabled or not removable, or no command can run.</returns>
    public bool RemoveChip(string key)
    {
        var chip = State?.GetChip(key);
        if (chip?.IsEnabled != true || !chip.IsRemovable)
        {
            return false;
        }

        var command = chip.RemoveCommand ?? RemoveCommand;
        if (command?.CanExecute(chip.Key) != true)
        {
            return false;
        }

        command.Execute(chip.Key);
        return true;
    }

    /// <summary>Rebuilds the chips when the group state changes.</summary>
    /// <param name="bindable">The control whose state changed. Other object types are ignored.</param>
    /// <param name="newValue">The new state, which may be null.</param>
    private static void OnStateChanged(BindableObject bindable, object newValue)
    {
        if (bindable is not ChipGroup control)
        {
            return;
        }

        control.ApplyState(newValue as ChipGroupState);
    }

    /// <summary>Replaces the child buttons and the selection mode to match a state.</summary>
    /// <param name="state">The chip group state, or <see langword="null"/> to remove all buttons.</param>
    private void ApplyState(ChipGroupState? state)
    {
        Children.Clear();
        SelectionMode = state?.SelectionMode ?? ChipGroupSelectionMode.None;

        if (state is null)
        {
            return;
        }

        foreach (var chip in state.Chips)
        {
            var button = new Button { Text = chip.Text, IsEnabled = chip.IsEnabled, Command = new Command(() => SelectChip(chip.Key)) };
            Children.Add(button);
        }
    }
}
