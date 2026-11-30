// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using ReactiveUI.Builder;

namespace CrissCross.WPF.UI.CC_Nav.Test;

/// <summary>The test application for breadcrumb navigation in CrissCross.</summary>
[System.Diagnostics.DebuggerDisplay("App: {MainWindow}")]
public partial class App : Application
{
    /// <summary>Initializes a new instance of the <see cref="App"/> class. It sets up ReactiveUI for Windows Presentation Foundation (WPF).</summary>
    public App() => RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
}
