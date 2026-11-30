// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Lets CrissCross row presenters limit a grid column to a minimum and maximum width.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:ListView&gt;
///     &lt;ui:ListView.View&gt;
///         &lt;ui:GridView&gt;
///             &lt;ui:GridViewColumn
///                 MinWidth="100"
///                 MaxWidth="200"
///                 DisplayMemberBinding="{Binding FirstName}"
///                 Header="First Name" /&gt;
///         &lt;/ui:GridView&gt;
///     &lt;/ui:ListView.View&gt;
/// &lt;/ui:ListView&gt;
/// </code>
/// </example>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class GridViewColumn : System.Windows.Controls.GridViewColumn
{
    /// <summary>Identifies the <see cref="MinWidth"/> dependency property.</summary>
    public static readonly DependencyProperty MinWidthProperty = DependencyProperty.Register(
        nameof(MinWidth),
        typeof(double),
        typeof(GridViewColumn),
        new FrameworkPropertyMetadata(0.0, OnMinWidthChanged));

    /// <summary>Identifies the <see cref="MaxWidth"/> dependency property.</summary>
    public static readonly DependencyProperty MaxWidthProperty = DependencyProperty.Register(
        nameof(MaxWidth),
        typeof(double),
        typeof(GridViewColumn),
        new FrameworkPropertyMetadata(double.PositiveInfinity, OnMaxWidthChanged));

    /// <summary>Gets or sets the minimum width of the column.</summary>
    /// <value>The minimum width in device-independent units. The default is zero.</value>
    public double MinWidth
    {
        get => (double)GetValue(MinWidthProperty);
        set => SetValue(MinWidthProperty, value);
    }

    /// <summary>Gets or sets the maximum width of the column.</summary>
    /// <value>The maximum width in device-independent units. Positive infinity leaves it unrestricted.</value>
    public double MaxWidth
    {
        get => (double)GetValue(MaxWidthProperty);
        set => SetValue(MaxWidthProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Limits a finite width to the range between <see cref="MinWidth"/> and <see cref="MaxWidth"/>.</summary>
    /// <remarks>Automatic or infinite widths remain unchanged.</remarks>
    internal void UpdateDesiredWidth()
    {
        if (double.IsNaN(Width) || double.IsInfinity(Width))
        {
            return;
        }

        Width = Math.Clamp(Width, MinWidth, MaxWidth);
    }

    /// <summary>Lets derived columns respond to a change in the minimum width.</summary>
    /// <param name="e">The old and new minimum widths.</param>
    protected virtual void OnMinWidthChanged(DependencyPropertyChangedEventArgs e)
    {
        // Hook for derived classes to react to MinWidth property changes
    }

    /// <summary>Lets derived columns respond to a change in the maximum width.</summary>
    /// <param name="e">The old and new maximum widths.</param>
    protected virtual void OnMaxWidthChanged(DependencyPropertyChangedEventArgs e)
    {
        // Hook for derived classes to react to MaxWidth property changes
    }

    /// <summary>Passes a minimum width change to a column's override.</summary>
    /// <param name="d">The object on which the minimum width changed.</param>
    /// <param name="e">The data describing the width change.</param>
    private static void OnMinWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not GridViewColumn self)
        {
            return;
        }

        self.OnMinWidthChanged(e);
    }

    /// <summary>Passes a maximum width change to a column's override.</summary>
    /// <param name="d">The object on which the maximum width changed.</param>
    /// <param name="e">The data describing the width change.</param>
    private static void OnMaxWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not GridViewColumn self)
        {
            return;
        }

        self.OnMaxWidthChanged(e);
    }
}
