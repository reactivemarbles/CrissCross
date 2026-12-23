// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the content of a <see cref="FluentWindow"/>. Style this type to change how these windows look.</summary>
[DebuggerDisplay("FluentWindowChrome: {Title}")]
public partial class FluentWindowChrome : WindowChrome
{
    /// <summary>Initializes a new instance of the <see cref="FluentWindowChrome"/> class.</summary>
    public FluentWindowChrome() => DefaultStyleKey = typeof(FluentWindowChrome);
}
