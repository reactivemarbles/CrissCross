// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// Represents the container for an item in a NavigationView control.
/// When needed, it can be used as a normal button with a <see
/// cref="Microsoft.UI.Xaml.Controls.Primitives.ButtonBase.Click"/> action.
/// </summary>
[DebuggerDisplay("NavigationViewItem: {Content}")]
[TemplatePart(Name = TemplateElementMainBorder, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Normal)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.PointerOver)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Pressed)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Active)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.ActivePointerOver)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.ActivePressed)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Disabled)]
[TemplateVisualState(GroupName = "SelectionStates", Name = NavigationViewItemStates.Unselected)]
[TemplateVisualState(GroupName = "SelectionStates", Name = NavigationViewItemStates.Selected)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.IconAndContent)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.IconOnly)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.NoIcon)]
public partial class NavigationViewItem
    : Microsoft.UI.Xaml.Controls.Primitives.ButtonBase,
        INavigationViewItem,
        IIconControl,
        IDisposable
{
    /// <summary>Identifies the <see cref="MenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty MenuItemsProperty = DependencyProperty.Register(
        nameof(MenuItems),
        typeof(object),
        typeof(NavigationViewItem),
        new(null));

    /// <summary>Property for <see cref="MenuItemsSource"/>.</summary>
    public static readonly DependencyProperty MenuItemsSourceProperty = DependencyProperty.Register(
        nameof(MenuItemsSource),
        typeof(object),
        typeof(NavigationViewItem),
        new(null, OnMenuItemsSourceChanged));

    /// <summary>Identifies the <see cref="HasMenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty HasMenuItemsProperty = DependencyProperty.Register(
        nameof(HasMenuItems),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="IsActive"/>.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="IsPaneOpen"/>.</summary>
    public static readonly DependencyProperty IsPaneOpenProperty = DependencyProperty.Register(
        nameof(IsPaneOpen),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="IsExpanded"/>.</summary>
    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(NavigationViewItem),
        new(null, OnIconChanged));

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

    /// <summary>Property for <see cref="InfoBadge"/>.</summary>
    public static readonly DependencyProperty InfoBadgeProperty = DependencyProperty.Register(
        nameof(InfoBadge),
        typeof(InfoBadge),
        typeof(NavigationViewItem),
        new(null, OnStatePropertyChanged));

    /// <summary>Property for <see cref="NavigationCacheMode"/>.</summary>
    public static readonly DependencyProperty NavigationCacheModeProperty = DependencyProperty.Register(
        nameof(NavigationCacheMode),
        typeof(NavigationCacheMode),
        typeof(NavigationViewItem),
        new(NavigationCacheMode.Disabled));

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

    /// <summary>The template element chevron grid.</summary>
    private const string TemplateElementChevronGrid = "PART_ChevronGrid";

    /// <summary>The name of the element that shows the item without its child menu.</summary>
    private const string TemplateElementMainBorder = "MainBorder";

    /// <summary>The name of the element that shows the icon.</summary>
    private const string TemplateElementIconPresenter = "IconContentPresenter";

    /// <summary>The names of the elements that show the icon, the label, the badge and the child menu.</summary>
    private static readonly string[] contentPartNames =
    [
        TemplateElementIconPresenter,
        "ElementContentPresenter",
        "PART_InfoBadge",
        "MenuItemsPresenter",
        "SubMenuItemsPresenter",
    ];

    /// <summary>The parts of the current template that show elements of the application.</summary>
    private readonly TemplateContent _templateContent = new();

    /// <summary>The element that shows the item without its child menu.</summary>
    private Microsoft.UI.Xaml.Controls.Border? _mainBorder;

    /// <summary>The popup with the child menu, in the templates that use one.</summary>
    private Microsoft.UI.Xaml.Controls.Primitives.Popup? _subMenuPopup;

    /// <summary>The element that shows the icon.</summary>
    private ContentPresenter? _iconPresenter;

    /// <summary>The icon whose size comes from the template.</summary>
    private Microsoft.UI.Xaml.Controls.FontIcon? _sizedIcon;

    /// <summary>True while the pointer is over the item itself and not over its child menu.</summary>
    private bool _isPointerOver;

    /// <summary>Prevents repeated disposal of the item's subscriptions.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    public NavigationViewItem()
    {
        DefaultStyleKey = typeof(NavigationViewItem);
        Id = Guid.NewGuid().ToString("n");
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);

        var menuItems = new ObservableCollection<object>();
        menuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        SetValue(MenuItemsProperty, menuItems);

        Click += static (sender, _) => ((NavigationViewItem)sender).OnClick();
        Loaded += static (sender, _) => ((NavigationViewItem)sender).EnsureTargetPageTag();
        IsEnabledChanged += static (sender, _) => ((NavigationViewItem)sender).UpdateVisualStates(true);
        _ = RegisterPropertyChangedCallback(IsPressedProperty, static (sender, _) => ((NavigationViewItem)sender).UpdateVisualStates(true));
        _ = RegisterPropertyChangedCallback(ContentProperty, static (sender, _) => ((NavigationViewItem)sender).UpdateVisualStates(false));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="targetPageType">Target page type.</param>
    public NavigationViewItem(Type targetPageType)
        : this() => SetValue(TargetPageTypeProperty, targetPageType);

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="targetPageType">Target page type.</param>
    public NavigationViewItem(string name, Type targetPageType)
        : this(targetPageType) => SetValue(ContentProperty, name);

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="icon">Symbol icon.</param>
    /// <param name="targetPageType">Target page type.</param>
    public NavigationViewItem(string name, SymbolRegular icon, Type targetPageType)
        : this(targetPageType)
    {
        SetValue(ContentProperty, name);
        SetValue(IconProperty, new SymbolIcon { Symbol = icon });
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="icon">Symbol icon.</param>
    /// <param name="targetPageType">Target page type.</param>
    /// <param name="menuItems">Child menu items.</param>
    public NavigationViewItem(string name, SymbolRegular icon, Type targetPageType, IList menuItems)
        : this(name, icon, targetPageType)
    {
        ArgumentExceptionHelper.ThrowIfNull(menuItems);
        foreach (var menuItem in menuItems)
        {
            _ = MenuItems.Add(menuItem);
        }
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">The label to display in the menu.</param>
    /// <param name="targetPageTag">The key used to open the destination by name.</param>
    /// <param name="targetPageType">The page type to create for the destination.</param>
    internal NavigationViewItem(string name, string targetPageTag, Type targetPageType)
        : this(name, targetPageType) => TargetPageTag = targetPageTag;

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

    /// <summary>Gets a value indicating whether a click opens a page or a view model.</summary>
    internal bool HasDestination => TargetPageType is not null || TargetViewModelType is not null;

    /// <summary>Gets or sets the view that shows this item.</summary>
    internal NavigationView? ParentView { get; set; }

    /// <summary>Gets or sets the chevron grid element from template.</summary>
    protected Microsoft.UI.Xaml.Controls.Grid? ChevronGrid { get; set; }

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

    /// <summary>Releases the links to the view and to the parent item.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Takes the icon, the label, the badge and the child menu out of a template that will be replaced.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ReleaseTemplate() => _templateContent.Release();

    /// <summary>Gives an item without a tag the default tag of its content.</summary>
    internal void EnsureTargetPageTag()
    {
        if (!string.IsNullOrWhiteSpace(TargetPageTag) || Content is null)
        {
            return;
        }

        TargetPageTag = NavigationViewItemStates.GetDefaultTag(Content);
    }

    /// <summary>Finds the parts of a new template and shows the current state in it.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _templateContent.Release();
        foreach (var name in contentPartNames)
        {
            _templateContent.Track(GetTemplateChild(name));
        }

        ChevronGrid = GetTemplateChild(TemplateElementChevronGrid) as Microsoft.UI.Xaml.Controls.Grid;

        if (_mainBorder is not null)
        {
            _mainBorder.PointerEntered -= OnMainBorderPointerEntered;
            _mainBorder.PointerExited -= OnMainBorderPointerExited;
        }

        AttachSubMenuPopup(GetTemplateChild("SubMenuPopup") as Microsoft.UI.Xaml.Controls.Primitives.Popup);

        _isPointerOver = false;
        _mainBorder = GetTemplateChild(TemplateElementMainBorder) as Microsoft.UI.Xaml.Controls.Border;
        if (_mainBorder is not null)
        {
            _mainBorder.PointerEntered += OnMainBorderPointerEntered;
            _mainBorder.PointerExited += OnMainBorderPointerExited;
        }

        _iconPresenter = GetTemplateChild(TemplateElementIconPresenter) as ContentPresenter;
        UpdateIconSize();
        UpdateVisualStates(false);
    }

    /// <summary>Releases the links to the view and to the parent item.</summary>
    /// <param name="disposing">True to release managed resources; otherwise, false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0 || !disposing)
        {
            return;
        }

        NavigationViewItemParent = null;
        ParentView = null;
    }

    /// <summary>Expands or collapses the child menu and asks the view to open the destination.</summary>
    protected virtual void OnClick()
    {
        if (NavigationView.GetNavigationParent(this) is not { } navigationView)
        {
            return;
        }

        if (HasMenuItems && navigationView.IsPaneOpen)
        {
            IsExpanded = !IsExpanded;
        }

        navigationView.OnNavigationViewItemClick(this);
    }

    /// <summary>Expands or collapses the child menu when the arrow is pressed.</summary>
    /// <param name="e">The pointer data.</param>
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        var point = e.GetCurrentPoint(this);

        // The child menu is part of this control, so a press between its items must not press this item.
        if (_mainBorder is not null && point.Position.Y > _mainBorder.ActualHeight)
        {
            return;
        }

        if (!HasMenuItems
            || !point.Properties.IsLeftButtonPressed
            || ChevronGrid is null
            || NavigationView.GetNavigationParent(this) is not { IsPaneOpen: true, PaneDisplayMode: NavigationViewPaneDisplayMode.Left } navigationView
            || point.Position.X <= ActualWidth - ChevronGrid.ActualWidth)
        {
            base.OnPointerPressed(e);
            return;
        }

        IsExpanded = !IsExpanded;
        UpdateActiveChildExpansion(navigationView);
        e.Handled = true;
    }

    /// <summary>Replaces the child menu entries with the new source.</summary>
    /// <param name="d">The item whose child menu source changed.</param>
    /// <param name="e">The property change. The new source can be a collection, a single item or null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnMenuItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        NavigationView.ReplaceItems(((NavigationViewItem)d).MenuItems, e.NewValue);

    /// <summary>Shows the state that a property describes.</summary>
    /// <param name="d">The item whose property changed.</param>
    /// <param name="e">The property change. The item reads its current values.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnStatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((NavigationViewItem)d).UpdateVisualStates(true);

    /// <summary>Accepts an icon source element and shows or hides the icon.</summary>
    /// <param name="d">The item whose icon changed.</param>
    /// <param name="e">The new icon.</param>
    private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (IconValue.TryUnwrap(d, IconProperty, e.NewValue))
        {
            return;
        }

        var item = (NavigationViewItem)d;
        item.UpdateIconSize();
        item.UpdateVisualStates(false);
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

    /// <summary>Updates the child-menu flag and links the children to this item and its view.</summary>
    /// <param name="sender">The changed child-menu collection.</param>
    /// <param name="e">The change notification. The handler reads the current collection.</param>
    private void OnMenuItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        SetValue(HasMenuItemsProperty, MenuItems.Count > 0);

        foreach (var candidate in MenuItems)
        {
            if (candidate is INavigationViewItem item)
            {
                item.NavigationViewItemParent = this;
            }
        }

        NavigationView.GetNavigationParent(this)?.OnMenuChanged(e);
    }

    /// <summary>Follows the popup of a new template.</summary>
    /// <param name="popup">The popup, or null if the template has none.</param>
    private void AttachSubMenuPopup(Microsoft.UI.Xaml.Controls.Primitives.Popup? popup)
    {
        if (_subMenuPopup is not null)
        {
            _subMenuPopup.Loaded -= OnSubMenuPopupLoaded;
            _subMenuPopup.Closed -= OnSubMenuPopupClosed;
            _subMenuPopup.IsOpen = false;
        }

        _subMenuPopup = popup;
        if (popup is null)
        {
            return;
        }

        popup.Loaded += OnSubMenuPopupLoaded;
        popup.Closed += OnSubMenuPopupClosed;
    }

    /// <summary>Opens or closes the popup with the child menu.</summary>
    /// <remarks>WinUI ends the process if a popup opens while its template is being applied, so the popup waits until it is loaded.</remarks>
    private void UpdateSubMenuPopup()
    {
        if (_subMenuPopup is not { IsLoaded: true } popup)
        {
            return;
        }

        popup.IsOpen = IsExpanded;
    }

    /// <summary>Opens the popup if the item was expanded before the popup was ready.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSubMenuPopupLoaded(object sender, RoutedEventArgs e) => UpdateSubMenuPopup();

    /// <summary>Collapses the item when a click outside closes the popup.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data.</param>
    /// <remarks>The item stays expanded if it opened the popup again before the event arrived, or if the popup closed because the item got a new template.</remarks>
    private void OnSubMenuPopupClosed(object? sender, object e)
    {
        if (_subMenuPopup is not { IsOpen: false, IsLoaded: true })
        {
            return;
        }

        IsExpanded = false;
    }

    /// <summary>Draws the icon in the size that the template chose.</summary>
    private void UpdateIconSize()
    {
        if (_iconPresenter is not { } presenter)
        {
            return;
        }

        IconValue.ApplySize(Icon, ref _sizedIcon, presenter.FontSize);
    }

    /// <summary>Tracks the pointer over the element that shows this item.</summary>
    /// <param name="isPointerOver">True if the pointer is over the element.</param>
    private void SetPointerOver(bool isPointerOver)
    {
        _isPointerOver = isPointerOver;
        UpdateVisualStates(true);
    }

    /// <summary>Handles the pointer entering the item.</summary>
    /// <param name="sender">The element that shows the item.</param>
    /// <param name="e">The pointer data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMainBorderPointerEntered(object sender, PointerRoutedEventArgs e) => SetPointerOver(true);

    /// <summary>Handles the pointer leaving the item.</summary>
    /// <param name="sender">The element that shows the item.</param>
    /// <param name="e">The pointer data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMainBorderPointerExited(object sender, PointerRoutedEventArgs e) => SetPointerOver(false);

    /// <summary>Moves the template to the states of the current values.</summary>
    /// <param name="useTransitions">True to animate the changes.</param>
    private void UpdateVisualStates(bool useTransitions)
    {
        UpdateSubMenuPopup();
        IconStates.Update(this, Icon, Content);
        GoToState(NavigationViewItemStates.GetCommonState(IsEnabled, IsActive, _isPointerOver, IsPressed), useTransitions);
        GoToState(IsActive ? NavigationViewItemStates.Selected : NavigationViewItemStates.Unselected, useTransitions);
        GoToState(NavigationViewItemStates.GetInfoBadgeState(InfoBadge is not null, IsPaneOpen), useTransitions);
        GoToState(HasMenuItems ? NavigationViewItemStates.HasMenuItems : NavigationViewItemStates.NoMenuItems, useTransitions);
        GoToState(IsExpanded ? NavigationViewItemStates.Expanded : NavigationViewItemStates.Collapsed, useTransitions);
    }

    /// <summary>Moves the template to one state, if the template has it.</summary>
    /// <param name="state">The state name.</param>
    /// <param name="useTransitions">True to animate the change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void GoToState(string state, bool useTransitions) =>
        _ = VisualStateManager.GoToState(this, state, useTransitions);
}
