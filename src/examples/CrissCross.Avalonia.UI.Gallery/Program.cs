// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using Avalonia;

namespace CrissCross.Avalonia.UI.Gallery;

/// <summary>Program entry point.</summary>
internal static class Program
{
    /// <summary>Starts the gallery on the UI thread.</summary>
    /// <param name="args">The desktop application's startup arguments.</param>
    [STAThread]
    internal static void Main(string[] args) => _ = BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    /// <summary>Configures Avalonia for the visual designer and desktop entry point.</summary>
    /// <returns>The gallery's application builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static AppBuilder BuildAvaloniaApp() => App.CreateDesktopBuilder();
}
