// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Android.App;
using Android.Content.PM;

namespace CrissCross.MAUI.Test;

/// <summary>
/// The Android activity that starts the test application with the splash theme. It is the launcher activity.
/// It handles screen size, orientation, layout, density and user interface mode changes itself.
/// </summary>
/// <seealso cref="MauiAppCompatActivity" />
[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize
        | ConfigChanges.Orientation
        | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize
        | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity;
