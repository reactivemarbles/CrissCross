// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the items of a <see cref="ListView"/> in columns with headers.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:ListView&gt;
///     &lt;ui:ListView.View&gt;
///         &lt;ui:GridView&gt;
///             &lt;ui:GridViewColumn Header="First Name" DisplayMemberBinding="{Binding FirstName}"/&gt;
///             &lt;ui:GridViewColumn Header="Last Name" DisplayMemberBinding="{Binding LastName}"/&gt;
///         &lt;/ui:GridView&gt;
///     &lt;/ui:ListView.View&gt;
/// &lt;/ui:ListView&gt;
/// </code>
/// </example>
[ContentProperty(Name = nameof(Columns))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class GridView : DependencyObject
{
    /// <summary>Identifies the <see cref="AllowsColumnReorder"/> dependency property.</summary>
    public static readonly DependencyProperty AllowsColumnReorderProperty = DependencyProperty.Register(
        nameof(AllowsColumnReorder),
        typeof(bool),
        typeof(GridView),
        new(true, OnHeaderPropertyChanged));

    /// <summary>Identifies the <see cref="ColumnHeaderContainerStyle"/> dependency property.</summary>
    public static readonly DependencyProperty ColumnHeaderContainerStyleProperty = DependencyProperty.Register(
        nameof(ColumnHeaderContainerStyle),
        typeof(Style),
        typeof(GridView),
        new(null, OnHeaderPropertyChanged));

    /// <summary>Identifies the <see cref="ColumnHeaderTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty ColumnHeaderTemplateProperty = DependencyProperty.Register(
        nameof(ColumnHeaderTemplate),
        typeof(DataTemplate),
        typeof(GridView),
        new(null, OnHeaderPropertyChanged));

    /// <summary>Identifies the <see cref="ColumnHeaderToolTip"/> dependency property.</summary>
    public static readonly DependencyProperty ColumnHeaderToolTipProperty = DependencyProperty.Register(
        nameof(ColumnHeaderToolTip),
        typeof(object),
        typeof(GridView),
        new(null, OnHeaderPropertyChanged));

    /// <summary>Identifies the <see cref="ColumnHeaderContextMenu"/> dependency property.</summary>
    public static readonly DependencyProperty ColumnHeaderContextMenuProperty = DependencyProperty.Register(
        nameof(ColumnHeaderContextMenu),
        typeof(FlyoutBase),
        typeof(GridView),
        new(null, OnHeaderPropertyChanged));

    /// <summary>Occurs when a setting of the headers changes.</summary>
    internal event EventHandler? HeaderSettingsChanged;

    /// <summary>Gets the columns in display order.</summary>
    public GridViewColumnCollection Columns { get; } = [];

    /// <summary>Gets or sets a value indicating whether the user can drag a header to move its column.</summary>
    public bool AllowsColumnReorder
    {
        get => (bool)GetValue(AllowsColumnReorderProperty);
        set => SetValue(AllowsColumnReorderProperty, value);
    }

    /// <summary>Gets or sets the style of the column headers.</summary>
    public Style? ColumnHeaderContainerStyle
    {
        get => (Style?)GetValue(ColumnHeaderContainerStyleProperty);
        set => SetValue(ColumnHeaderContainerStyleProperty, value);
    }

    /// <summary>Gets or sets the template that displays the header content of columns without their own template.</summary>
    public DataTemplate? ColumnHeaderTemplate
    {
        get => (DataTemplate?)GetValue(ColumnHeaderTemplateProperty);
        set => SetValue(ColumnHeaderTemplateProperty, value);
    }

    /// <summary>Gets or sets the tooltip of the column headers.</summary>
    public object? ColumnHeaderToolTip
    {
        get => GetValue(ColumnHeaderToolTipProperty);
        set => SetValue(ColumnHeaderToolTipProperty, value);
    }

    /// <summary>Gets or sets the flyout that opens when the user right-clicks a column header.</summary>
    public FlyoutBase? ColumnHeaderContextMenu
    {
        get => (FlyoutBase?)GetValue(ColumnHeaderContextMenuProperty);
        set => SetValue(ColumnHeaderContextMenuProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Columns.Count} columns";

    /// <summary>Reports a changed header setting to the list.</summary>
    /// <param name="d">The view that changed.</param>
    /// <param name="e">The property change data.</param>
    private static void OnHeaderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var view = (GridView)d;
        view.HeaderSettingsChanged?.Invoke(view, EventArgs.Empty);
    }
}
