// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Shows a control in a window without a screen, and works the mouse on it. Disposing it closes the window.</summary>
[System.Diagnostics.DebuggerDisplay("{_control}")]
internal sealed class ControlHost : IDisposable
{
    /// <summary>The control under test.</summary>
    private readonly Control _control;

    /// <summary>Initializes a new instance of the <see cref="ControlHost"/> class and shows the control.</summary>
    /// <param name="control">The control under test.</param>
    internal ControlHost(Control control)
    {
        _control = control;
        Window = new() { Content = control };
        Window.Show();

        // Lays the window out and raises Loaded, without which a control is never unloaded.
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Gets the window.</summary>
    internal Window Window { get; }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Dispose() => Window.Close();

    /// <summary>Presses and releases a mouse button in the middle of a part of any window.</summary>
    /// <param name="window">The window.</param>
    /// <param name="part">The part.</param>
    /// <param name="button">The button.</param>
    internal static void Click(Window window, Control part, MouseButton button)
    {
        window.UpdateLayout();
        var position = part.TranslatePoint(new Rect(part.Bounds.Size).Center, window)!.Value;
        window.MouseDown(position, button);
        window.MouseUp(position, button);
    }

    /// <summary>Finds a named part of the control's template.</summary>
    /// <typeparam name="T">The part's type.</typeparam>
    /// <param name="name">The part's name.</param>
    /// <returns>The part.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the template has no such part.</exception>
    internal T Find<T>(string name)
        where T : Control
    {
        foreach (var visual in _control.GetVisualDescendants())
        {
            if (visual is T part && part.Name == name)
            {
                return part;
            }
        }

        throw new InvalidOperationException($"The template has no {name}.");
    }

    /// <summary>Presses and releases a mouse button in the middle of a part.</summary>
    /// <param name="part">The part.</param>
    /// <param name="button">The button.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void Click(Control part, MouseButton button = MouseButton.Left) => Click(Window, part, button);

    /// <summary>Converts a position on a part to one on the window.</summary>
    /// <param name="part">The part.</param>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <returns>The position on the window.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal Point GetPosition(Control part, double x, double y) => part.TranslatePoint(new(x, y), Window)!.Value;
}
