// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Layouts;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows the active search filters, with commands to clear all of them or remove one. A filter token describes one active filter.</summary>
[System.Diagnostics.DebuggerDisplay("FilterBar: {SearchState}")]
public class FilterBar : ContentView
{
    /// <summary>Bindable property for <see cref="SearchState"/>.</summary>
    public static readonly BindableProperty SearchStateProperty = BindableProperty.Create(
        nameof(SearchState),
        typeof(SearchQueryState),
        typeof(FilterBar),
        propertyChanged: static (bindable, _, newValue) => OnSearchStateChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="ClearFiltersCommand"/>.</summary>
    public static readonly BindableProperty ClearFiltersCommandProperty = BindableProperty.Create(
        nameof(ClearFiltersCommand),
        typeof(ICommand),
        typeof(FilterBar),
        propertyChanged: static (bindable, _, _) => OnCommandChanged(bindable));

    /// <summary>Bindable property for <see cref="RemoveFilterCommand"/>.</summary>
    public static readonly BindableProperty RemoveFilterCommandProperty = BindableProperty.Create(
        nameof(RemoveFilterCommand),
        typeof(ICommand),
        typeof(FilterBar),
        propertyChanged: static (bindable, _, _) => OnCommandChanged(bindable));

    /// <summary>The resource key for the text color.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>The resource key for the accent color.</summary>
    private const string AccentColorResourceKey = "CrissCrossAccentColor";

    /// <summary>The resource key for the color of text on accent surfaces.</summary>
    private const string AccentTextColorResourceKey = "CrissCrossAccentTextColor";

    /// <summary>The resource key for the pale background color of a filter chip.</summary>
    private const string SubtleSurfaceColorResourceKey = "CrissCrossSubtleSurfaceColor";

    /// <summary>The left and right padding of an action button.</summary>
    private const double ActionPaddingHorizontal = 10D;

    /// <summary>The top and bottom padding of an action button.</summary>
    private const double ActionPaddingVertical = 6D;

    /// <summary>The smallest width of an action button.</summary>
    private const double ActionMinimumWidth = 96D;

    /// <summary>The space between the main parts of the bar.</summary>
    private const double RootSpacing = 8D;

    /// <summary>The top and bottom padding of the bar.</summary>
    private const double RootPaddingVertical = 4D;

    /// <summary>The space between items in a filter chip.</summary>
    private const double ChipSpacing = 6D;

    /// <summary>The left and right padding of a filter chip.</summary>
    private const double ChipPaddingHorizontal = 10D;

    /// <summary>The top and bottom padding of a filter chip.</summary>
    private const double ChipPaddingVertical = 4D;

    /// <summary>The label that summarizes the active filters.</summary>
    private readonly Label _summaryLabel = CreateLabel("No active filters", FontAttributes.Bold);

    /// <summary>The wrapping layout that holds the filter chips.</summary>
    private readonly FlexLayout _chipHost = new() { Direction = FlexDirection.Row, Wrap = FlexWrap.Wrap, AlignItems = FlexAlignItems.Center };

    /// <summary>The button that clears all active filters.</summary>
    private readonly Button _clearButton = CreateActionButton("Clear filters");

    /// <summary>Initializes a new instance of the <see cref="FilterBar"/> class.</summary>
    public FilterBar()
    {
        Content = CreateLayout();
        ApplyState(null);
    }

    /// <summary>Gets or sets the search state whose active filters are shown, or <see langword="null"/> for none.</summary>
    public SearchQueryState? SearchState
    {
        get => (SearchQueryState?)GetValue(SearchStateProperty);
        set => SetValue(SearchStateProperty, value);
    }

    /// <summary>Gets or sets the command run by the clear button. It receives the search state.</summary>
    public ICommand? ClearFiltersCommand
    {
        get => (ICommand?)GetValue(ClearFiltersCommandProperty);
        set => SetValue(ClearFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command run when the user removes a removable filter. It receives the filter token.</summary>
    public ICommand? RemoveFilterCommand
    {
        get => (ICommand?)GetValue(RemoveFilterCommandProperty);
        set => SetValue(RemoveFilterCommandProperty, value);
    }

    /// <summary>Runs <see cref="ClearFiltersCommand"/> with the search state.</summary>
    /// <returns><c>true</c> when the command ran; <c>false</c> when there is no command or it cannot run.</returns>
    public bool ClearFilters()
    {
        var state = SearchState;
        if (ClearFiltersCommand?.CanExecute(state) != true)
        {
            return false;
        }

        ClearFiltersCommand.Execute(state);
        return true;
    }

    /// <summary>Runs <see cref="RemoveFilterCommand"/> for a filter token.</summary>
    /// <param name="token">The filter token to remove. It must not be null.</param>
    /// <returns><c>true</c> when the command ran; <c>false</c> when the token cannot be removed, or no command can run.</returns>
    public bool RemoveFilter(FilterToken token)
    {
        if (!token.IsRemovable || RemoveFilterCommand?.CanExecute(token) != true)
        {
            return false;
        }

        RemoveFilterCommand.Execute(token);
        return true;
    }

    /// <summary>Creates a label that uses the theme text color.</summary>
    /// <param name="text">The label text.</param>
    /// <param name="fontAttributes">The font attributes.</param>
    /// <returns>The configured label.</returns>
    private static Label CreateLabel(string text, FontAttributes fontAttributes)
    {
        var label = new Label { Text = text, FontAttributes = fontAttributes, VerticalTextAlignment = TextAlignment.Center };
        label.SetDynamicResource(Label.TextColorProperty, TextColorResourceKey);
        return label;
    }

    /// <summary>Creates an action button that uses the theme accent colors.</summary>
    /// <param name="text">The button text.</param>
    /// <returns>The configured button.</returns>
    private static Button CreateActionButton(string text)
    {
        var button = new Button { Text = text, Padding = new(ActionPaddingHorizontal, ActionPaddingVertical), MinimumWidthRequest = ActionMinimumWidth };
        button.SetDynamicResource(Button.BackgroundColorProperty, AccentColorResourceKey);
        button.SetDynamicResource(Button.TextColorProperty, AccentTextColorResourceKey);
        return button;
    }

    /// <summary>Rebuilds the bar when the search state changes.</summary>
    /// <param name="bindable">The bar whose state changed. Other object types are ignored.</param>
    /// <param name="newValue">The new state, which may be null.</param>
    private static void OnSearchStateChanged(BindableObject bindable, object? newValue)
    {
        if (bindable is not FilterBar filterBar)
        {
            return;
        }

        filterBar.ApplyState(newValue as SearchQueryState);
    }

    /// <summary>Rebuilds the bar when a command property changes.</summary>
    /// <param name="bindable">The bar whose command changed. Other object types are ignored.</param>
    private static void OnCommandChanged(BindableObject bindable)
    {
        if (bindable is not FilterBar filterBar)
        {
            return;
        }

        filterBar.ApplyState(filterBar.SearchState);
    }

    /// <summary>Builds the text that states the number of active filters and any result summary.</summary>
    /// <param name="filterCount">The number of active filters.</param>
    /// <param name="resultSummary">The text about the results, or null or empty to leave it out.</param>
    /// <returns>The summary text.</returns>
    private static string GetSummaryText(int filterCount, string? resultSummary) => resultSummary is { Length: > 0 }
        ? $"{filterCount} active filters, {resultSummary}"
        : $"{filterCount} active filters";

    /// <summary>Creates the bar layout with the summary, filter chips and clear button.</summary>
    /// <returns>The bar layout.</returns>
    private VerticalStackLayout CreateLayout()
    {
        var root = new VerticalStackLayout { Spacing = RootSpacing, Padding = new(0D, RootPaddingVertical) };
        root.Children.Add(_summaryLabel);
        root.Children.Add(_chipHost);
        root.Children.Add(_clearButton);
        return root;
    }

    /// <summary>Updates the summary, chips, clear button and accessibility description for a state.</summary>
    /// <param name="state">The search state, or <see langword="null"/>.</param>
    private void ApplyState(SearchQueryState? state)
    {
        var filters = state?.ActiveFilters ?? [];
        _chipHost.Children.Clear();
        _summaryLabel.Text = filters.Count == 0
            ? "No active filters"
            : GetSummaryText(filters.Count, state?.ResultSummary);
        _clearButton.Command = ClearFiltersCommand;
        _clearButton.CommandParameter = state;
        _clearButton.IsEnabled = filters.Count > 0 && ClearFiltersCommand?.CanExecute(state) == true;

        foreach (var token in filters)
        {
            _chipHost.Children.Add(CreateChip(token));
        }

        SemanticProperties.SetDescription(this, _summaryLabel.Text);
    }

    /// <summary>Creates a chip with the filter text and a remove button.</summary>
    /// <param name="token">The filter token to show.</param>
    /// <returns>The chip view.</returns>
    private HorizontalStackLayout CreateChip(FilterToken token)
    {
        var label = CreateLabel(token.DisplayText, FontAttributes.None);
        var removeButton = CreateActionButton("Remove");
        removeButton.Command = RemoveFilterCommand;
        removeButton.CommandParameter = token;
        removeButton.IsEnabled = token.IsRemovable && RemoveFilterCommand?.CanExecute(token) == true;

        var chip = new HorizontalStackLayout { Spacing = ChipSpacing, Padding = new(ChipPaddingHorizontal, ChipPaddingVertical) };
        chip.SetDynamicResource(VisualElement.BackgroundColorProperty, SubtleSurfaceColorResourceKey);
        chip.Children.Add(label);
        chip.Children.Add(removeButton);
        SemanticProperties.SetDescription(chip, token.DisplayText);
        return chip;
    }
}
