// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Specifies the unit of the cache around the visible area of a virtualizing panel.</summary>
public enum VirtualizationCacheLengthUnit
{
    /// <summary>The cache length counts device-independent pixels.</summary>
    Pixel = 0,

    /// <summary>The cache length counts items.</summary>
    Item = 1,

    /// <summary>The cache length counts visible pages.</summary>
    Page = 2,
}
