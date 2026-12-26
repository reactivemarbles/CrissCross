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

/// <summary>Represents IColorStateStorage.</summary>
public interface IColorStateStorage
{
    /// <summary>Gets or sets the state of the color.</summary>
    /// <value>
    /// The state of the color.
    /// </value>
    ColorState ColorState { get; set; }
}
