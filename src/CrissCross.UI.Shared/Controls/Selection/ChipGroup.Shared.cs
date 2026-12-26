// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides the shared ChipGroup contract and behavior.</summary>
public partial class ChipGroup
{
    /// <summary>Property for <see cref="GroupState"/>.</summary>
    public static readonly DependencyProperty GroupStateProperty = DependencyProperty.Register(
        nameof(GroupState),
        typeof(ChipGroupState),
        typeof(ChipGroup),
        new(null, OnGroupStateChanged));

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
}
