// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows one item of a <see cref="ListView"/>, either with a template or as a row of cells.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ListViewItem : Microsoft.UI.Xaml.Controls.ListViewItem
{
    /// <summary>Identifies the <see cref="ViewState"/> dependency property.</summary>
    public static readonly DependencyProperty ViewStateProperty = DependencyProperty.Register(
        nameof(ViewState),
        typeof(ListViewViewState),
        typeof(ListViewItem),
        new(ListViewViewState.Default, OnTemplateChoiceChanged));

    /// <summary>Identifies the <see cref="GridViewTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty GridViewTemplateProperty = DependencyProperty.Register(
        nameof(GridViewTemplate),
        typeof(ControlTemplate),
        typeof(ListViewItem),
        new(null, OnTemplateChoiceChanged));

    /// <summary>Identifies the <see cref="View"/> dependency property.</summary>
    public static readonly DependencyProperty ViewProperty = DependencyProperty.Register(
        nameof(View),
        typeof(GridView),
        typeof(ListViewItem),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ListViewItem"/> class.</summary>
    public ListViewItem() => DefaultStyleKey = typeof(ListViewItem);

    /// <summary>Gets or sets how the item is shown. The list sets it for its items.</summary>
    public ListViewViewState ViewState
    {
        get => (ListViewViewState)GetValue(ViewStateProperty);
        set => SetValue(ViewStateProperty, value);
    }

    /// <summary>Gets or sets the template used while the item is a row of cells.</summary>
    public ControlTemplate? GridViewTemplate
    {
        get => (ControlTemplate?)GetValue(GridViewTemplateProperty);
        set => SetValue(GridViewTemplateProperty, value);
    }

    /// <summary>Gets or sets the view that supplies the columns while the item is a row of cells. The list sets it for its items.</summary>
    public GridView? View
    {
        get => (GridView?)GetValue(ViewProperty);
        set => SetValue(ViewProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => Content?.ToString() ?? GetType().Name;

    /// <summary>Applies the template that fits the view state.</summary>
    /// <param name="d">The item that changed.</param>
    /// <param name="e">The property change data.</param>
    private static void OnTemplateChoiceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var item = (ListViewItem)d;
        ListView.ApplyViewTemplate(item, item.ViewState, item.GridViewTemplate);
    }
}
