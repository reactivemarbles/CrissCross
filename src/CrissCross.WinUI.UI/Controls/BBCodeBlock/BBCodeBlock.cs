// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Windows.System;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
using CrissCross.WinUI.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays lightweight, theme-aware rich content expressed as BBCode.</summary>
[ContentProperty(Name = nameof(BBCode))]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class BBCodeBlock : TextBlock
{
    /// <summary>Identifies the <see cref="BBCode"/> dependency property.</summary>
    public static readonly DependencyProperty BBCodeProperty = DependencyProperty.Register(
        nameof(BBCode),
        typeof(string),
        typeof(BBCodeBlock),
        new(string.Empty, static (d, e) => ((BBCodeBlock)d).UpdateContent((string?)e.NewValue)));

    /// <summary>Identifies the <see cref="Command"/> dependency property.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(BBCodeBlock),
        new(null));

    /// <summary>Identifies the <see cref="CommandParameter"/> dependency property.</summary>
    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        nameof(CommandParameter),
        typeof(object),
        typeof(BBCodeBlock),
        new(null));

    /// <summary>Identifies the <see cref="OpenExternalLinks"/> dependency property.</summary>
    public static readonly DependencyProperty OpenExternalLinksProperty = DependencyProperty.Register(
        nameof(OpenExternalLinks),
        typeof(bool),
        typeof(BBCodeBlock),
        new(true));

    /// <summary>Identifies the <see cref="LinkForeground"/> dependency property.</summary>
    public static readonly DependencyProperty LinkForegroundProperty = DependencyProperty.Register(
        nameof(LinkForeground),
        typeof(Brush),
        typeof(BBCodeBlock),
        new(null, static (d, _) => ((BBCodeBlock)d).Render()));

    /// <summary>The length of the command URI scheme and separator.</summary>
    private const int CommandPrefixLength = 4;

    /// <summary>The element that lays out and draws the content.</summary>
    private readonly RichTextBlock _view = new() { Style = new(typeof(RichTextBlock)), IsTextSelectionEnabled = false };

    /// <summary>The paragraph that holds the content.</summary>
    private readonly Paragraph _paragraph = new();

    /// <summary>The parsed BBCode, or null when the control shows plain text.</summary>
    private BbCodeNode? _document;

    /// <summary>The renderer of the content on the screen.</summary>
    private BbCodeRenderer? _renderer;

    /// <summary>Initializes a new instance of the <see cref="BBCodeBlock"/> class.</summary>
    public BBCodeBlock()
    {
        DefaultStyleKey = typeof(BBCodeBlock);
        _view.Blocks.Add(_paragraph);
        _ = RegisterPropertyChangedCallback(TextWrappingProperty, static (d, _) => ((BBCodeBlock)d)._view.TextWrapping = ((BBCodeBlock)d).TextWrapping);
        _ = RegisterPropertyChangedCallback(TextTrimmingProperty, static (d, _) => ((BBCodeBlock)d)._view.TextTrimming = ((BBCodeBlock)d).TextTrimming);
        _ = RegisterPropertyChangedCallback(TextAlignmentProperty, static (d, _) => ((BBCodeBlock)d)._view.TextAlignment = ((BBCodeBlock)d).TextAlignment);
        _ = RegisterPropertyChangedCallback(TextDecorationsProperty, static (d, _) => ((BBCodeBlock)d)._view.TextDecorations = ((BBCodeBlock)d).TextDecorations);
        _ = RegisterPropertyChangedCallback(LineHeightProperty, static (d, _) => ((BBCodeBlock)d)._view.LineHeight = ((BBCodeBlock)d).LineHeight);
        _ = RegisterPropertyChangedCallback(LineStackingStrategyProperty, static (d, _) => ((BBCodeBlock)d)._view.LineStackingStrategy = ((BBCodeBlock)d).LineStackingStrategy);
        _ = RegisterPropertyChangedCallback(MaxLinesProperty, static (d, _) => ((BBCodeBlock)d)._view.MaxLines = ((BBCodeBlock)d).MaxLines);
        _ = RegisterPropertyChangedCallback(IsTextSelectionEnabledProperty, static (d, _) => ((BBCodeBlock)d).UpdateSelection());
    }

    /// <summary>Occurs when the user selects a web or mail link. Set <see cref="BBCodeExternalLinkRequestedEventArgs.Handled"/> to stop the control from opening it.</summary>
    public event EventHandler<BBCodeExternalLinkRequestedEventArgs>? ExternalLinkRequested;

    /// <summary>Occurs when Windows cannot open a web or mail link.</summary>
    public event EventHandler<BBCodeNavigationFailedEventArgs>? NavigationFailed;

    /// <inheritdoc />
    public override InlineCollection Inlines => _paragraph.Inlines;

    /// <summary>Gets or sets the BBCode source to show.</summary>
    public string BBCode
    {
        get => (string)GetValue(BBCodeProperty);
        set => SetValue(BBCodeProperty, value);
    }

    /// <summary>Gets or sets the command that a <c>cmd:</c> link runs.</summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the text after <c>cmd:</c> in the last link that the user selected. The command receives it.</summary>
    public object? CommandParameter
    {
        get => (object?)GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether HTTP, HTTPS and mail links work. The default is <c>true</c>.</summary>
    public bool OpenExternalLinks
    {
        get => (bool)GetValue(OpenExternalLinksProperty);
        set => SetValue(OpenExternalLinksProperty, value);
    }

    /// <summary>Gets or sets the brush for the text of links.</summary>
    public Brush? LinkForeground
    {
        get => (Brush?)GetValue(LinkForegroundProperty);
        set => SetValue(LinkForegroundProperty, value);
    }

    /// <inheritdoc />
    protected override FrameworkElement TextElement => _view;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Runs the command of a <c>cmd:</c> link, or opens any other link.</summary>
    /// <param name="uri">The address of the link.</param>
    internal void Follow(Uri uri)
    {
        if (uri.Scheme.Equals("cmd", StringComparison.OrdinalIgnoreCase))
        {
            ExecuteCommand(uri.OriginalString[CommandPrefixLength..]);
            return;
        }

        if (!OpenExternalLinks)
        {
            return;
        }

        BBCodeExternalLinkRequestedEventArgs args = new(uri);
        ExternalLinkRequested?.Invoke(this, args);
        if (args.Handled)
        {
            return;
        }

        _ = OpenAsync(uri);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _renderer?.SetAvailableWidth(availableSize.Width - Padding.Left - Padding.Right);
        return base.MeasureOverride(availableSize);
    }

    /// <summary>Shows plain text in place of the BBCode content.</summary>
    /// <param name="text">The new text.</param>
    protected override void OnTextChanged(string text)
    {
        base.OnTextChanged(text);
        _document = null;
        _renderer = null;
        _paragraph.Inlines.Clear();
        _paragraph.Inlines.Add(new Run { Text = text });
    }

    /// <inheritdoc />
    protected override void ApplyFont()
    {
        base.ApplyFont();
        CopyLocalValue(this, FontFamilyProperty, _view, RichTextBlock.FontFamilyProperty);
        CopyLocalValue(this, FontStyleProperty, _view, RichTextBlock.FontStyleProperty);
        if (ReadLocalValue(FontTypographyProperty) == DependencyProperty.UnsetValue)
        {
            CopyLocalValue(this, FontSizeProperty, _view, RichTextBlock.FontSizeProperty);
            CopyLocalValue(this, FontWeightProperty, _view, RichTextBlock.FontWeightProperty);
        }
        else
        {
            _view.FontSize = StyledText.FontSize;
            _view.FontWeight = StyledText.FontWeight;
        }

        Render();
    }

    /// <summary>Lets the user select text, or stops it.</summary>
    private void UpdateSelection()
    {
        _view.IsTextSelectionEnabled = IsTextSelectionEnabled;
        Render();
    }

    /// <summary>Runs the command with the text of the link.</summary>
    /// <param name="parameter">The text after <c>cmd:</c>.</param>
    private void ExecuteCommand(string parameter)
    {
        CommandParameter = parameter;
        if (Command?.CanExecute(parameter) != true)
        {
            return;
        }

        Command.Execute(parameter);
    }

    /// <summary>Opens a link in the program that Windows uses for it.</summary>
    /// <param name="uri">The address of the link.</param>
    /// <returns>A task that ends after Windows accepts or refuses the link.</returns>
    private async Task OpenAsync(Uri uri)
    {
        try
        {
            if (!await Launcher.LaunchUriAsync(uri))
            {
                NavigationFailed?.Invoke(this, new(uri, new InvalidOperationException($"Windows did not open the link '{uri}'.")));
            }
        }
        catch (Exception exception)
        {
            NavigationFailed?.Invoke(this, new(uri, exception));
        }
    }

    /// <summary>Parses and shows new BBCode content.</summary>
    /// <param name="source">The new BBCode source.</param>
    private void UpdateContent(string? source)
    {
        _document = null;
        _renderer = null;
        _paragraph.Inlines.Clear();
        if (string.IsNullOrEmpty(source))
        {
            base.OnTextChanged(string.Empty);
            return;
        }

        _document = new BbCodeParser(source).Parse();
        base.OnTextChanged(_document.GetText());
        Render();
    }

    /// <summary>Shows the parsed BBCode with the current fonts and link color.</summary>
    private void Render()
    {
        if (_document is null)
        {
            return;
        }

        _paragraph.Inlines.Clear();
        _renderer = new(this, _view.FontFamily, _view.FontSize);
        _paragraph.Inlines.Add(_renderer.Render(_document));
        InvalidateMeasure();
    }
}
