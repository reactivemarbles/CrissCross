// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Connects the search box to the menu labels.</summary>
public partial class NavigationView
{
    /// <summary>The label of each menu destination.</summary>
    private readonly List<string> _suggestions = [];

    /// <summary>The search box whose events this view handles.</summary>
    private AutoSuggestBox? _connectedSearchBox;

    /// <summary>Adds nonblank labels for menu items with destinations, including descendants.</summary>
    /// <param name="list">The menu items to search for labels.</param>
    protected virtual void AddItemsToAutoSuggestBoxItems(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem item)
            {
                continue;
            }

            if (item is { Content: string content, HasDestination: true } && !string.IsNullOrWhiteSpace(content))
            {
                _suggestions.Add(content);
            }

            AddItemsToAutoSuggestBoxItems(item.MenuItems);
        }
    }

    /// <summary>Adds search suggestions from both the main and footer menus.</summary>
    protected virtual void AddItemsToAutoSuggestBoxItems()
    {
        AddItemsToAutoSuggestBoxItems(MenuItems);
        AddItemsToAutoSuggestBoxItems(FooterMenuItems);
    }

    /// <summary>Finds the first menu item with the selected label, tries to open its page and focuses the item.</summary>
    /// <param name="list">The menu items to search, including their descendants.</param>
    /// <param name="selectedSuggestBoxItem">The exact label of the selected suggestion.</param>
    /// <returns>True if a matching item was found, even if navigation was cancelled; otherwise, false.</returns>
    protected virtual bool NavigateToMenuItemFromAutoSuggestBox(IEnumerable list, string selectedSuggestBoxItem)
    {
        if (list is null)
        {
            return false;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem item)
            {
                continue;
            }

            if (item is { Content: string content, HasDestination: true } && content == selectedSuggestBoxItem)
            {
                _ = NavigateInternal(item);
                item.StartBringIntoView();
                _ = item.Focus(FocusState.Programmatic);
                return true;
            }

            if (NavigateToMenuItemFromAutoSuggestBox(item.MenuItems, selectedSuggestBoxItem))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Toggles the pane and tries to focus the search box.</summary>
    /// <param name="sender">The search symbol button.</param>
    /// <param name="e">The click event data.</param>
    protected virtual void AutoSuggestBoxSymbolButtonOnClick(object sender, RoutedEventArgs e)
    {
        IsPaneOpen = !IsPaneOpen;
        _ = AutoSuggestBox?.Focus();
    }

    /// <summary>Copies the icon of the search box for the button of the compact pane.</summary>
    /// <param name="icon">The icon of the search box. An element cannot appear in two places.</param>
    /// <returns>A copy of a symbol or font icon, or a magnifying glass for any other icon.</returns>
    private static IconElement CopySearchIcon(IconElement? icon) => icon switch
    {
        SymbolIcon symbolIcon => new SymbolIcon(symbolIcon.Symbol, symbolIcon.FontSize, symbolIcon.Filled),
        Microsoft.UI.Xaml.Controls.FontIcon fontIcon => CopyGlyph(fontIcon),
        Microsoft.UI.Xaml.Controls.SymbolIcon systemIcon => new Microsoft.UI.Xaml.Controls.SymbolIcon(systemIcon.Symbol),
        _ => new SymbolIcon(SymbolRegular.Search24),
    };

    /// <summary>Copies a font icon.</summary>
    /// <param name="icon">The icon.</param>
    /// <returns>The copy.</returns>
    private static Microsoft.UI.Xaml.Controls.FontIcon CopyGlyph(Microsoft.UI.Xaml.Controls.FontIcon icon) =>
        new() { Glyph = icon.Glyph, FontFamily = icon.FontFamily, FontSize = icon.FontSize };

    /// <summary>Connects a new search box and disconnects the old one.</summary>
    /// <param name="d">The view whose search box changed.</param>
    /// <param name="e">The old and new search boxes, either of which may be null.</param>
    private static void OnAutoSuggestBoxPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var navigationView = (NavigationView)d;
        navigationView.ConnectSearchBox();
        navigationView.UpdateSearchButtonIcon();
        UpdateVisualState(navigationView);

        if (e.NewValue is AutoSuggestBox searchBox
            && navigationView.TitleBar is not null
            && searchBox.Margin == default)
        {
            searchBox.Margin = autoSuggestBoxMargin;
        }
    }

    /// <summary>Handles the events of the current search box and gives it the menu labels.</summary>
    private void ConnectSearchBox()
    {
        DisconnectSearchBox();
        if (AutoSuggestBox is not { } searchBox)
        {
            return;
        }

        _connectedSearchBox = searchBox;
        searchBox.SuggestionChosen += AutoSuggestBoxOnSuggestionChosen;
        searchBox.QuerySubmitted += AutoSuggestBoxOnQuerySubmitted;
        UpdateAutoSuggestBoxSuggestions();
    }

    /// <summary>Stops handling the events of the search box.</summary>
    private void DisconnectSearchBox()
    {
        if (_connectedSearchBox is not { } searchBox)
        {
            return;
        }

        _connectedSearchBox = null;
        searchBox.SuggestionChosen -= AutoSuggestBoxOnSuggestionChosen;
        searchBox.QuerySubmitted -= AutoSuggestBoxOnQuerySubmitted;
    }

    /// <summary>Rebuilds the suggestion list from the menus when the view has a search box.</summary>
    private void UpdateAutoSuggestBoxSuggestions()
    {
        if (AutoSuggestBox is not { } searchBox)
        {
            return;
        }

        _suggestions.Clear();
        AddItemsToAutoSuggestBoxItems();
        searchBox.OriginalItemsSource = new List<string>(_suggestions);
    }

    /// <summary>Shows the icon of the search box on the button of the compact pane.</summary>
    private void UpdateSearchButtonIcon()
    {
        if (AutoSuggestBoxSymbolButton is not Button button)
        {
            return;
        }

        button.Icon = CopySearchIcon(AutoSuggestBox?.Icon);
    }

    /// <summary>Opens the page of a suggestion that was chosen while the list is closed.</summary>
    /// <param name="sender">The search box.</param>
    /// <param name="args">The chosen suggestion.</param>
    /// <remarks>The query event follows the choice of an item in the open list.</remarks>
    private void AutoSuggestBoxOnSuggestionChosen(object? sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if (sender is not AutoSuggestBox { IsSuggestionListOpen: false } || args.SelectedItem is not string label)
        {
            return;
        }

        NavigateToLabel(label);
    }

    /// <summary>Tries to open the page whose label matches the submitted query.</summary>
    /// <param name="sender">The search box.</param>
    /// <param name="args">The submitted query text.</param>
    private void AutoSuggestBoxOnQuerySubmitted(object? sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        if (NavigationSuggestions.FindBest(_suggestions, args.QueryText) is not { } label)
        {
            return;
        }

        NavigateToLabel(label);
    }

    /// <summary>Opens the first destination with a label, searching the main menu before the footer.</summary>
    /// <param name="label">The label.</param>
    private void NavigateToLabel(string label) =>
        _ = NavigateToMenuItemFromAutoSuggestBox(MenuItems, label)
            || NavigateToMenuItemFromAutoSuggestBox(FooterMenuItems, label);
}
