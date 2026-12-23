// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a hierarchy of items and reports the selected <see cref="ReactiveTreeItem"/>.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class TreeView : Microsoft.UI.Xaml.Controls.TreeView
{
    /// <summary>Identifies the <see cref="SelectedItem"/> dependency property.</summary>
    public static new readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register(
        nameof(SelectedItem),
        typeof(ReactiveTreeItem),
        typeof(TreeView),
        new(null, OnSelectedItemPropertyChanged));

    /// <summary>Initializes a new instance of the <see cref="TreeView"/> class.</summary>
    public TreeView()
    {
        DefaultStyleKey = typeof(TreeView);
        SelectionChanged += OnSelectionChanged;
    }

    /// <summary>Gets or sets the currently selected item in the tree.</summary>
    /// <remarks>
    /// If no item is selected, the property value is <see langword="null"/>. A new value selects the item and expands
    /// its ancestors.
    /// </remarks>
    public new ReactiveTreeItem? SelectedItem
    {
        get => (ReactiveTreeItem?)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {SelectedItem}";

    /// <summary>Selects the new item in the tree and updates the state of both items.</summary>
    /// <param name="d">The tree whose selection changed.</param>
    /// <param name="e">The old and new items.</param>
    private static void OnSelectedItemPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var tree = (Microsoft.UI.Xaml.Controls.TreeView)d;
        if (e.OldValue is ReactiveTreeItem oldItem)
        {
            oldItem.IsSelected = false;
        }

        if (e.NewValue is ReactiveTreeItem newItem)
        {
            newItem.ExpandAncestors();
            newItem.IsSelected = true;
        }

        if (ReferenceEquals(tree.SelectedItem, e.NewValue))
        {
            return;
        }

        tree.SelectedItem = e.NewValue;
    }

    /// <summary>Takes over the item that the user selected.</summary>
    /// <param name="sender">The tree.</param>
    /// <param name="args">The added and removed items.</param>
    private void OnSelectionChanged(
        Microsoft.UI.Xaml.Controls.TreeView sender,
        Microsoft.UI.Xaml.Controls.TreeViewSelectionChangedEventArgs args) => SelectedItem = sender.SelectedItem as ReactiveTreeItem;
}
