// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Represents the container for an item in a NavigationView control.
/// When needed, it can be used as a normal button with a Click action.
/// </summary>
[System.Diagnostics.DebuggerDisplay("NavigationViewItem: {Id}")]
public class NavigationViewItem : global::Avalonia.Controls.Button, INavigationViewItem
{
    /// <summary>Property for <see cref="MenuItems"/>.</summary>
    public static readonly DirectProperty<NavigationViewItem, IList> MenuItemsProperty =
        AvaloniaProperty.RegisterDirect<NavigationViewItem, IList>(nameof(MenuItems), static o => o.MenuItems);

    /// <summary>Property for <see cref="MenuItemsSource"/>.</summary>
    public static readonly StyledProperty<object?> MenuItemsSourceProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        object?
    >(nameof(MenuItemsSource));

    /// <summary>Property for <see cref="HasMenuItems"/>.</summary>
    public static readonly DirectProperty<NavigationViewItem, bool> HasMenuItemsProperty =
        AvaloniaProperty.RegisterDirect<NavigationViewItem, bool>(nameof(HasMenuItems), static o => o.HasMenuItems);

    /// <summary>Property for <see cref="IsActive"/>.</summary>
    public static readonly StyledProperty<bool> IsActiveProperty = AvaloniaProperty.Register<NavigationViewItem, bool>(
        nameof(IsActive),
        false);

    /// <summary>Property for <see cref="IsPaneOpen"/>.</summary>
    public static readonly StyledProperty<bool> IsPaneOpenProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        bool
    >(nameof(IsPaneOpen), false);

    /// <summary>Property for <see cref="IsExpanded"/>.</summary>
    public static readonly StyledProperty<bool> IsExpandedProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        bool
    >(nameof(IsExpanded), false);

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<IconElement?> IconProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        IconElement?
    >(nameof(Icon));

    /// <summary>Property for <see cref="TargetPageTag"/>.</summary>
    public static readonly StyledProperty<string> TargetPageTagProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        string
    >(nameof(TargetPageTag), string.Empty);

    /// <summary>Property for <see cref="TargetPageType"/>.</summary>
    public static readonly StyledProperty<Type?> TargetPageTypeProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        Type?
    >(nameof(TargetPageType));

    /// <summary>Property for <see cref="TargetViewModelType"/>.</summary>
    public static readonly StyledProperty<Type?> TargetViewModelTypeProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        Type?
    >(nameof(TargetViewModelType));

    /// <summary>Property for <see cref="TargetHostName"/>.</summary>
    public static readonly StyledProperty<string?> TargetHostNameProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        string?
    >(nameof(TargetHostName));

    /// <summary>Property for <see cref="InfoBadge"/>.</summary>
    public static readonly StyledProperty<InfoBadge?> InfoBadgeProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        InfoBadge?
    >(nameof(InfoBadge));

    /// <summary>Property for <see cref="NavigationCacheMode"/>.</summary>
    public static readonly StyledProperty<NavigationCacheMode> NavigationCacheModeProperty = AvaloniaProperty.Register<
        NavigationViewItem,
        NavigationCacheMode
    >(nameof(NavigationCacheMode), NavigationCacheMode.Disabled);

    /// <summary>The child menu items of this item.</summary>
    private readonly ObservableCollection<object> _menuItems = [];

