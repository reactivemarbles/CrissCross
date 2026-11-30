// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.MAUI.Test;

/// <summary>Configures and builds the .NET Multi-platform App UI (MAUI) test application.</summary>
public static class MauiProgram
{
    /// <summary>Creates the MAUI application that uses <see cref="App"/> and registers the Open Sans regular and semibold fonts.</summary>
    /// <returns>The built application.</returns>
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        _ = builder
            .UseMauiApp<App>()
            .ConfigureFonts(static fonts =>
            {
                _ = fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                _ = fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        return builder.Build();
    }
}
