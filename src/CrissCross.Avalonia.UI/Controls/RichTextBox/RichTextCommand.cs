// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A command that runs a delegate when its condition allows it.</summary>
internal sealed class RichTextCommand : ICommand
{
    /// <summary>The action that the command runs.</summary>
    private readonly Action<object?> _execute;

    /// <summary>The condition that allows the command to run, or <see langword="null"/> to always allow it.</summary>
    private readonly Predicate<object?>? _canExecute;

    /// <summary>Initializes a new instance of the <see cref="RichTextCommand"/> class.</summary>
    /// <param name="execute">The action to run. It receives the command parameter.</param>
    /// <param name="canExecute">The condition that allows the action to run, or <see langword="null"/> to always allow it.</param>
    /// <exception cref="ArgumentNullException"><paramref name="execute"/> is <see langword="null"/>.</exception>
    public RichTextCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>Occurs when the result of <see cref="CanExecute"/> may have changed.</summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>Determines whether the command can run.</summary>
    /// <param name="parameter">The command parameter. May be <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when there is no condition or the condition allows the parameter.</returns>
    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    /// <summary>Runs the command. Nothing happens when <see cref="CanExecute"/> returns <see langword="false"/>.</summary>
    /// <param name="parameter">The command parameter. May be <see langword="null"/>.</param>
    public void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
        {
            return;
        }

        _execute(parameter);
    }

    /// <summary>Raises the <see cref="CanExecuteChanged"/> event.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
