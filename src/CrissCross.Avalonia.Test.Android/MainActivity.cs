// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace CrissCross.Avalonia.Test.Android;

/// <summary>The Android activity that starts the Avalonia test application. It is the screen that Android opens from the app launcher.</summary>
[Activity(
    Label = "CrissCross.Avalonia.Test.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity;
