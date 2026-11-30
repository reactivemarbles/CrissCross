// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Applies axis rules after calculating the layout.</summary>
public class ApplyAxisRulesAfterLayout : IRenderAction
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp) => rp.Plot.Axes.Rules.ForEach(x => x.Apply(rp, beforeLayout: false));
}
