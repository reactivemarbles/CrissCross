// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Renders the plot's panels.</summary>
public class RenderPanels : IRenderAction
{
    /// <inheritdoc/>
    public void Render(RenderPack rp)
    {
        foreach (var panel in rp.Plot.Axes.GetPanels())
        {
            var size = rp.Layout.PanelSizes[panel];
            var offset = rp.Layout.PanelOffsets[panel];
            panel.Render(rp, size, offset);
        }
    }
}
