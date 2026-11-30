// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.IO;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Gallery.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;
using Splat;
using RichTextBoxControl = CrissCross.Avalonia.UI.Controls.RichTextBox;

namespace CrissCross.Avalonia.UI.Gallery.Views.Pages;

/// <summary>The gallery page that shows input controls, including the features of the rich text box.</summary>
[System.Diagnostics.DebuggerDisplay("InputPageView: {DemoRichTextBox}")]
public partial class InputPageView : ReactiveUserControl<InputPageViewModel>
{
    /// <summary>Default number of characters selected in the RichTextBox demos.</summary>
    private const int DefaultSelectionLength = 12;

    /// <summary>Maximum status text length before truncation.</summary>
    private const int StatusPreviewMaxLength = 96;

    /// <summary>Font size used by the RichTextBox formatting demo.</summary>
    private const int FormattingFontSize = 20;

    /// <summary>Inline image width used by the RichTextBox sample.</summary>
    private const int InlineImageWidth = 48;

    /// <summary>Inline image height used by the RichTextBox sample.</summary>
    private const int InlineImageHeight = 48;

    /// <summary>A sample PNG image stored as a data URI, which is a text address that contains the image itself.</summary>
    private const string DemoImageDataUri =
        "data:image/png;base64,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";

    /// <summary>The sample Markdown text that the Markdown button loads.</summary>
    private const string SampleMarkdown =
        "# RichTextBox Markdown\n\n- **Bold** command sample\n- *Italic* command sample\n"
        + "- <u>Underline</u> command sample\n\nThis sample mirrors WPF-style rich content workflows.";

    /// <summary>The sample HTML that the paste demo puts on the demo clipboard.</summary>
    private const string ClipboardHtmlSample =
        "<p><strong>Clipboard rich text</strong> with <em>italic</em>, <u>underline</u>, and "
        + "<span style='color:#FF8C00'>foreground color</span>.</p>";

    /// <summary>The starting HTML document, with formatting, lists, a link, an image, a table and page breaks.</summary>
    private const string RepresentativeHtml =
        "<h2>RichTextBox capabilities</h2><p><strong>Bold</strong>, <em>italic</em>, <u>underline</u>, "
        + "<s>strikethrough</s>, <span style='font-family:Consolas;font-size:18;color:#00BFFF;"
        + "background-color:#202020'>font family, size, foreground, and highlight</span>.</p>"
        + "<p>Use the toolbar, keyboard shortcuts, context menu, clipboard, drag/drop, and serialization buttons "
        + "below.</p><ul><li>Drop plain text, HTML, image files, or data:image URIs.</li>"
        + "<li>Copy/cut preserves selected rich HTML and plain-text fallback.</li>"
        + "<li>Save/load supports HTML, Markdown, and plain-text streams.</li></ul>"
        + "<p><a href='https://www.reactiveui.net'>ReactiveUI documentation</a> — links retain their destination through editing and clipboard transfer.</p>"
        + "<p><img src='" + DemoImageDataUri + "' width='96' height='96' /></p>"
        + "<h2 style='break-before:page;color:#17365D'>Quarterly project review</h2>"
        + "<p style='font-family:Georgia;font-size:18px'>A second sheet demonstrates measured pagination, editable tables, images, and styled document content.</p>"
        + "<table style='width:100%;border-collapse:collapse'><tr><th>Milestone</th><th>Status</th><th>Owner</th></tr>"
        + "<tr><td>Rich editing</td><td style='color:green'>Ready</td><td>UI team</td></tr>"
        + "<tr><td>Clipboard transfer</td><td style='background-color:#FFF2CC'>Review</td><td>Platform team</td></tr></table>"
        + "<p>Try editing a table cell, adding a hyperlink, or changing the font and text color. Undo restores the complete document structure.</p>"
        + "<h2 style='break-before:page;color:#17365D'>Notes and next steps</h2>"
        + "<p>The document stays editable across sheets. Select content and use the separate destination editor to verify rich clipboard transfer.</p>";

    /// <summary>An in-memory clipboard that the paste demos use.</summary>
    private readonly RichTextMemoryClipboardAdapter _demoClipboard = new();

    /// <summary>Whether the main editor is in display mode instead of edit-on-focus mode.</summary>
    private bool _displayModeEnabled;

    /// <summary>Initializes a new instance of the <see cref="InputPageView"/> class.
    /// It loads the sample document into the rich text box.</summary>
    public InputPageView()
    {
        InitializeComponent();
        _ = this.WhenActivated(
            (CompositeDisposable _) => ViewModel ??= AppLocator.Current.GetService<InputPageViewModel>());
        RegisterXamlEventHandlersForAnalyzer();

        if (DemoRichTextBox is not { } richTextBox)
        {
            return;
        }

        LoadRepresentativeRichTextContent(richTextBox);
    }

