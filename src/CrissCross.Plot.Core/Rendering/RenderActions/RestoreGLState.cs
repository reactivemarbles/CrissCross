// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Restores state for the first OpenGL plottable in the plot.</summary>
public class RestoreGLState : IRenderAction
{
    /// <inheritdoc/>
    public void Render(RenderPack rp)
    {
        foreach (var plottable in rp.Plot.PlottableList)
        {
            if (plottable is not IPlottableGL glPlottable)
            {
                continue;
            }

            glPlottable.RestoreGLState();
            break;
        }
    }
}
