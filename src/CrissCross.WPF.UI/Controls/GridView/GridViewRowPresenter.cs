// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Measures and positions a grid row after applying width limits to CrissCross columns.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class GridViewRowPresenter : System.Windows.Controls.GridViewRowPresenter
{
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Positions the row cells using the column widths after applying their limits.</summary>
    /// <param name="arrangeSize">The area available for positioning the row.</param>
    /// <returns>The final size used to display the row.</returns>
    protected override Size ArrangeOverride(Size arrangeSize)
    {
        // update the desired width of each column (clamps desiredwidth to MinWidth and MaxWidth)
        if (Columns is not null)
        {
            foreach (var candidate in Columns)
            {
                if (candidate is GridViewColumn column)
                {
                    column.UpdateDesiredWidth();
                }
            }
        }

        return base.ArrangeOverride(arrangeSize);
    }

    /// <summary>Measures the row content after applying the CrissCross column width limits.</summary>
    /// <param name="constraint">The available size for the row.</param>
    /// <returns>The size the row needs.</returns>
    protected override Size MeasureOverride(Size constraint)
    {
        if (Columns is not null)
        {
            foreach (var candidate in Columns)
            {
                if (candidate is GridViewColumn column)
                {
                    column.UpdateDesiredWidth();
                }
            }
        }

        return base.MeasureOverride(constraint);
    }
}
