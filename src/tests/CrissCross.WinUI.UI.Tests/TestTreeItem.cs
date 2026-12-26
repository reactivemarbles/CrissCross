// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A tree node that shows its name.</summary>
[System.Diagnostics.DebuggerDisplay("TestTreeItem: {ViewModel}")]
internal sealed class TestTreeItem : ReactiveTreeItem
{
    /// <summary>Initializes a new instance of the <see cref="TestTreeItem"/> class.</summary>
    /// <param name="name">The name of the node.</param>
    internal TestTreeItem(string name) => ViewModel = name;

    /// <summary>Initializes a new instance of the <see cref="TestTreeItem"/> class.</summary>
    /// <param name="name">The name of the node.</param>
    /// <param name="children">The first child nodes.</param>
    internal TestTreeItem(string name, IEnumerable<ReactiveTreeItem> children)
        : base(children) => ViewModel = name;

    /// <inheritdoc />
    public override object ViewModel { get; }
}
