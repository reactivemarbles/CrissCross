// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Specifies whether a panel scrolls by a fixed distance or by whole items.</summary>
public enum ScrollUnit
{
    /// <summary>Each step scrolls a number of device-independent pixels.</summary>
    Pixel = 0,

    /// <summary>Each step scrolls a number of items.</summary>
    Item = 1,
}
