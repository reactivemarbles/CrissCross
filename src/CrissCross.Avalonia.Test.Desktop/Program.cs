// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;

using Avalonia;
using ReactiveUI.Avalonia;

namespace CrissCross.Avalonia.Test.Desktop;

/// <summary>Provides the desktop application entry point.</summary>
internal static class Program
{
    /// <summary>Avalonia configuration, don't remove; also used by visual designer.</summary>
    /// <returns>The configured Avalonia application builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI(static b => { });

    /// <summary>
    /// Initialization code. Don't use any Avalonia, third-party APIs or any
    /// SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    /// yet and stuff might break.
    /// </summary>
    /// <param name="args">The command-line arguments passed to the application.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [STAThread]
    private static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);
}
