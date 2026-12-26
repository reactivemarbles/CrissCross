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

/// <summary>Exposes a picker's second color through the common color storage interface.</summary>
/// <param name="storage">The store that owns the second color.</param>
internal sealed class SecondColorDecorator(ISecondColorStorage storage) : IColorStateStorage
{
    /// <summary>Gets or sets the second color in the underlying store.</summary>
    public ColorState ColorState
    {
        get => storage.SecondColorState;
        set => storage.SecondColorState = value;
    }
}
