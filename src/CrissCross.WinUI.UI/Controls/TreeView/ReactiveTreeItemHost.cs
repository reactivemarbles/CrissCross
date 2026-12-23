// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the view of a <see cref="ReactiveTreeItem"/> and selects the item in its tree on request.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ReactiveTreeItemHost : ViewModelViewHost
{
    /// <summary>Identifies the <see cref="Item"/> dependency property.</summary>
    public static readonly DependencyProperty ItemProperty = DependencyProperty.Register(
        nameof(Item),
        typeof(ReactiveTreeItem),
        typeof(ReactiveTreeItemHost),
        new(null, static (d, _) => ((ReactiveTreeItemHost)d).ObserveItem()));

    /// <summary>The item whose selection state is observed.</summary>
    private ReactiveTreeItem? _observedItem;

    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeItemHost"/> class.</summary>
    public ReactiveTreeItemHost()
    {
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<ReactiveTreeItemHost>(static element => element.OnUnloaded());
    }

    /// <summary>Gets or sets the tree item to show.</summary>
    public ReactiveTreeItem? Item
    {
        get => (ReactiveTreeItem?)GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{GetType().Name}, {Item}";

    /// <summary>Finds the tree that contains an element.</summary>
    /// <param name="element">The element to start from.</param>
    /// <returns>The nearest tree, or <c>null</c> outside a tree.</returns>
    private static TreeView? FindTree(DependencyObject element)
    {
        var current = VisualTreeHelper.GetParent(element);
        while (current is not null and not TreeView)
        {
            current = VisualTreeHelper.GetParent(current);
        }

        return current as TreeView;
    }

    /// <summary>Starts observing the item when the host appears.</summary>
    /// <param name="sender">The host.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnLoaded(object sender, RoutedEventArgs e) => ObserveItem();

    /// <summary>Stops observing the item when the host disappears.</summary>
    private void OnUnloaded()
    {
        _observedItem?.PropertyChanged -= OnItemPropertyChanged;
        _observedItem = null;
    }

    /// <summary>Observes the current item instead of the previous one.</summary>
    private void ObserveItem()
    {
        _observedItem?.PropertyChanged -= OnItemPropertyChanged;
        _observedItem = IsLoaded ? Item : null;
        if (_observedItem is not { } item)
        {
            return;
        }

        item.PropertyChanged += OnItemPropertyChanged;
        if (!item.IsSelected)
        {
            return;
        }

        SelectItem(item);
    }

    /// <summary>Follows a selection change that the application made on the item.</summary>
    /// <param name="sender">The item.</param>
    /// <param name="e">The name of the changed property.</param>
    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ReactiveTreeItem.IsSelected) || sender is not ReactiveTreeItem item)
        {
            return;
        }

        SelectItem(item);
    }

    /// <summary>Makes the selection of the tree match the state of the item.</summary>
    /// <param name="item">The item.</param>
    private void SelectItem(ReactiveTreeItem item)
    {
        if (FindTree(this) is not { } tree || ReferenceEquals(tree.SelectedItem, item) == item.IsSelected)
        {
            return;
        }

        tree.SelectedItem = item.IsSelected ? item : null;
    }
}
