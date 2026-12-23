// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>A command that records what it is run with.</summary>
/// <param name="canExecute">Decides which parameters the command accepts.</param>
internal sealed class RecordingCommand(Predicate<object?> canExecute) : ICommand
{
    /// <summary>Initializes a new instance of the <see cref="RecordingCommand"/> class that accepts everything.</summary>
    internal RecordingCommand()
        : this(static _ => true) { }

    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    /// <summary>Gets the parameters it was run with.</summary>
    internal List<object?> Parameters { get; } = [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CanExecute(object? parameter) => canExecute(parameter);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Execute(object? parameter) => Parameters.Add(parameter);
}
