// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Applies shared styles to check box columns without overriding styles set on individual columns.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class DataGrid : System.Windows.Controls.DataGrid
{
    /// <summary>The DependencyProperty that represents the <see cref="CheckBoxColumnElementStyle"/> property.</summary>
    public static readonly DependencyProperty CheckBoxColumnElementStyleProperty = DependencyProperty.Register(
        nameof(CheckBoxColumnElementStyle),
        typeof(Style),
        typeof(DataGrid),
        new FrameworkPropertyMetadata(null));

    /// <summary>The DependencyProperty that represents the CheckBoxColumnEditingElementStyle property.</summary>
    public static readonly DependencyProperty CheckBoxColumnEditingElementStyleProperty = DependencyProperty.Register(
        nameof(CheckBoxColumnEditingElementStyle),
        typeof(Style),
        typeof(DataGrid),
        new FrameworkPropertyMetadata(null));

    /// <summary>Gets or sets the display style for check box columns that have no local display style.</summary>
    public Style CheckBoxColumnElementStyle
    {
        get => (Style)GetValue(CheckBoxColumnElementStyleProperty);
        set => SetValue(CheckBoxColumnElementStyleProperty, value);
    }

    /// <summary>Gets or sets the editing style for check box columns that have no local editing style.</summary>
    public Style CheckBoxColumnEditingElementStyle
    {
        get => (Style)GetValue(CheckBoxColumnEditingElementStyleProperty);
        set => SetValue(CheckBoxColumnEditingElementStyleProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Applies the shared column styles and starts observing column changes before raising the initialization event.</summary>
    /// <param name="e">The data for the initialization event.</param>
    protected override void OnInitialized(EventArgs e)
    {
        Columns.CollectionChanged += ColumnsOnCollectionChanged;

        UpdateColumnElementStyles();

        base.OnInitialized(e);
    }

    /// <summary>Refreshes the shared column styles after the column collection changes.</summary>
    /// <param name="sender">The column collection that changed.</param>
    /// <param name="e">The collection change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ColumnsOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        UpdateColumnElementStyles();

    /// <summary>Checks each column for missing display or editing styles.</summary>
    private void UpdateColumnElementStyles()
    {
        foreach (var singleColumn in Columns)
        {
            UpdateSingleColumn(singleColumn);
        }
    }

    /// <summary>Binds unset check box styles to the grid defaults. Other column types are ignored.</summary>
    /// <param name="dataGridColumn">The column to inspect.</param>
    private void UpdateSingleColumn(DataGridColumn dataGridColumn)
    {
        if (dataGridColumn is not DataGridCheckBoxColumn checkBoxColumn)
        {
            return;
        }

        if (checkBoxColumn.ReadLocalValue(DataGridBoundColumn.ElementStyleProperty) == DependencyProperty.UnsetValue)
        {
            _ = BindingOperations.SetBinding(
                checkBoxColumn,
                DataGridBoundColumn.ElementStyleProperty,
                new Binding { Path = new(CheckBoxColumnElementStyleProperty), Source = this });
        }

        if (
            checkBoxColumn.ReadLocalValue(DataGridBoundColumn.EditingElementStyleProperty)
            != DependencyProperty.UnsetValue)
        {
            return;
        }

        _ = BindingOperations.SetBinding(
            checkBoxColumn,
            DataGridBoundColumn.EditingElementStyleProperty,
            new Binding { Path = new(CheckBoxColumnEditingElementStyleProperty), Source = this });
    }
}
