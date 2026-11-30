// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Exposes a picker's hint color through the common color storage interface.</summary>
/// <param name="storage">The store that owns the hint color.</param>
internal sealed class HintColorDecorator(IHintColorStateStorage storage) : IColorStateStorage
{
    /// <summary>Gets or sets the hint color in the underlying store.</summary>
    public ColorState ColorState
    {
        get => storage.HintColorState;
        set => storage.HintColorState = value;
    }
}