    /// <summary>Initializes static members of the <see cref="NavigationViewItem"/> class.</summary>
    static NavigationViewItem() => _ = MenuItemsSourceProperty.Changed.AddClassHandler<NavigationViewItem>(
            static (x, e) => x.OnMenuItemsSourceChanged(e));

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class. The item gets a new unique <see cref="Id"/>.</summary>
    public NavigationViewItem()
    {
        Id = Guid.NewGuid().ToString("n");
        _menuItems.CollectionChanged += OnMenuItemsCollectionChanged;
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="targetPageType">The type of the page that the item navigates to.</param>
    public NavigationViewItem(Type targetPageType)
        : this() => TargetPageType = targetPageType;

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">The text shown as the content of the item.</param>
    /// <param name="targetPageType">The type of the page that the item navigates to.</param>
    public NavigationViewItem(string name, Type targetPageType)
        : this(targetPageType) => Content = name;

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">The text shown as the content of the item.</param>
    /// <param name="targetPageType">The type of the page that the item navigates to.</param>
    /// <param name="targetPageFactory">The function that creates the page. It is safe for ahead-of-time (AOT) compilation.</param>
    public NavigationViewItem(string name, Type targetPageType, Func<object?> targetPageFactory)
        : this(name, targetPageType) => TargetPageFactory = targetPageFactory;

    /// <inheritdoc/>
    event EventHandler<RoutedEventArgs>? INavigationViewItem.Click
    {
        add => Click += value;
        remove => Click -= value;
    }

    /// <inheritdoc/>
    public string Id { get; }

    /// <inheritdoc/>
    public IList MenuItems => _menuItems;

    /// <inheritdoc/>
    public object? MenuItemsSource
    {
        get => GetValue(MenuItemsSourceProperty);
        set => SetValue(MenuItemsSourceProperty, value);
    }

    /// <inheritdoc/>
    public bool HasMenuItems
    {
        get => field;
        private set => SetAndRaise(HasMenuItemsProperty, ref field, value);
    }

    /// <inheritdoc/>
    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the parent pane is open.</summary>
    public bool IsPaneOpen
    {
        get => GetValue(IsPaneOpenProperty);
        set => SetValue(IsPaneOpenProperty, value);
    }

    /// <inheritdoc/>
    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <inheritdoc/>
    public IconElement? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <inheritdoc/>
    public string TargetPageTag
    {
        get => GetValue(TargetPageTagProperty);
        set => SetValue(TargetPageTagProperty, value);
    }

    /// <inheritdoc/>
    public Type? TargetPageType
    {
        get => GetValue(TargetPageTypeProperty);
        set => SetValue(TargetPageTypeProperty, value);
    }

    /// <inheritdoc/>
    public Func<object?>? TargetPageFactory { get; set; }

    /// <inheritdoc/>
    public Type? TargetViewModelType
    {
        get => GetValue(TargetViewModelTypeProperty);
        set => SetValue(TargetViewModelTypeProperty, value);
    }

    /// <inheritdoc/>
    public string? TargetHostName
    {
        get => GetValue(TargetHostNameProperty);
        set => SetValue(TargetHostNameProperty, value);
    }

    /// <inheritdoc/>
    public InfoBadge? InfoBadge
    {
        get => GetValue(InfoBadgeProperty);
        set => SetValue(InfoBadgeProperty, value);
    }

    /// <inheritdoc/>
    public NavigationCacheMode NavigationCacheMode
    {
        get => GetValue(NavigationCacheModeProperty);
        set => SetValue(NavigationCacheModeProperty, value);
    }

    /// <inheritdoc/>
    public new IControlTemplate? Template
    {
        get => base.Template;
        set => base.Template = value;
    }

    /// <inheritdoc/>
    public INavigationViewItem? NavigationViewItemParent { get; set; }

    /// <inheritdoc/>
    public bool IsMenuElement { get; set; }

    /// <inheritdoc/>
    public virtual void Activate(INavigationView navigationView)
    {
        if (navigationView is null)
        {
            return;
        }

        IsActive = true;

        if (!navigationView.IsPaneOpen && NavigationViewItemParent is not null)
        {
            NavigationViewItemParent.Activate(navigationView);
        }

        if (NavigationViewItemParent is null)
        {
            return;
        }

        NavigationViewItemParent.IsExpanded =
            navigationView.IsPaneOpen && navigationView.PaneDisplayMode != NavigationViewPaneDisplayMode.Top;
    }

    /// <inheritdoc/>
    public virtual void Deactivate(INavigationView navigationView)
    {
        if (navigationView is null)
        {
            return;
        }

        IsActive = false;
        NavigationViewItemParent?.Deactivate(navigationView);

        if (navigationView.IsPaneOpen || !HasMenuItems)
        {
            return;
        }

        IsExpanded = false;
    }

    /// <summary>Replaces the child menu items with the content of the new menu items source.</summary>
    /// <param name="e">The property change data. A string or a single object becomes one child item.</param>
    private void OnMenuItemsSourceChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _menuItems.Clear();

        if (e.NewValue is IEnumerable newItemsSource and not string)
        {
            foreach (var item in newItemsSource)
            {
                _menuItems.Add(item);
            }
        }
        else if (e.NewValue is not null)
        {
            _menuItems.Add(e.NewValue);
        }
    }

    /// <summary>Updates <see cref="HasMenuItems"/> and sets this item as the parent of each child item.</summary>
    /// <param name="sender">The collection that changed.</param>
    /// <param name="e">The collection change data.</param>
    private void OnMenuItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        HasMenuItems = _menuItems.Count > 0;

        foreach (var menuItem in _menuItems)
        {
            if (menuItem is INavigationViewItem item)
            {
                item.NavigationViewItemParent = this;
            }
        }
    }
}
