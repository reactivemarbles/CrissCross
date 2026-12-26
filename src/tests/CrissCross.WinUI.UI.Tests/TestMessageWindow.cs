// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A window with a name, reduced to its message contract.</summary>
/// <param name="Owner">The name of the window.</param>
[System.Diagnostics.DebuggerDisplay("TestMessageWindow: {Owner}")]
internal sealed record TestMessageWindow(string Owner) : ICanShowMessages;
