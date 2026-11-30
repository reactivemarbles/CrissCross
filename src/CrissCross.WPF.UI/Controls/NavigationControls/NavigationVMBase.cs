// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides shared item, expansion, and filtering properties for WPF navigation controls.</summary>
/// <seealso cref="System.Windows.Controls.Control" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class NavigationVMBase : System.Windows.Controls.Control
{
    /// <summary>The items source property.</summary>
    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource),
        typeof(IEnumerable<NavigationModel>),
        typeof(NavigationVMBase),
        new(null, ItemsSourceChanged));

    /// <summary>The is expanded property.</summary>
    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded),
        typeof(bool),
        typeof(NavigationVMBase),
        new(true));

    /// <summary>The filter property.</summary>
    public static readonly DependencyProperty FilterProperty = DependencyProperty.Register(
        nameof(Filter),
        typeof(string),
        typeof(NavigationVMBase),
        new(string.Empty, FilterChanged));

    /// <summary>Gets or sets the items shown by the navigation control.</summary>
    /// <value>The items to display. Assigning a new source applies any nonempty filter.</value>
    [Bindable(true)]
    [Category("Content")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<NavigationModel> ItemsSource
    {
        get => (IEnumerable<NavigationModel>)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the navigation control is expanded.</summary>
    /// <value>True for the expanded state. The default is true.</value>
    [Bindable(true)]
    [Category("Control")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>Gets or sets text used to filter navigation item names.</summary>
    /// <value>A case-sensitive substring. An empty string shows every item. Null leaves visibility unchanged.</value>
    [Bindable(true)]
    [Category("Control")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Filter
    {
        get => (string?)GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Applies the new text filter to the existing items while keeping unnamed items visible.</summary>
    /// <param name="d">The navigation control whose filter changed.</param>
    /// <param name="e">The change data. Values other than strings leave the items unchanged.</param>
    private static void FilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationVMBase navigation || navigation.ItemsSource is null || e.NewValue is not string filter)
        {
            return;
        }

        // Get items from the ItemsSource that have a Name that contains text from the filter.
        // Reset visibility.
        foreach (var item in navigation.ItemsSource)
        {
            item.Visibility = !string.IsNullOrEmpty(item.Name) && !item.Name.Contains(filter)
                ? Visibility.Collapsed
                : Visibility.Visible;
        }
    }

    /// <summary>Applies the existing nonempty filter to the newly assigned items.</summary>
    /// <param name="d">The navigation control that received a new item source.</param>
    /// <param name="e">The change data that identifies the new source.</param>
    private static void ItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationVMBase navigation || e.NewValue is not IEnumerable<NavigationModel>)
        {
            return;
        }

        if (string.IsNullOrEmpty(navigation.Filter))
        {
            return;
        }

        // Get items from the ItemsSource that have a Name that contains text from the filter.
        // Reset visibility.
        foreach (var item in navigation.ItemsSource)
        {
            item.Visibility = !string.IsNullOrEmpty(item.Name) && !item.Name.Contains(navigation.Filter)
                ? Visibility.Collapsed
                : Visibility.Visible;
        }
    }
}
