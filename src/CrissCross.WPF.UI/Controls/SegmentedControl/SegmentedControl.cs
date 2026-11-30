// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Lets the user choose one option from a row of segments.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class SegmentedControl : ItemsControl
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
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>Property for <see cref="SelectionChangedCommand"/>.</summary>
    public static readonly DependencyProperty SelectionChangedCommandProperty = DependencyProperty.Register(
        nameof(SelectionChangedCommand),
        typeof(ICommand),
        typeof(SegmentedControl),
        new(null));

    /// <summary>Gets or sets the shared segmented selection state.</summary>
    public SegmentedSelectionState? SelectionState
    {
        get => (SegmentedSelectionState?)GetValue(SelectionStateProperty);
        set => SetValue(SelectionStateProperty, value);
    }

    /// <summary>Gets or sets the selected segment key.</summary>
    public string? SelectedKey
    {
        get => (string?)GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    /// <summary>Gets or sets the command invoked when a segment is selected.</summary>
    public ICommand? SelectionChangedCommand
    {
        get => (ICommand?)GetValue(SelectionChangedCommandProperty);
        set => SetValue(SelectionChangedCommandProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Copies the shared state's selection and items into the control.</summary>
    /// <param name="dependencyObject">The control whose shared state changed.</param>
    /// <param name="args">The property change data. A null state leaves the existing items and selection unchanged.</param>
    private static void OnSelectionStateChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs args)
    {
        if (
            dependencyObject is not SegmentedControl segmentedControl
            || args.NewValue is not SegmentedSelectionState state)
        {
            return;
        }

        segmentedControl.SetCurrentValue(SelectedKeyProperty, state.SelectedKey);
        segmentedControl.SetCurrentValue(ItemsSourceProperty, state.Items);
    }
}
