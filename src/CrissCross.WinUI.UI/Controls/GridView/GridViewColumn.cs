// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes one column of a <see cref="GridView"/>, with limits for its width.</summary>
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
public class GridViewColumn : DependencyObject
{
    /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(GridViewColumn),
        new(null, OnContentPropertyChanged));

    /// <summary>Identifies the <see cref="HeaderTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderTemplateProperty = DependencyProperty.Register(
        nameof(HeaderTemplate),
        typeof(DataTemplate),
        typeof(GridViewColumn),
        new(null, OnContentPropertyChanged));

    /// <summary>Identifies the <see cref="HeaderContainerStyle"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderContainerStyleProperty = DependencyProperty.Register(
        nameof(HeaderContainerStyle),
        typeof(Style),
        typeof(GridViewColumn),
        new(null, OnContentPropertyChanged));

    /// <summary>Identifies the <see cref="CellTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty CellTemplateProperty = DependencyProperty.Register(
        nameof(CellTemplate),
        typeof(DataTemplate),
        typeof(GridViewColumn),
        new(null, OnContentPropertyChanged));

    /// <summary>Identifies the <see cref="CellTemplateSelector"/> dependency property.</summary>
    public static readonly DependencyProperty CellTemplateSelectorProperty = DependencyProperty.Register(
        nameof(CellTemplateSelector),
        typeof(DataTemplateSelector),
        typeof(GridViewColumn),
        new(null, OnContentPropertyChanged));

    /// <summary>Identifies the <see cref="Width"/> dependency property.</summary>
    public static readonly DependencyProperty WidthProperty = DependencyProperty.Register(
        nameof(Width),
        typeof(double),
        typeof(GridViewColumn),
        new(double.NaN, static (d, _) => ((GridViewColumn)d).OnWidthLimitsChanged()));

    /// <summary>Identifies the <see cref="MinWidth"/> dependency property.</summary>
    public static readonly DependencyProperty MinWidthProperty = DependencyProperty.Register(
        nameof(MinWidth),
        typeof(double),
        typeof(GridViewColumn),
        new(0D, OnMinWidthPropertyChanged));

    /// <summary>Identifies the <see cref="MaxWidth"/> dependency property.</summary>
    public static readonly DependencyProperty MaxWidthProperty = DependencyProperty.Register(
        nameof(MaxWidth),
        typeof(double),
        typeof(GridViewColumn),
        new(double.PositiveInfinity, OnMaxWidthPropertyChanged));

    /// <summary>The smallest width change that needs a new layout.</summary>
    private const double WidthTolerance = 0.01D;

    /// <summary>The width that the widest measured cell needs.</summary>
    private double _contentWidth;

    /// <summary>Occurs when the width of the header and cells changes.</summary>
    internal event EventHandler? ActualWidthChanged;

    /// <summary>Occurs when the header or the cells must be created again.</summary>
    internal event EventHandler? ContentChanged;

    /// <summary>Gets or sets the content of the column header.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the template that displays the header content.</summary>
    public DataTemplate? HeaderTemplate
    {
        get => (DataTemplate?)GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    /// <summary>Gets or sets the style of the column header. It replaces the style from the view.</summary>
    public Style? HeaderContainerStyle
    {
        get => (Style?)GetValue(HeaderContainerStyleProperty);
        set => SetValue(HeaderContainerStyleProperty, value);
    }

    /// <summary>Gets or sets the template that displays a cell.</summary>
    public DataTemplate? CellTemplate
    {
        get => (DataTemplate?)GetValue(CellTemplateProperty);
        set => SetValue(CellTemplateProperty, value);
    }

    /// <summary>Gets or sets the selector that picks a cell template for each row.</summary>
    public DataTemplateSelector? CellTemplateSelector
    {
        get => (DataTemplateSelector?)GetValue(CellTemplateSelectorProperty);
        set => SetValue(CellTemplateSelectorProperty, value);
    }

    /// <summary>Gets or sets the binding that supplies the text of a cell. It wins over the cell templates.</summary>
    public Binding? DisplayMemberBinding
    {
        get;
        set
        {
            if (ReferenceEquals(field, value))
            {
                return;
            }

            field = value;
            OnContentChanged();
        }
    }

    /// <summary>Gets or sets the requested width. <c>NaN</c> fits the column to its content.</summary>
    public double Width
    {
        get => (double)GetValue(WidthProperty);
        set => SetValue(WidthProperty, value);
    }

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

    /// <summary>Gets the width that the header and the cells use.</summary>
    public double ActualWidth { get; private set; }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => Header?.ToString() ?? GetType().Name;

    /// <summary>Limits a finite width to the range between <see cref="MinWidth"/> and <see cref="MaxWidth"/>.</summary>
    /// <remarks>Automatic or infinite widths remain unchanged.</remarks>
    internal void UpdateDesiredWidth()
    {
        if (!double.IsFinite(Width))
        {
            return;
        }

        Width = GridViewLayout.ResolveWidth(Width, _contentWidth, MinWidth, MaxWidth);
    }

    /// <summary>Makes an automatic column wide enough for a measured cell.</summary>
    /// <param name="width">The width that the cell needs.</param>
    internal void IncludeContentWidth(double width)
    {
        if (width <= _contentWidth)
        {
            return;
        }

        _contentWidth = width;
        UpdateActualWidth();
    }

    /// <summary>Fits the column to the cells that are measured next.</summary>
    internal void FitToContent()
    {
        _contentWidth = 0D;
        Width = double.NaN;
        UpdateActualWidth();
    }

    /// <summary>Lets derived columns respond to a change in the minimum width.</summary>
    /// <param name="e">The old and new minimum widths.</param>
    protected virtual void OnMinWidthChanged(DependencyPropertyChangedEventArgs e)
    {
    }

    /// <summary>Lets derived columns respond to a change in the maximum width.</summary>
    /// <param name="e">The old and new maximum widths.</param>
    protected virtual void OnMaxWidthChanged(DependencyPropertyChangedEventArgs e)
    {
    }

    /// <summary>Asks for new headers and cells after a change of their content.</summary>
    /// <param name="d">The column that changed.</param>
    /// <param name="e">The property change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnContentPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((GridViewColumn)d).OnContentChanged();

    /// <summary>Applies a new minimum width and passes the change to the column's override.</summary>
    /// <param name="d">The object on which the minimum width changed.</param>
    /// <param name="e">The data describing the width change.</param>
    private static void OnMinWidthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var column = (GridViewColumn)d;
        column.OnWidthLimitsChanged();
        column.OnMinWidthChanged(e);
    }

    /// <summary>Applies a new maximum width and passes the change to the column's override.</summary>
    /// <param name="d">The object on which the maximum width changed.</param>
    /// <param name="e">The data describing the width change.</param>
    private static void OnMaxWidthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var column = (GridViewColumn)d;
        column.OnWidthLimitsChanged();
        column.OnMaxWidthChanged(e);
    }

    /// <summary>Raises <see cref="ContentChanged"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnContentChanged() => ContentChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>Applies the width limits and reports the resulting width.</summary>
    private void OnWidthLimitsChanged()
    {
        UpdateDesiredWidth();
        UpdateActualWidth();
    }

    /// <summary>Recomputes the used width and reports a change.</summary>
    private void UpdateActualWidth()
    {
        var width = GridViewLayout.ResolveWidth(Width, _contentWidth, MinWidth, MaxWidth);
        if (Math.Abs(width - ActualWidth) < WidthTolerance)
        {
            return;
        }

        ActualWidth = width;
        ActualWidthChanged?.Invoke(this, EventArgs.Empty);
    }
}
