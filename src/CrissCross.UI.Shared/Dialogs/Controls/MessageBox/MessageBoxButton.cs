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

/// <summary>Defines constants that specify the default button on a <see cref="MessageBox"/>.</summary>
public enum MessageBoxButton
{
    /// <summary>The primary button.</summary>
    Primary = 0,

    /// <summary>The secondary button.</summary>
    Secondary = 1,

    /// <summary>The close button.</summary>
    Close = 2,
}
