// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Android.App;
using Android.Runtime;

namespace CrissCross.Maui.Plot.Example;

/// <summary>The Android application class that starts the .NET Multi-platform App UI (MAUI) plot example app.</summary>
/// <seealso cref="MauiApplication" />
[Application]
public class MainApplication : MauiApplication
{
    /// <summary>Initializes a new instance of the <see cref="MainApplication"/> class.</summary>
    /// <param name="handle">The native handle of the Java object that this instance wraps. Android supplies this value.</param>
    /// <param name="ownership">How the handle is owned and released between Java and .NET. Android supplies this value.</param>
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    /// <summary>Creates and configures the MAUI app.</summary>
    /// <returns>The configured app that <c>MauiProgram</c> builds.</returns>
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