    /// <summary>Gets the main demo rich text box, or <see langword="null"/> if it cannot be found.</summary>
    private RichTextBoxControl? DemoRichTextBox => this.FindControl<RichTextBoxControl>(nameof(FormattingRichTextBox));

    /// <summary>Selects up to the first 12 characters when the editor has text but no selection.</summary>
    /// <param name="richTextBox">The editor to check.</param>
    private static void EnsureDemoSelection(RichTextBoxControl richTextBox)
    {
        if (richTextBox.HasSelection || richTextBox.PlainText.Length == 0)
        {
            return;
        }

        richTextBox.Select(0, Math.Min(DefaultSelectionLength, richTextBox.PlainText.Length));
    }

    /// <summary>Shortens text so that it fits on the status line.</summary>
    /// <param name="value">The text to shorten.</param>
    /// <returns>The text with line breaks replaced by spaces. Text over 96 characters is cut to 96 and ends with "...".</returns>
    private static string TruncateForStatus(string value)
    {
        var normalized = value
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal);
        return normalized.Length <= StatusPreviewMaxLength ? normalized : $"{normalized[..StatusPreviewMaxLength]}...";
    }

    /// <summary>References XAML click handlers so code analysis can see their generated markup usage.</summary>
    private void RegisterXamlEventHandlersForAnalyzer()
    {
        _ = (EventHandler<RoutedEventArgs>)OnRichTextResetClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextAppendPlainClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextAppendHtmlClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextMarkdownClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextInsertImageClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextReplaceSelectionClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextSelectAllClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextBoldClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextItalicClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextUnderlineClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextStrikeClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextClearFormattingClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextFontFamilyClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextFontSizeClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextForegroundClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextHighlightClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextUndoClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextRedoClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextCopyClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextCutClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextPasteSampleClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextPasteImageSampleClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextDropTextSampleClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextDropImageSampleClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextExportHtmlClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextExportMarkdownClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextSaveLoadStreamClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextOpenDocxClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextSaveDocxClick;
        _ = (EventHandler<RoutedEventArgs>)OnRichTextToggleDisplayModeClick;
    }

    /// <summary>Loads the sample document, applies the current edit mode, selects the start of the text and updates the preview.</summary>
    /// <param name="richTextBox">The editor that receives the document.</param>
    private void LoadRepresentativeRichTextContent(RichTextBoxControl richTextBox)
    {
        richTextBox.EditMode = _displayModeEnabled ? RichTextEditMode.Display : RichTextEditMode.EditOnFocus;
        richTextBox.SetHtml(RepresentativeHtml);
        richTextBox.Select(0, Math.Min(DefaultSelectionLength, richTextBox.PlainText.Length));
        UpdateDisplayPreview("Representative sample content loaded.");
    }

    /// <summary>Restores the sample document.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextResetClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        LoadRepresentativeRichTextContent(richTextBox);
    }

    /// <summary>Adds a line of plain text to the end of the document.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextAppendPlainClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        richTextBox.AppendText("\nPlain text appended via AppendText() for clipboard and drag/drop comparison.");
        UpdateDisplayPreview("Plain text appended.");
    }

    /// <summary>Adds a formatted HTML fragment to the end of the document.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextAppendHtmlClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        richTextBox.AppendHtml(
            "<p><strong>Bold</strong>, <em>Italic</em>, <u>Underline</u>, <s>Strikethrough</s>, "
            + "<span style='font-family:Consolas;font-size:20;color:#00BFFF;background-color:#222'>"
            + "font/color/highlight</span>.</p>");
        UpdateDisplayPreview("HTML fragment appended.");
    }

    /// <summary>Replaces the document with the sample Markdown.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextMarkdownClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        richTextBox.SetMarkdown(SampleMarkdown);
        UpdateDisplayPreview("Markdown imported through SetMarkdown().");
    }

    /// <summary>Adds the sample image to the end of the document.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextInsertImageClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        richTextBox.AppendHtml(
            $"<p>Inline image inserted from a data URI:</p><img src='{DemoImageDataUri}' "
            + $"width='{InlineImageWidth}' height='{InlineImageHeight}' align='left' /><p></p>");
        UpdateDisplayPreview("Inline image inserted from data URI.");
    }

    /// <summary>Replaces the selection, or a default selection, with sample HTML.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextReplaceSelectionClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        EnsureDemoSelection(richTextBox);
        richTextBox.ReplaceSelectionWithHtml("<strong>[Selection Replaced]</strong>");
        UpdateDisplayPreview("Selection replaced with HTML.");
    }

    /// <summary>Selects all the content in the editor.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextSelectAllClick(object? sender, RoutedEventArgs e)
    {
        DemoRichTextBox?.SelectAll();
        UpdateStatus("All editor content selected.");
    }

    /// <summary>Turns bold on or off for the selection.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextBoldClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(static richTextBox => richTextBox.ToggleBold(), "Bold toggled for the current selection.");

    /// <summary>Turns italic on or off for the selection.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextItalicClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(static richTextBox => richTextBox.ToggleItalic(), "Italic toggled for the current selection.");

    /// <summary>Turns underline on or off for the selection.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextUnderlineClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(
            static richTextBox => richTextBox.ToggleUnderline(),
            "Underline toggled for the current selection.");

    /// <summary>Turns strikethrough on or off for the selection.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextStrikeClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(
            static richTextBox => richTextBox.ToggleStrikethrough(),
            "Strikethrough toggled for the current selection.");

    /// <summary>Removes the formatting from the selection.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextClearFormattingClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(
            static richTextBox => richTextBox.ClearFormatting(),
            "Formatting cleared for the current selection.");

    /// <summary>Changes the font of the selection to Consolas.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextFontFamilyClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(
            static richTextBox => richTextBox.SetSelectionFontFamily("Consolas"),
            "Font Family changed to Consolas.");

    /// <summary>Changes the font size of the selection to 20.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextFontSizeClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(
            static richTextBox => richTextBox.SetSelectionFontSize(FormattingFontSize),
            $"Font Size changed to {FormattingFontSize}.");

    /// <summary>Changes the text color of the selection to deep sky blue.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextForegroundClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(
            static richTextBox => richTextBox.SetSelectionForeground(Colors.DeepSkyBlue),
            "Foreground changed to DeepSkyBlue.");

    /// <summary>Highlights the selection in dark slate blue.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRichTextHighlightClick(object? sender, RoutedEventArgs e) =>
        ApplySelectionAction(
            static richTextBox => richTextBox.SetSelectionHighlight(Colors.DarkSlateBlue),
            "Highlight changed to DarkSlateBlue.");

    /// <summary>Undoes the last edit.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextUndoClick(object? sender, RoutedEventArgs e)
    {
        DemoRichTextBox?.Undo();
        UpdateDisplayPreview("Undo executed.");
    }

    /// <summary>Redoes the last undone edit.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextRedoClick(object? sender, RoutedEventArgs e)
    {
        DemoRichTextBox?.Redo();
        UpdateDisplayPreview("Redo executed.");
    }

    /// <summary>Copies the selection, or a default selection, to the system clipboard and reports its length.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private async void OnRichTextCopyClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        EnsureDemoSelection(richTextBox);
        await richTextBox.CopyToClipboardAsync().ConfigureAwait(true);
        UpdateStatus(
            $"Copied selection to the system clipboard. Plain={richTextBox.SelectedText.Length} chars; "
            + $"HTML={richTextBox.SelectedHtml.Length} chars.");
    }

    /// <summary>Cuts the selection, or a default selection, to the system clipboard.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private async void OnRichTextCutClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        EnsureDemoSelection(richTextBox);
        await richTextBox.CutToClipboardAsync().ConfigureAwait(true);
        UpdateDisplayPreview("Cut selection to the system clipboard.");
    }

    /// <summary>Pastes sample HTML, which has a plain-text fallback, from the demo clipboard.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextPasteSampleClick(object? sender, RoutedEventArgs e)
    {
        _demoClipboard.SetPlainText("Clipboard plain-text fallback");
        _demoClipboard.SetHtml(ClipboardHtmlSample);
        PasteDemoClipboard();
        UpdateDisplayPreview("Rich clipboard HTML sample pasted with plain-text fallback.");
    }

    /// <summary>Pastes the sample image from the demo clipboard.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextPasteImageSampleClick(object? sender, RoutedEventArgs e)
    {
        _demoClipboard.SetImage(DemoImageDataUri);
        PasteDemoClipboard();
        UpdateDisplayPreview("Image clipboard sample pasted from data URI.");
    }

    /// <summary>Pastes from the demo clipboard, then gives the editor its original clipboard back.</summary>
    private void PasteDemoClipboard()
    {
        if (DemoRichTextBox is not { } editor)
        {
            return;
        }

        var original = editor.ClipboardAdapter;
        try
        {
            editor.ClipboardAdapter = _demoClipboard;
            editor.Paste();
        }
        finally
        {
            editor.ClipboardAdapter = original;
        }
    }

    /// <summary>Simulates dropping HTML text onto the editor and reports whether the editor accepted it.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextDropTextSampleClick(object? sender, RoutedEventArgs e)
    {
        var inserted =
            DemoRichTextBox?.TryDropText("<strong>Dropped HTML text</strong> with plain-text fallback instructions.")
            == true;
        UpdateDisplayPreview(
            inserted ? "Text/HTML drop sample accepted." : "Text/HTML drop sample rejected by current mode.");
    }

    /// <summary>Simulates dropping the sample image onto the editor and reports whether the editor accepted it.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextDropImageSampleClick(object? sender, RoutedEventArgs e)
    {
        var inserted = DemoRichTextBox?.TryDropImage(DemoImageDataUri) == true;
        UpdateDisplayPreview(inserted ? "Image drop sample accepted." : "Image drop sample rejected by current mode.");
    }

    /// <summary>Shows the length and a short preview of the document as HTML.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextExportHtmlClick(object? sender, RoutedEventArgs e)
    {
        var html = DemoRichTextBox?.Html ?? string.Empty;
        UpdateStatus($"Export HTML: {html.Length} chars. Preview: {TruncateForStatus(html)}");
    }

    /// <summary>Shows the length and a short preview of the document as Markdown.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextExportMarkdownClick(object? sender, RoutedEventArgs e)
    {
        var markdown = DemoRichTextBox?.Markdown ?? string.Empty;
        UpdateStatus($"Export Markdown: {markdown.Length} chars. Preview: {TruncateForStatus(markdown)}");
    }

    /// <summary>Saves the document as HTML to a memory stream and loads it back.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextSaveLoadStreamClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        using var memoryStream = new MemoryStream();
        richTextBox.Save(memoryStream, RichTextDataFormat.Html);
        memoryStream.Position = 0;
        richTextBox.Load(memoryStream, RichTextDataFormat.Html);
        UpdateDisplayPreview($"Save/Load stream round-trip completed ({memoryStream.Length} bytes).");
    }

    /// <summary>Switches the main editor between display mode and edit-on-focus mode.</summary>
    /// <param name="sender">The clicked control.</param>
    /// <param name="e">The click event data.</param>
    private void OnRichTextToggleDisplayModeClick(object? sender, RoutedEventArgs e)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        _displayModeEnabled = !_displayModeEnabled;
        richTextBox.EditMode = _displayModeEnabled ? RichTextEditMode.Display : RichTextEditMode.EditOnFocus;
        var status = _displayModeEnabled
            ? "Main editor switched to Display mode."
            : "Main editor switched to EditOnFocus mode.";
        UpdateDisplayPreview(status);
    }

    /// <summary>Makes sure text is selected, runs an editing action and updates the preview.</summary>
    /// <param name="action">The change to make to the editor.</param>
    /// <param name="status">The status message to show.</param>
    private void ApplySelectionAction(Action<RichTextBoxControl> action, string status)
    {
        var richTextBox = DemoRichTextBox;
        if (richTextBox is null)
        {
            return;
        }

        EnsureDemoSelection(richTextBox);
        action(richTextBox);
        UpdateDisplayPreview(status);
    }

    /// <summary>Copies the editor's HTML to the preview box, if both exist, and shows a status message.</summary>
    /// <param name="status">The status message to show.</param>
    private void UpdateDisplayPreview(string status)
    {
        var source = DemoRichTextBox;
        var display = DisplayRichTextBox;
        if (source is null || display is null)
        {
            UpdateStatus(status);
            return;
        }

        display.SetHtml(source.Html);
        display.Select(0, 0);
        UpdateStatus(status);
    }

    /// <summary>Shows a message on the status line with the edit mode and the plain text and HTML lengths.</summary>
    /// <param name="status">The message to show.</param>
    private void UpdateStatus(string status)
    {
        var richTextBox = DemoRichTextBox;
        var plainLength = richTextBox?.PlainText.Length ?? 0;
        var htmlLength = richTextBox?.Html.Length ?? 0;
        var mode = richTextBox?.EditMode.ToString() ?? "Unavailable";
        var statusTextBlock = RichTextStatusTextBlock;
        if (statusTextBlock is null)
        {
            return;
        }

        statusTextBlock.Text = $"Status: {status} Mode={mode}; Plain={plainLength} chars; HTML={htmlLength} chars.";
    }
}
