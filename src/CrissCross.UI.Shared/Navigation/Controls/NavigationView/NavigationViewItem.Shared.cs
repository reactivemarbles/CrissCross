// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides the shared navigation behavior.</summary>
public partial class NavigationViewItem
{
    /// <summary>Property for <see cref="MenuItemsSource"/>.</summary>
    public static readonly DependencyProperty MenuItemsSourceProperty = DependencyProperty.Register(
        nameof(MenuItemsSource),
        typeof(object),
        typeof(NavigationViewItem),
        new(null, OnMenuItemsSourceChanged));

    /// <summary>Property for <see cref="TargetPageTag"/>.</summary>
    public static readonly DependencyProperty TargetPageTagProperty = DependencyProperty.Register(
        nameof(TargetPageTag),
        typeof(string),
        typeof(NavigationViewItem),
        new(string.Empty));

    /// <summary>Property for <see cref="TargetPageType"/>.</summary>
    public static readonly DependencyProperty TargetPageTypeProperty = DependencyProperty.Register(
        nameof(TargetPageType),
        typeof(Type),
        typeof(NavigationViewItem),
        new(null));

    /// <summary>Target ViewModel type (ViewModel-first navigation).</summary>
    public static readonly DependencyProperty TargetViewModelTypeProperty = DependencyProperty.Register(
        nameof(TargetViewModelType),
        typeof(Type),
        typeof(NavigationViewItem),
        new(null));

    /// <summary>Target host name for ViewModel-first navigation.</summary>
    public static readonly DependencyProperty TargetHostNameProperty = DependencyProperty.Register(
        nameof(TargetHostName),
        typeof(string),
        typeof(NavigationViewItem),
        new(string.Empty));

    /// <summary>Gets the menu items.</summary>
    public IList MenuItems => (ObservableCollection<object>)GetValue(MenuItemsProperty);

    /// <summary>Gets or sets a source for menu items.</summary>
    [Bindable(true)]
    public object? MenuItemsSource
    {
        get => GetValue(MenuItemsSourceProperty);
        set
        {
            if (value is null)
            {
                ClearValue(MenuItemsSourceProperty);
            }
            else
            {
                SetValue(MenuItemsSourceProperty, value);
            }
        }
    }

    /// <summary>Gets a value indicating whether this item has menu items.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool HasMenuItems => (bool)GetValue(HasMenuItemsProperty);

    /// <summary>Gets or sets a value indicating whether this item is active.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether this item is expanded.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the parent pane is open.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool IsPaneOpen
    {
        get => (bool)GetValue(IsPaneOpenProperty);
        set => SetValue(IsPaneOpenProperty, value);
    }

    /// <summary>Gets or sets the icon.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the target page tag.</summary>
    public string TargetPageTag
    {
        get => (string)GetValue(TargetPageTagProperty);
        set => SetValue(TargetPageTagProperty, value);
    }

    /// <summary>Gets or sets the target page type.</summary>
    public Type? TargetPageType
    {
        get => (Type)GetValue(TargetPageTypeProperty);
        set => SetValue(TargetPageTypeProperty, value);
    }

    /// <summary>Gets or sets the target ViewModel type (ViewModel-first navigation).</summary>
    public Type? TargetViewModelType
    {
        get => (Type?)GetValue(TargetViewModelTypeProperty);
        set => SetValue(TargetViewModelTypeProperty, value);
    }

    /// <summary>Gets or sets the target host name for ViewModel-first navigation. Empty uses default host.</summary>
    public string? TargetHostName
    {
        get => (string?)GetValue(TargetHostNameProperty);
        set => SetValue(TargetHostNameProperty, value);
    }

    /// <summary>Gets or sets the parent navigation view item.</summary>
    public INavigationViewItem? NavigationViewItemParent { get; set; }

    /// <summary>Gets or sets a value indicating whether this item is a menu element.</summary>
    public bool IsMenuElement { get; set; }

    /// <summary>Gets the identifier assigned when the item was created.</summary>
    public string Id { get; }

    /// <summary>Gets or sets an info badge.</summary>
    public InfoBadge? InfoBadge
    {
        get => (InfoBadge?)GetValue(InfoBadgeProperty);
        set => SetValue(InfoBadgeProperty, value);
    }

    /// <summary>Gets or sets the navigation cache mode.</summary>
    public NavigationCacheMode NavigationCacheMode
    {
        get => (NavigationCacheMode)GetValue(NavigationCacheModeProperty);
        set => SetValue(NavigationCacheModeProperty, value);
    }

    /// <summary>Activates this item.</summary>
    /// <param name="navigationView">The navigation view.</param>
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

        NavigationViewItemParent?.IsExpanded =
            navigationView.IsPaneOpen && navigationView.PaneDisplayMode != NavigationViewPaneDisplayMode.Top;

        if (
            Icon is not SymbolIcon symbolIcon
            || navigationView.PaneDisplayMode != NavigationViewPaneDisplayMode.LeftFluent)
        {
            return;
        }

        symbolIcon.Filled = true;
    }

    /// <summary>Deactivates this item.</summary>
    /// <param name="navigationView">The navigation view.</param>
    public virtual void Deactivate(INavigationView navigationView)
    {
        if (navigationView is null)
        {
            return;
        }

        IsActive = false;
        NavigationViewItemParent?.Deactivate(navigationView);

        if (!navigationView.IsPaneOpen && HasMenuItems)
        {
            IsExpanded = false;
        }

        if (
            Icon is not SymbolIcon symbolIcon
            || navigationView.PaneDisplayMode != NavigationViewPaneDisplayMode.LeftFluent)
        {
            return;
        }

        symbolIcon.Filled = false;
    }

    /// <summary>Updates active child expansion after the chevron is clicked.</summary>
    /// <param name="navigationView">The navigation view.</param>
    private void UpdateActiveChildExpansion(INavigationView navigationView)
    {
        foreach (var menuItem in MenuItems)
        {
            if (menuItem is not INavigationViewItem { IsActive: true })
            {
                continue;
            }

            if (IsExpanded)
            {
                Deactivate(navigationView);
            }
            else
            {
                Activate(navigationView);
            }

            return;
        }
    }
}
