// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects where a <see cref="NumberBox"/> shows the buttons that step its value.</summary>
public enum NumberBoxSpinButtonPlacementMode
{
    /// <summary>The spin buttons are not displayed.</summary>
    Hidden = 0,

    /// <summary>Two small buttons, one above the other, that expand to inline buttons while the number box has the focus.</summary>
    Compact = 1,

    /// <summary>The spin buttons are displayed in an expanded, horizontal orientation.</summary>
    Inline = 2,
}
