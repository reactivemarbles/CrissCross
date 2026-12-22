// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity;

/// <summary>Structures for commonly used mouse buttons. Use these as a safer alternative to instantiating your own.</summary>
public static class StandardMouseButtons
{
    /// <summary>Gets the left mouse button.</summary>
    public static readonly MouseButton Left = new("left");

    /// <summary>Gets the right mouse button.</summary>
    public static readonly MouseButton Right = new("right");

    /// <summary>Gets the middle mouse button.</summary>
    public static readonly MouseButton Middle = new("middle");

    /// <summary>Gets the mouse wheel button.</summary>
    public static readonly MouseButton Wheel = new("wheel");
}
