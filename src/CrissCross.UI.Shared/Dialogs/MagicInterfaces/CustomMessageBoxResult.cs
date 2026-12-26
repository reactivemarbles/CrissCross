// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Custom Message Box Result.</summary>
public enum CustomMessageBoxResult
{
    /// <summary>The none.</summary>
    None = 0,

    /// <summary>The custom0.</summary>
    Custom0 = 1,

    /// <summary>The custom1.</summary>
    Custom1 = 2,

    /// <summary>The custom2.</summary>
    Custom2 = 3,

    /// <summary>The custom3.</summary>
    Custom3 = 4,

    /// <summary>The custom4.</summary>
    Custom4 = 5,

    /// <summary>The custom5.</summary>
    Custom5 = 6,

    /// <summary>The custom6.</summary>
    Custom6 = 7,

    /// <summary>The custom7.</summary>
    Custom7 = 8,

    /// <summary>The custom8.</summary>
    Custom8 = 9,

    /// <summary>The custom9.</summary>
    Custom9 = 10,

    /// <summary>The cancel.</summary>
    Cancel = 11,
}
