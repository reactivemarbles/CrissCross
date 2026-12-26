// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A search input with buttons to clear and submit the text, and a line for the state of the search.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplatePart(Name = PartTextBox, Type = typeof(Microsoft.UI.Xaml.Controls.TextBox))]
[TemplatePart(Name = PartClearButton, Type = typeof(Microsoft.UI.Xaml.Controls.Button))]
public partial class SearchBox : Control
{
    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(SearchBox),
        new(string.Empty));

    /// <summary>Identifies the <see cref="PlaceholderText"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderTextProperty = DependencyProperty.Register(
        nameof(PlaceholderText),
        typeof(string),
        typeof(SearchBox),
        new("Search"));

    /// <summary>Identifies the <see cref="QueryState"/> dependency property.</summary>
    public static readonly DependencyProperty QueryStateProperty = DependencyProperty.Register(
        nameof(QueryState),
        typeof(SearchQueryState),
        typeof(SearchBox),
        new(null, static (d, e) => ((SearchBox)d).ResultSummary = (e.NewValue as SearchQueryState)?.ResultSummary ?? string.Empty));

    /// <summary>Identifies the <see cref="ResultSummary"/> dependency property.</summary>
    public static readonly DependencyProperty ResultSummaryProperty = DependencyProperty.Register(
        nameof(ResultSummary),
        typeof(string),
        typeof(SearchBox),
        new(string.Empty));

    /// <summary>Identifies the <see cref="SearchCommand"/> dependency property.</summary>
    public static readonly DependencyProperty SearchCommandProperty = DependencyProperty.Register(
        nameof(SearchCommand),
        typeof(ICommand),
        typeof(SearchBox),
        new(null));

    /// <summary>Identifies the <see cref="ClearCommand"/> dependency property.</summary>
    public static readonly DependencyProperty ClearCommandProperty = DependencyProperty.Register(
        nameof(ClearCommand),
        typeof(ICommand),
        typeof(SearchBox),
        new(null));

    /// <summary>The template part that edits the text.</summary>
    private const string PartTextBox = "PART_TextBox";

    /// <summary>The template part that clears the text.</summary>
    private const string PartClearButton = "PART_ClearButton";

    /// <summary>The template part that edits the text.</summary>
    private Microsoft.UI.Xaml.Controls.TextBox? _textBox;

    /// <summary>The template part that clears the text.</summary>
    private Microsoft.UI.Xaml.Controls.Button? _clearButton;

    /// <summary>Initializes a new instance of the <see cref="SearchBox"/> class.</summary>
    public SearchBox() => DefaultStyleKey = typeof(SearchBox);

    /// <summary>Gets or sets the current raw search text.</summary>
    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value ?? string.Empty);
    }

    /// <summary>Gets or sets the text shown while the input is empty.</summary>
    public string? PlaceholderText
    {
        get => (string?)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value ?? string.Empty);
    }

    /// <summary>Gets or sets the aggregate search state for result counts, active filters, and activity.</summary>
    public SearchQueryState? QueryState
    {
        get => (SearchQueryState?)GetValue(QueryStateProperty);
        set => SetValue(QueryStateProperty, value);
    }

    /// <summary>Gets the number of results as text. It comes from <see cref="QueryState"/>.</summary>
    public string ResultSummary
    {
        get => (string)GetValue(ResultSummaryProperty);
        protected set => SetValue(ResultSummaryProperty, value);
    }

    /// <summary>Gets or sets the command invoked when the user submits the current search text. Its parameter is the text.</summary>
    public ICommand? SearchCommand
    {
        get => (ICommand?)GetValue(SearchCommandProperty);
        set => SetValue(SearchCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked after the user clears the current search text.</summary>
    public ICommand? ClearCommand
    {
        get => (ICommand?)GetValue(ClearCommandProperty);
        set => SetValue(ClearCommandProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_textBox is not null)
        {
            _textBox.KeyDown -= OnTextBoxKeyDown;
        }

        if (_clearButton is not null)
        {
            _clearButton.Click -= OnClearButtonClick;
        }

        _textBox = GetTemplateChild(PartTextBox) as Microsoft.UI.Xaml.Controls.TextBox;
        _clearButton = GetTemplateChild(PartClearButton) as Microsoft.UI.Xaml.Controls.Button;
        if (_textBox is not null)
        {
            _textBox.KeyDown += OnTextBoxKeyDown;
        }

        if (_clearButton is null)
        {
            return;
        }

        _clearButton.Click += OnClearButtonClick;
    }

    /// <summary>Runs a command if it can run.</summary>
    /// <param name="command">The command.</param>
    /// <param name="parameter">The parameter of the command.</param>
    private static void Run(ICommand? command, object? parameter)
    {
        if (command?.CanExecute(parameter) != true)
        {
            return;
        }

        command.Execute(parameter);
    }

    /// <summary>Submits the text when the user presses Enter.</summary>
    /// <param name="sender">The input.</param>
    /// <param name="e">The event data.</param>
    private void OnTextBoxKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter)
        {
            return;
        }

        e.Handled = true;
        Run(SearchCommand, Text);
    }

    /// <summary>Clears the text, then tells the owner.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="e">The event data.</param>
    private void OnClearButtonClick(object sender, RoutedEventArgs e)
    {
        Text = string.Empty;
        Run(ClearCommand, null);
        _ = _textBox?.Focus(FocusState.Programmatic);
    }
}
