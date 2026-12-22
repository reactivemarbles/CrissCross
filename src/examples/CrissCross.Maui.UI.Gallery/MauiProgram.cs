// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Maui.UI;

namespace CrissCross.Maui.UI.Gallery;

/// <summary>Builds the MAUI gallery application.</summary>
public static class MauiProgram
{
    /// <summary>Creates the MAUI application.</summary>
    /// <returns>The configured MAUI application.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>().UseCrissCrossMauiUi().Build();
}
