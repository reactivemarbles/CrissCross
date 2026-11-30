// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows;
using ReactiveUI.Builder;

namespace CrissCross.WPF.Test;

/// <summary>The Windows Presentation Foundation (WPF) test application for CrissCross navigation.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class App : Application
{
    /// <summary>Gets the text shown by the debugger.</summary>
    private string DebuggerDisplay => nameof(App);

    /// <summary>Limits the application to one running instance, sets up ReactiveUI for WPF and raises the <see cref="E:System.Windows.Application.Startup" /> event.</summary>
    /// <param name="e">A <see cref="T:System.Windows.StartupEventArgs" /> that contains the event data.</param>
    protected override void OnStartup(StartupEventArgs e)
    {
        // This will prevent multiple instances of the application from running at the same time.
        Make.SingleInstance("MyUniqueAppName ddd81fc8-9107-4e33-b848-cac4c3ec3d2a");
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
        base.OnStartup(e);
    }
}
