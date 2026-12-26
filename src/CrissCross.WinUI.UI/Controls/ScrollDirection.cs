// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Direction of ScrollViewer.</summary>
public enum ScrollDirection
{
    /// <summary>Vertical scroll direction.</summary>
    Vertical = 0,

    /// <summary>Horizontal scroll direction.</summary>
    Horizontal = 1,
}
