// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.Builder;

namespace CrissCross.WPF.Plot.Test;

/// <summary>The application class for the CrissCross WPF plot demo.</summary>
[System.Diagnostics.DebuggerDisplay("App: {MainWindow}")]
public partial class App
{
    /// <summary>Initializes a new instance of the <see cref="App"/> class. It also configures ReactiveUI.</summary>
    /// <remarks>This constructor sets up ReactiveUI service registration and WPF platform support. Call it once, when the application starts.</remarks>
    public App() => RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
}
