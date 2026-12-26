// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Specifies identifiers to indicate the return value of a <see cref="ContentDialog"/>.</summary>
public enum ContentDialogResult
{
    /// <summary>No button was tapped.</summary>
    None = 0,

    /// <summary>The primary button was tapped by the user.</summary>
    Primary = 1,

    /// <summary>The secondary button was tapped by the user.</summary>
    Secondary = 2,
}
