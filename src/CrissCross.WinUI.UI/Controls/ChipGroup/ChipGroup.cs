// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a group of chips, which are labels users can select or remove.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ChipGroup : ItemsControl
{
    /// <summary>Property for <see cref="GroupState"/>.</summary>
    public static readonly DependencyProperty GroupStateProperty = DependencyProperty.Register(
        nameof(GroupState),
        typeof(ChipGroupState),
        typeof(ChipGroup),
        new(null, OnGroupStateChanged));

    /// <summary>Property for <see cref="SelectionMode"/>.</summary>
    public static readonly DependencyProperty SelectionModeProperty = DependencyProperty.Register(
        nameof(SelectionMode),
        typeof(ChipGroupSelectionMode),
        typeof(ChipGroup),
        new(ChipGroupSelectionMode.None, static (d, _) => ((ChipGroup)d).OnCommandsChanged()));

    /// <summary>Property for <see cref="SelectChipCommand"/>.</summary>
    public static readonly DependencyProperty SelectChipCommandProperty = DependencyProperty.Register(
        nameof(SelectChipCommand),
        typeof(ICommand),
        typeof(ChipGroup),
        new(null, static (d, _) => ((ChipGroup)d).OnCommandsChanged()));

    /// <summary>Property for <see cref="RemoveChipCommand"/>.</summary>
    public static readonly DependencyProperty RemoveChipCommandProperty = DependencyProperty.Register(
        nameof(RemoveChipCommand),
        typeof(ICommand),
        typeof(ChipGroup),
        new(null, static (d, _) => ((ChipGroup)d).OnCommandsChanged()));

    /// <summary>Initializes a new instance of the <see cref="ChipGroup"/> class.</summary>
    public ChipGroup() => DefaultStyleKey = typeof(ChipGroup);

    /// <summary>Occurs when chips must read the commands or the selection mode again.</summary>
    internal event EventHandler? CommandsChanged;

    /// <summary>Gets or sets the source of the chip list and selection mode. Setting it to null does not clear the list.</summary>
    public ChipGroupState? GroupState
    {
        get => (ChipGroupState?)GetValue(GroupStateProperty);
        set => SetValue(GroupStateProperty, value);
    }

    /// <summary>Gets or sets how many chips users can select. The default is no selection.</summary>
    public ChipGroupSelectionMode SelectionMode
    {
        get => (ChipGroupSelectionMode)GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>Gets or sets the command invoked to select or toggle a chip.</summary>
    public ICommand? SelectChipCommand
    {
        get => (ICommand?)GetValue(SelectChipCommandProperty);
        set => SetValue(SelectChipCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked to remove a chip.</summary>
    public ICommand? RemoveChipCommand
    {
        get => (ICommand?)GetValue(RemoveChipCommandProperty);
        set => SetValue(RemoveChipCommandProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Applies the new state's chip list and selection mode without replacing property bindings.</summary>
    /// <param name="dependencyObject">The chip group whose state changed.</param>
    /// <param name="args">The property change. If it contains no new state, the group keeps its current values.</param>
    private static void OnGroupStateChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not ChipGroup chipGroup || args.NewValue is not ChipGroupState state)
        {
            return;
        }

        chipGroup.SetValue(SelectionModeProperty, state.SelectionMode);
        chipGroup.SetValue(ItemsSourceProperty, state.Chips);
    }

    /// <summary>Tells the chips to read the commands and the selection mode again.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnCommandsChanged() => CommandsChanged?.Invoke(this, EventArgs.Empty);
}
