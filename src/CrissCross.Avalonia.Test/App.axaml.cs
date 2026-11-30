// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CrissCross.Avalonia.Test.Views;

namespace CrissCross.Avalonia.Test;

/// <summary>The Avalonia test application. It creates the first window or view for the platform it runs on.</summary>
/// <seealso cref="Application" />
public class App : Application
{
    /// <summary>Sets up the application by loading its XAML.</summary>
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    /// <summary>Creates the main window on desktop, or the main view on activity and single-view platforms, after Avalonia finishes starting.</summary>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = MainWindow.Create();
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime activity)
        {
            activity.MainViewFactory = static () => MainUserControl.Create();
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = MainUserControl.Create();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
