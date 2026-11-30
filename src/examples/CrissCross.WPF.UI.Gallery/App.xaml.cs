// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.Builder;

namespace CrissCross.WPF.UI.Gallery;

/// <summary>Represents the CrissCross UI Gallery application, which shows examples of the CrissCross user interface controls.</summary>
[System.Diagnostics.DebuggerDisplay("App: {MainWindow}")]
public partial class App
{
    /// <summary>Initializes a new instance of the <see cref="App"/> class.</summary>
    /// <remarks>
    /// The constructor sets up ReactiveUI dependency injection and Windows Presentation Foundation (WPF) support during application startup.
    /// Dependency injection is the way the application registers services and finds them later.
    /// </remarks>
    public App() => RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
}
