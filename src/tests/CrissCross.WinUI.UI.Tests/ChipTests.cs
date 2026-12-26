// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the commands of <see cref="Chip"/>.</summary>
public sealed class ChipTests
{
    /// <summary>The chip's own command goes before that of the group.</summary>
    /// <param name="mode">How many chips the group lets users select.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ChipGroupSelectionMode.None)]
    [Arguments(ChipGroupSelectionMode.Single)]
    [Arguments(ChipGroupSelectionMode.Multiple)]
    public async Task GetSelectCommand_PrefersTheChip(ChipGroupSelectionMode mode)
    {
        var own = new IdleCommand();

        await Assert.That(Chip.GetSelectCommand(own, new IdleCommand(), mode)).IsSameReferenceAs(own);
    }

    /// <summary>The command of the group works only when users can select chips.</summary>
    /// <param name="mode">How many chips the group lets users select.</param>
    /// <param name="isUsed">Whether the chip uses the command.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ChipGroupSelectionMode.None, false)]
    [Arguments(ChipGroupSelectionMode.Single, true)]
    [Arguments(ChipGroupSelectionMode.Multiple, true)]
    public async Task GetSelectCommand_UsesASelectableGroup(ChipGroupSelectionMode mode, bool isUsed)
    {
        var group = new IdleCommand();

        await Assert.That(Chip.GetSelectCommand(null, group, mode)).IsSameReferenceAs(isUsed ? group : null);
    }

    /// <summary>A command that does nothing.</summary>
    private sealed class IdleCommand : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        public void Execute(object? parameter) { }
    }
}
