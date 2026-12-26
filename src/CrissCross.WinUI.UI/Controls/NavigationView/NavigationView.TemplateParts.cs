// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Finds and connects the parts of the template.</summary>
[TemplatePart(Name = TemplateElementNavigationViewContentPresenter, Type = typeof(NavigationViewContentPresenter))]
[TemplatePart(Name = TemplateElementMenuItemsItemsControl, Type = typeof(Microsoft.UI.Xaml.Controls.ItemsControl))]
[TemplatePart(Name = TemplateElementFooterMenuItemsItemsControl, Type = typeof(Microsoft.UI.Xaml.Controls.ItemsControl))]
[TemplatePart(Name = TemplateElementBackButton, Type = typeof(Microsoft.UI.Xaml.Controls.Button))]
public partial class NavigationView
{
    /// <summary>Template element represented by the <c>PART_NavigationViewContentPresenter</c> name.</summary>
    private const string TemplateElementNavigationViewContentPresenter = "PART_NavigationViewContentPresenter";

    /// <summary>Template element represented by the <c>PART_MenuItemsItemsControl</c> name.</summary>
    private const string TemplateElementMenuItemsItemsControl = "PART_MenuItemsItemsControl";

    /// <summary>Template element represented by the <c>PART_FooterMenuItemsItemsControl</c> name.</summary>
    private const string TemplateElementFooterMenuItemsItemsControl = "PART_FooterMenuItemsItemsControl";

    /// <summary>Template element represented by the <c>PART_BackButton</c> name.</summary>
    private const string TemplateElementBackButton = "PART_BackButton";

    /// <summary>Template element represented by the <c>PART_ToggleButton</c> name.</summary>
    private const string TemplateElementToggleButton = "PART_ToggleButton";

    /// <summary>Template element represented by the <c>PART_AutoSuggestBoxSymbolButton</c> name.</summary>
    private const string TemplateElementAutoSuggestBoxSymbolButton = "PART_AutoSuggestBoxSymbolButton";

    /// <summary>The names of the elements that show content supplied by the application.</summary>
    private static readonly string[] contentPresenterNames =
    [
        "PaneHeaderPresenter",
        "PaneFooterPresenter",
        "AutoSuggestBoxContentPresenter",
        "HeaderPresenter",
        "ContentOverlayPresenter",
    ];

    /// <summary>The parts of the current template that show elements of the application.</summary>
    private readonly TemplateContent _templateContent = new();

    /// <summary>The pane whose width follows the open state.</summary>
    private FrameworkElement? _paneGrid;

    /// <summary>The page shown before the template was applied or moved from the last template.</summary>
    private object? _pendingContent;

    /// <summary>True if no template has shown the pending page yet.</summary>
    private bool _isPendingContentNew;

    /// <summary>Gets or sets the control responsible for rendering the content.</summary>
    protected NavigationViewContentPresenter NavigationViewContentPresenter { get; set; } = null!;

    /// <summary>Gets or sets the menu item control located in the pane.</summary>
    protected Microsoft.UI.Xaml.Controls.ItemsControl MenuItemsItemsControl { get; set; } = null!;

    /// <summary>Gets or sets the footer menu item control located in the pane.</summary>
    protected Microsoft.UI.Xaml.Controls.ItemsControl FooterMenuItemsItemsControl { get; set; } = null!;

    /// <summary>Gets or sets the control located at the top of the pane with left arrow icon.</summary>
    protected Microsoft.UI.Xaml.Controls.Button? BackButton { get; set; }

    /// <summary>Gets or sets the control located at the top of the pane with hamburger icon.</summary>
    protected Microsoft.UI.Xaml.Controls.Button? ToggleButton { get; set; }

    /// <summary>Gets or sets the control that is visitable if PaneDisplayMode="Left" and in compact state.</summary>
    protected Microsoft.UI.Xaml.Controls.Button? AutoSuggestBoxSymbolButton { get; set; }

    /// <summary>Gets the template child.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="name">The name.</param>
    /// <param name="typeHint">The typed template-child hint.</param>
    /// <returns>An instance of T.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <c>GetTemplateChild(name) is not T dependencyObject</c>.</exception>
    protected T GetTemplateChild<T>(string name, T? typeHint)
        where T : DependencyObject
    {
        _ = typeHint;
        if (GetTemplateChild(name) is not T dependencyObject)
        {
            throw new ArgumentNullException(name);
        }

        return dependencyObject;
    }

    /// <summary>Connects the parts of a new template and shows the menus and the current page in them.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        ReleaseTemplate();

        NavigationViewContentPresenter = GetTemplateChild(
            TemplateElementNavigationViewContentPresenter,
            default(NavigationViewContentPresenter));
        MenuItemsItemsControl = GetTemplateChild(
            TemplateElementMenuItemsItemsControl,
            default(Microsoft.UI.Xaml.Controls.ItemsControl));
        FooterMenuItemsItemsControl = GetTemplateChild(
            TemplateElementFooterMenuItemsItemsControl,
            default(Microsoft.UI.Xaml.Controls.ItemsControl));
        MenuItemsItemsControl.ItemsSource = MenuItems;
        FooterMenuItemsItemsControl.ItemsSource = FooterMenuItems;
        _templateContent.Track(MenuItemsItemsControl);
        _templateContent.Track(FooterMenuItemsItemsControl);
        foreach (var name in contentPresenterNames)
        {
            _templateContent.Track(GetTemplateChild(name));
        }

        AutoSuggestBoxSymbolButton = GetTemplateChild(TemplateElementAutoSuggestBoxSymbolButton) as Microsoft.UI.Xaml.Controls.Button;
        BackButton = GetTemplateChild(TemplateElementBackButton) as Microsoft.UI.Xaml.Controls.Button;
        ToggleButton = GetTemplateChild(TemplateElementToggleButton) as Microsoft.UI.Xaml.Controls.Button;
        if (AutoSuggestBoxSymbolButton is not null)
        {
            AutoSuggestBoxSymbolButton.Click += AutoSuggestBoxSymbolButtonOnClick;
        }

        if (BackButton is not null)
        {
            BackButton.Click += OnBackButtonClick;
        }

        if (ToggleButton is not null)
        {
            ToggleButton.Click += OnToggleButtonClick;
        }

        _paneGrid = GetTemplateChild("PaneGrid") as FrameworkElement;
        UpdatePaneWidth(false);
        UpdateToggleButton();
        UpdateSearchButtonIcon();
        UpdateVisualState(this);

        if (_pendingContent is not { } content)
        {
            return;
        }

        _pendingContent = null;
        if (_isPendingContentNew)
        {
            _isPendingContentNew = false;
            _ = NavigationViewContentPresenter.ShowPage(content);
            return;
        }

        NavigationViewContentPresenter.Restore(content);
    }

    /// <summary>Disconnects the current template so that a new one can show the same elements.</summary>
    /// <remarks>An element can have only one parent. The method keeps the current page for the next template.</remarks>
    private void ReleaseTemplate()
    {
        if (NavigationViewContentPresenter is null)
        {
            return;
        }

        _isPendingContentNew = false;
        _pendingContent = NavigationViewContentPresenter.Release();
        NavigationViewContentPresenter = null!;

        _templateContent.Release();

        if (AutoSuggestBoxSymbolButton is not null)
        {
            AutoSuggestBoxSymbolButton.Click -= AutoSuggestBoxSymbolButtonOnClick;
        }

        if (BackButton is not null)
        {
            BackButton.Click -= OnBackButtonClick;
        }

        if (ToggleButton is not null)
        {
            ToggleButton.Click -= OnToggleButtonClick;
        }
    }
}
