// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Lets the user choose one option from a row of segments.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class SegmentedControl : ItemsControl
{
    /// <summary>Property for <see cref="SelectionState"/>.</summary>
    public static readonly DependencyProperty SelectionStateProperty = DependencyProperty.Register(
        nameof(SelectionState),
        typeof(SegmentedSelectionState),
        typeof(SegmentedControl),
        new(null, OnSelectionStateChanged));

    /// <summary>Property for <see cref="SelectedKey"/>.</summary>
    public static readonly DependencyProperty SelectedKeyProperty = DependencyProperty.Register(
        nameof(SelectedKey),
        typeof(string),
        typeof(SegmentedControl),
        new(null, static (d, _) => ((SegmentedControl)d).UpdateSelection()));

    /// <summary>Property for <see cref="SelectionChangedCommand"/>.</summary>
    public static readonly DependencyProperty SelectionChangedCommandProperty = DependencyProperty.Register(
        nameof(SelectionChangedCommand),
        typeof(ICommand),
        typeof(SegmentedControl),
        new(null, static (d, _) => ((SegmentedControl)d).UpdateCommand()));

    /// <summary>Whether the control checks a segment itself.</summary>
    private bool _isUpdating;

    /// <summary>Initializes a new instance of the <see cref="SegmentedControl"/> class.</summary>
    public SegmentedControl() => DefaultStyleKey = typeof(SegmentedControl);

    /// <summary>Gets or sets the shared segmented selection state.</summary>
    public SegmentedSelectionState? SelectionState
    {
        get => (SegmentedSelectionState?)GetValue(SelectionStateProperty);
        set => SetValue(SelectionStateProperty, value);
    }

    /// <summary>Gets or sets the selected segment key.</summary>
    /// <remarks>The control updates the key when the user selects a segment. Use a two-way binding to read it.</remarks>
    public string? SelectedKey
    {
        get => (string?)GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    /// <summary>Gets or sets the command invoked with the segment key when the user selects a segment.</summary>
    public ICommand? SelectionChangedCommand
    {
        get => (ICommand?)GetValue(SelectionChangedCommandProperty);
        set => SetValue(SelectionChangedCommandProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Checks whether a segment is the selected one.</summary>
    /// <param name="item">The item of the segment.</param>
    /// <param name="selectedKey">The selected key.</param>
    /// <returns>True if the item has the selected key; otherwise, false.</returns>
    internal static bool IsSelected(object? item, string? selectedKey) =>
        selectedKey is not null && string.Equals((item as SegmentItem)?.Key, selectedKey, StringComparison.Ordinal);

    /// <inheritdoc />
    protected override bool IsItemItsOwnContainerOverride(object item) => item is RadioButton;

    /// <inheritdoc />
    protected override DependencyObject GetContainerForItemOverride()
    {
        var container = new RadioButton();
        container.Checked += OnSegmentChecked;
        return container;
    }

    /// <summary>Shows an item in its segment.</summary>
    /// <param name="element">The segment.</param>
    /// <param name="item">The item.</param>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        if (element is not RadioButton segment || item is not SegmentItem segmentItem)
        {
            return;
        }

        segment.Tag = segmentItem;
        segment.IsEnabled = segmentItem.IsEnabled;
        segment.CommandParameter = segmentItem.Key;
        segment.Command = SelectionChangedCommand;
        if (ItemTemplate is null && ItemTemplateSelector is null)
        {
            segment.Content = segmentItem.Text;
        }

        Check(segment, IsSelected(segmentItem, SelectedKey));
    }

    /// <summary>Releases a segment.</summary>
    /// <param name="element">The segment.</param>
    /// <param name="item">The item.</param>
    protected override void ClearContainerForItemOverride(DependencyObject element, object item)
    {
        base.ClearContainerForItemOverride(element, item);
        if (element is not RadioButton segment || item is not SegmentItem)
        {
            return;
        }

        segment.Command = null;
        segment.Tag = null;
        Check(segment, false);
    }

    /// <summary>Copies the shared state's selection and items into the control.</summary>
    /// <param name="d">The control whose shared state changed.</param>
    /// <param name="e">The property change data. A null state leaves the existing items and selection unchanged.</param>
    private static void OnSelectionStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is not SegmentedSelectionState state)
        {
            return;
        }

        var control = (SegmentedControl)d;
        control.SelectedKey = state.SelectedKey;
        control.ItemsSource = state.Items;
    }

    /// <summary>Selects the key of a segment that the user checks.</summary>
    /// <param name="sender">The segment.</param>
    /// <param name="e">Not used.</param>
    private void OnSegmentChecked(object sender, RoutedEventArgs e)
    {
        if (_isUpdating || sender is not RadioButton { Tag: SegmentItem item })
        {
            return;
        }

        SelectedKey = item.Key;
    }

    /// <summary>Checks or clears a segment without a change of the selected key.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="isChecked">Whether the segment is selected.</param>
    private void Check(RadioButton segment, bool isChecked)
    {
        _isUpdating = true;
        segment.IsChecked = isChecked;
        _isUpdating = false;
    }

    /// <summary>Checks the segment with the selected key.</summary>
    private void UpdateSelection()
    {
        for (var index = 0; index < Items.Count; index++)
        {
            if (ContainerFromIndex(index) is not RadioButton segment)
            {
                continue;
            }

            Check(segment, IsSelected(segment.Tag, SelectedKey));
        }
    }

    /// <summary>Gives every segment the new command.</summary>
    private void UpdateCommand()
    {
        for (var index = 0; index < Items.Count; index++)
        {
            if (ContainerFromIndex(index) is not RadioButton { Tag: SegmentItem } segment)
            {
                continue;
            }

            segment.Command = SelectionChangedCommand;
        }
    }
}
