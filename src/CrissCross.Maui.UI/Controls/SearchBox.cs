// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>A search bar that shows the text of a <see cref="SearchQueryState"/> and sends submitted text to a command.</summary>
[System.Diagnostics.DebuggerDisplay("SearchBox: {SearchState}")]
public class SearchBox : SearchBar
{
    /// <summary>Bindable property for <see cref="SearchState"/>.</summary>
    public static readonly BindableProperty SearchStateProperty = BindableProperty.Create(
        nameof(SearchState),
        typeof(SearchQueryState),
        typeof(SearchBox),
        propertyChanged: static (bindable, _, newValue) => OnSearchStateChanged(bindable, newValue));

    /// <summary>Bindable property for <see cref="SubmitCommand"/>.</summary>
    public static readonly BindableProperty SubmitCommandProperty = BindableProperty.Create(
        nameof(SubmitCommand),
        typeof(ICommand),
        typeof(SearchBox));

    /// <summary>Initializes a new instance of the <see cref="SearchBox"/> class.</summary>
    public SearchBox() => SearchButtonPressed += OnSearchButtonPressed;

    /// <summary>Gets or sets the search state. A new state copies its text to the search bar; <see langword="null"/> leaves the text unchanged.</summary>
    public SearchQueryState? SearchState
    {
        get => (SearchQueryState?)GetValue(SearchStateProperty);
        set => SetValue(SearchStateProperty, value);
    }

    /// <summary>Gets or sets the command run when a search is submitted. It receives the trimmed search text.</summary>
    public ICommand? SubmitCommand
    {
        get => (ICommand?)GetValue(SubmitCommandProperty);
        set => SetValue(SubmitCommandProperty, value);
    }

    /// <summary>Runs <see cref="SubmitCommand"/> with the search text, with spaces trimmed from both ends.</summary>
    /// <returns><c>true</c> when the command ran; <c>false</c> when there is no command or it cannot run.</returns>
    public bool SubmitSearch()
    {
        var normalizedText = (Text ?? SearchState?.Text ?? string.Empty).Trim();
        if (SubmitCommand?.CanExecute(normalizedText) != true)
        {
            return false;
        }

        SubmitCommand.Execute(normalizedText);
        return true;
    }

    /// <summary>Copies the text of a new search state to the search bar.</summary>
    /// <param name="bindable">The search box whose state changed. Other object types are ignored.</param>
    /// <param name="newValue">The new state. A value that is not a search state is ignored.</param>
    private static void OnSearchStateChanged(BindableObject bindable, object newValue)
    {
        if (bindable is not SearchBox searchBox || newValue is not SearchQueryState state)
        {
            return;
        }

        searchBox.Text = state.Text;
    }

    /// <summary>Submits the search when the user presses the search button.</summary>
    /// <param name="sender">The object that raised the event.</param>
    /// <param name="e">The event data, which is not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSearchButtonPressed(object? sender, EventArgs e) => SubmitSearch();
}
