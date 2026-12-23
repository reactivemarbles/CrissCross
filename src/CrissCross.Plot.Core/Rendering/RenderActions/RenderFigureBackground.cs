// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Renders the figure background.</summary>
public class RenderFigureBackground : IRenderAction
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp) => rp.Plot.FigureBackground?.Render(rp, rp.ScaledFigureRect);
}
