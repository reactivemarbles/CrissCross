// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Raises the render-starting event.</summary>
public class RenderStartingEvent : IRenderAction
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp) => rp.Plot.RenderManager.RenderStarting.Invoke(this, rp);
}
