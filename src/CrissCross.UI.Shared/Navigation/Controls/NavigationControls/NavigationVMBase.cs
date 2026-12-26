// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

#if CRISSCROSS_WINUI
/// <summary>Provides shared item, expansion, and filtering properties for navigation controls.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.Control" />
[DebuggerDisplay("NavigationVMBase: {ItemsSource}")]
public partial class NavigationVMBase : Microsoft.UI.Xaml.Controls.Control
#else
/// <summary>Provides shared item, expansion, and filtering properties for navigation controls.</summary>
/// <seealso cref="System.Windows.Controls.Control" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class NavigationVMBase : System.Windows.Controls.Control
#endif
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
#if CRISSCROSS_WINUI
    public IEnumerable<NavigationModel>? ItemsSource
    {
        get => (IEnumerable<NavigationModel>?)GetValue(ItemsSourceProperty);
#else
    public IEnumerable<NavigationModel> ItemsSource
    {
        get => (IEnumerable<NavigationModel>)GetValue(ItemsSourceProperty);
#endif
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

#if !CRISSCROSS_WINUI
    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
#endif

    /// <summary>Checks whether the filter keeps an item visible.</summary>
    /// <param name="name">The item name. An item without a name always matches.</param>
    /// <param name="filter">The filter text.</param>
    /// <returns>True if the item has no name or its name contains the text.</returns>
    internal static bool IsMatch(string? name, string filter) =>
        name is null || name.Length == 0 || NavigationStringHelper.ContainsOrdinal(name, filter);

    /// <summary>Applies the new text filter to the existing items while keeping unnamed items visible.</summary>
    /// <param name="d">The navigation control whose filter changed.</param>
    /// <param name="e">The change data. Values other than strings leave the items unchanged.</param>
    private static void FilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationVMBase { ItemsSource: { } items } || e.NewValue is not string filter)
        {
            return;
        }

        ApplyFilter(items, filter);
    }

    /// <summary>Applies the existing nonempty filter to the newly assigned items.</summary>
    /// <param name="d">The navigation control that received a new item source.</param>
    /// <param name="e">The change data that identifies the new source.</param>
    private static void ItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not NavigationVMBase { Filter: { Length: > 0 } filter } || e.NewValue is not IEnumerable<NavigationModel> items)
        {
            return;
        }

        ApplyFilter(items, filter);
    }

    /// <summary>Shows the items that match a filter and collapses the others.</summary>
    /// <param name="items">The items.</param>
    /// <param name="filter">The filter text.</param>
    private static void ApplyFilter(IEnumerable<NavigationModel> items, string filter)
    {
        foreach (var item in items)
        {
            item.Visibility = IsMatch(item.Name, filter) ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
