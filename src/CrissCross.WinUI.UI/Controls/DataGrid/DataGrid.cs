// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using CommunityToolkit.WinUI.UI.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Applies shared styles to check box columns without overriding styles set on individual columns.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DataGrid : CommunityToolkit.WinUI.UI.Controls.DataGrid
{
    /// <summary>The DependencyProperty that represents the <see cref="CheckBoxColumnElementStyle"/> property.</summary>
    public static readonly DependencyProperty CheckBoxColumnElementStyleProperty = DependencyProperty.Register(
        nameof(CheckBoxColumnElementStyle),
        typeof(Style),
        typeof(DataGrid),
        new(null, static (d, e) => ((DataGrid)d).UpdateColumnElementStyles(e.OldValue as Style, null)));

    /// <summary>The DependencyProperty that represents the CheckBoxColumnEditingElementStyle property.</summary>
    public static readonly DependencyProperty CheckBoxColumnEditingElementStyleProperty = DependencyProperty.Register(
        nameof(CheckBoxColumnEditingElementStyle),
        typeof(Style),
        typeof(DataGrid),
        new(null, static (d, e) => ((DataGrid)d).UpdateColumnElementStyles(null, e.OldValue as Style)));

    /// <summary>Initializes a new instance of the <see cref="DataGrid"/> class.</summary>
    public DataGrid() => Columns.CollectionChanged += ColumnsOnCollectionChanged;

    /// <summary>Gets or sets the display style for check box columns that have no local display style.</summary>
    public Style? CheckBoxColumnElementStyle
    {
        get => (Style?)GetValue(CheckBoxColumnElementStyleProperty);
        set => SetValue(CheckBoxColumnElementStyleProperty, value);
    }

    /// <summary>Gets or sets the editing style for check box columns that have no local editing style.</summary>
    public Style? CheckBoxColumnEditingElementStyle
    {
        get => (Style?)GetValue(CheckBoxColumnEditingElementStyleProperty);
        set => SetValue(CheckBoxColumnEditingElementStyleProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Columns.Count} columns";

    /// <summary>Chooses the style of a column.</summary>
    /// <typeparam name="T">The type of the style.</typeparam>
    /// <param name="current">The style of the column.</param>
    /// <param name="previousShared">The shared style that the grid had before, if it changed.</param>
    /// <param name="shared">The shared style of the grid.</param>
    /// <returns>The shared style, unless the column has a style of its own.</returns>
    internal static T? ChooseStyle<T>(T? current, T? previousShared, T? shared)
        where T : class => current is null || ReferenceEquals(current, previousShared) ? shared : current;

    /// <summary>Applies the shared styles to new columns.</summary>
    /// <param name="sender">The column collection that changed.</param>
    /// <param name="e">The collection change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ColumnsOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        UpdateColumnElementStyles(null, null);

    /// <summary>Applies the shared styles to each check box column without styles of its own.</summary>
    /// <param name="previousElementStyle">The previous shared display style, if it changed.</param>
    /// <param name="previousEditingStyle">The previous shared editing style, if it changed.</param>
    private void UpdateColumnElementStyles(Style? previousElementStyle, Style? previousEditingStyle)
    {
        foreach (var column in Columns)
        {
            if (column is not DataGridCheckBoxColumn checkBoxColumn)
            {
                continue;
            }

            checkBoxColumn.ElementStyle = ChooseStyle(checkBoxColumn.ElementStyle, previousElementStyle, CheckBoxColumnElementStyle);
            checkBoxColumn.EditingElementStyle = ChooseStyle(
                checkBoxColumn.EditingElementStyle,
                previousEditingStyle,
                CheckBoxColumnEditingElementStyle);
        }
    }
}
