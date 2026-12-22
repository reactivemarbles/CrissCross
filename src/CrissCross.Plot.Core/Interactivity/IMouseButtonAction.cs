// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity;

/// <summary>Mouse actions that describe a button changing state.</summary>
public interface IMouseButtonAction : IMouseAction
{
    /// <summary>Gets the mouse button associated with this action.</summary>
    MouseButton Button { get; }

    /// <summary>Gets whether the button is pressed.</summary>
    bool IsPressed { get; }
}
