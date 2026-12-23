// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A message listener, reduced to its name.</summary>
[System.Diagnostics.DebuggerDisplay("TestMessageListener: {Name}")]
internal sealed class TestMessageListener : IListenForMessages
{
    /// <inheritdoc />
    public string Name { get; set; } = string.Empty;
}
