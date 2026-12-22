// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Updates axis limits for plottables that manage their own limits.</summary>
public class ExecutePlottableAxisManagers : IRenderAction
{
    /// <inheritdoc/>
    public void Render(RenderPack rp)
    {
        List<IManagesAxisLimits> axisLimitManagers = [];
        foreach (var plottable in rp.Plot.PlottableList)
        {
            if (plottable is IManagesAxisLimits axisLimitManager && axisLimitManager.ManageAxisLimits)
            {
                axisLimitManagers.Add(axisLimitManager);
            }
        }

        foreach (var axisLimitManager in axisLimitManagers)
        {
            axisLimitManager.UpdateAxisLimits(rp.Plot);
        }
    }
}
