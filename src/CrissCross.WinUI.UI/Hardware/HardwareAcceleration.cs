// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Hardware;
#else
namespace CrissCross.WinUI.UI.Hardware;
#endif

/// <summary>Reports the graphics support of this computer.</summary>
public static class HardwareAcceleration
{
    /// <summary>Checks whether the composition engine can draw at a rendering tier.</summary>
    /// <param name="tier">The required tier.</param>
    /// <returns><see langword="true"/> if the tier is available.</returns>
    public static bool IsSupported(RenderingTier tier)
    {
        var capabilities = new Microsoft.UI.Composition.CompositionCapabilities();
        return tier switch
        {
            RenderingTier.NoAcceleration => true,
            RenderingTier.PartialAcceleration => capabilities.AreEffectsSupported(),
            _ => capabilities.AreEffectsFast(),
        };
    }
}
