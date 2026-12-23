// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
#if REACTIVELIST_REACTIVE
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks paragraph styles, list numbers, sections and page regions can be edited.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextBoxSectionEditingTests
{
    /// <summary>Two paragraphs.</summary>
    private const string TwoParagraphs = "<p>One</p><p>Two</p>";

    /// <summary>The name of a paragraph style.</summary>
    private const string StyleName = "Quote";

    /// <summary>The look of a paragraph style.</summary>
    private const string StyleCss = "color:red";

    /// <summary>The identifier of the section.</summary>
    private const string SectionId = "wide";

    /// <summary>The first number of a restarted list.</summary>
    private const int RestartedNumber = 5;

    /// <summary>The size of the section's pages.</summary>
    private static readonly Size PageSize = new(600, 300);

    /// <summary>The space around the text of the section's pages.</summary>
    private static readonly Thickness PagePadding = new(10, 20, 30, 40);

    /// <summary>Checks a style is added to every selected paragraph, and can be undone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParagraphStyle_IsAppliedToTheSelection()
    {
        var editor = CreateEditor(TwoParagraphs);
        var before = editor.Document.Text;
        editor.SelectAll();
        editor.ApplyParagraphStyle(StyleName, StyleCss);
        await Assert.That(editor.Document.Text).IsEqualTo("<p data-docx-style=\"Quote\" style=\";color:red\">One</p><p data-docx-style=\"Quote\" style=\";color:red\">Two</p>");
        editor.Undo();
        await Assert.That(editor.Document.Text).IsEqualTo(before);
        await Assert.That(() => editor.ApplyParagraphStyle(" ", string.Empty)).Throws<ArgumentException>();
        await Assert.That(() => editor.ApplyParagraphStyle(StyleName, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks numbered items count on from the new number, and other paragraphs are left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RestartedNumbering_CountsOn()
    {
        var editor = CreateEditor("<p>Intro</p><ol><li>One</li><li>Two</li></ol><ul><li>Dot</li></ul>");
        editor.SelectAll();
        editor.RestartNumbering(RestartedNumber);
        await Assert.That(editor.Document.Text).Contains("<li value=\"5\">One</li><li value=\"6\">Two</li>");
        await Assert.That(editor.Document.Text).Contains("<li>Dot</li>");
        await Assert.That(() => editor.RestartNumbering(0)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks the selected paragraphs move into a section that keeps its page size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Section_HoldsTheSelectedParagraphs()
    {
        var editor = CreateEditor(TwoParagraphs);
        editor.SelectAll();
        editor.CreateSection(SectionId, PageSize, PagePadding);
        await Assert.That(editor.Document.Text).Contains("data-page-width=\"600\" data-page-height=\"300\" data-page-padding=\"10,20,30,40\"><p>One</p><p>Two</p></section>");
        await Assert.That(() => editor.CreateSection(SectionId, PageSize, PagePadding)).Throws<ArgumentException>();
        await Assert.That(() => editor.CreateSection("empty", default, PagePadding)).Throws<ArgumentException>();
        await Assert.That(() => editor.CreateSection(string.Empty, PageSize, PagePadding)).Throws<ArgumentException>();
    }

    /// <summary>Checks a section cannot be made from paragraphs in different places.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParagraphsInDifferentPlaces_CannotBecomeASection()
    {
        var editor = CreateEditor("<p>One</p><div><p>Two</p></div>");
        editor.SelectAll();
        await Assert.That(() => editor.CreateSection(SectionId, PageSize, PagePadding)).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a new page region replaces only the one for the same place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageRegion_ReplacesTheSameRegion()
    {
        var editor = CreateEditor(TwoParagraphs);
        editor.SetPageRegion("Old header");
        editor.SetPageRegion("Footer", isFooter: true);
        editor.SetPageRegion("Section header", isFooter: false, SectionId);
        editor.SetPageRegion("First header", isFooter: false, null, "first");
        editor.SetPageRegion("New header");
        var text = editor.Document.Text;
        await Assert.That(text).DoesNotContain("Old header");
        await Assert.That(text).Contains(">New header</template>");
        await Assert.That(text).Contains(">Footer</template>");
        await Assert.That(text).Contains(">Section header</template>");
        await Assert.That(text).Contains(">First header</template>");
        await Assert.That(() => editor.SetPageRegion("Last", isFooter: false, null, "last")).Throws<ArgumentException>();
        await Assert.That(() => editor.SetPageRegion(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks none of the edits change a document that is read only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadOnlyDocument_IsNotEdited()
    {
        var editor = CreateEditor(TwoParagraphs);
        editor.SelectAll();
        editor.IsReadOnly = true;
        var before = editor.Document.Text;
        editor.ApplyParagraphStyle(StyleName, StyleCss);
        editor.RestartNumbering(RestartedNumber);
        editor.CreateSection(SectionId, PageSize, PagePadding);
        editor.SetPageRegion("Header");
        await Assert.That(editor.Document.Text).IsEqualTo(before);
    }

    /// <summary>Creates an editor.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The editor.</returns>
    private static RichTextBox CreateEditor(string html)
    {
        var editor = new RichTextBox();
        editor.SetHtml(html);
        return editor;
    }
}
