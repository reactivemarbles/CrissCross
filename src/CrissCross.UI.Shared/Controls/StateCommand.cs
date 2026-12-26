// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Input;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A command whose condition depends on the state its control shows. The control calls <see cref="RaiseCanExecuteChanged"/> when that state changes.</summary>
/// <param name="execute">The action to run.</param>
/// <param name="canExecute">Returns true when the action may run.</param>
internal sealed class StateCommand(Action execute, Func<bool> canExecute) : ICommand
{
    /// <summary>The action that the command runs.</summary>
    private readonly Action _execute = execute;

    /// <summary>The check that decides whether the action may run.</summary>
    private readonly Func<bool> _canExecute = canExecute;

    /// <summary>Occurs when the state that <see cref="CanExecute"/> depends on has changed.</summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>Checks whether the command can run.</summary>
    /// <param name="parameter">Not used.</param>
    /// <returns>True if the action may run; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CanExecute(object? parameter) => _canExecute();

    /// <summary>Runs the action if the command can run.</summary>
    /// <param name="parameter">Not used.</param>
    public void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
        {
            return;
        }

        _execute();
    }

    /// <summary>Raises <see cref="CanExecuteChanged"/>, so that buttons check the condition again.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
