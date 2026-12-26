// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Records requests made by data controls.</summary>
internal sealed class TestDataCommand : ICommand
{
    /// <inheritdoc />
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    /// <summary>Gets or sets whether requests are accepted.</summary>
    public bool Accepts { get; set; } = true;

    /// <summary>Gets the most recent executed parameter.</summary>
    public object? Parameter { get; private set; }

    /// <summary>Gets the number of executions.</summary>
    public int Executions { get; private set; }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CanExecute(object? parameter) => Accepts;

    /// <inheritdoc />
    public void Execute(object? parameter)
    {
        Parameter = parameter;
        Executions++;
    }
}
