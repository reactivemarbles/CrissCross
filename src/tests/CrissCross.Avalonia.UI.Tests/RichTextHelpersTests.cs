// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Helpers = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox.RichTextHelpers;
#else
using CrissCross.Avalonia.UI.Controls;
using Helpers = CrissCross.Avalonia.UI.Controls.RichTextBox.RichTextHelpers;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks which files, images and text the editor accepts.</summary>
public sealed class RichTextHelpersTests
{
    /// <summary>The name of a PNG file.</summary>
    private const string PngName = "a.png";

    /// <summary>Checks an image is read when its content matches its extension.</summary>
    /// <param name="path">The name of the file.</param>
    /// <param name="content">The start of the file, as Latin-1 text.</param>
    /// <param name="expected">The media type, or null when the file is refused.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PngName, "\u0089PNG\r\n\u001a\n", "image/png")]
    [Arguments("a.JPG", "\u00ff\u00d8\u00ff", "image/jpeg")]
    [Arguments("a.jpeg", "\u00ff\u00d8\u00ff", "image/jpeg")]
    [Arguments("a.gif", "GIF87a", "image/gif")]
    [Arguments("a.gif", "GIF89a", "image/gif")]
    [Arguments("a.bmp", "BM", "image/bmp")]
    [Arguments("a.webp", "RIFF....WEBP", "image/webp")]
    [Arguments(PngName, "GIF89a", null)]
    [Arguments("a.webp", "RIFF", null)]
    [Arguments("a.webp", "RIFX....WEBP", null)]
    [Arguments("a.webp", "RIFF....WAVE", null)]
    [Arguments("a.txt", "BM", null)]
    [Arguments(null, "BM", null)]
    public async Task Image_MatchesItsExtension(string? path, string content, string? expected)
    {
        var bytes = Encoding.Latin1.GetBytes(content);
        var uri = await Helpers.TryCreateImageDataUriAsync(() => Task.FromResult<Stream>(new MemoryStream(bytes)), path);
        await Assert.That(uri).IsEqualTo(expected is null ? null : $"data:{expected};base64,{Convert.ToBase64String(bytes)}");
    }

    /// <summary>Checks a file that cannot be read gives no image, and other problems are not hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadableImage_IsLeftOut()
    {
        Exception[] problems = [new IOException(), new UnauthorizedAccessException(), new InvalidOperationException(), new NotSupportedException(), new ArgumentException("No.")];
        foreach (var problem in problems)
        {
            await Assert.That(await Helpers.TryCreateImageDataUriAsync(() => Task.FromException<Stream>(problem), PngName)).IsNull();
        }

        await Assert.That(static () => Helpers.TryCreateImageDataUriAsync(static () => Task.FromException<Stream>(new TimeoutException()), PngName)).Throws<TimeoutException>();
    }

    /// <summary>Checks a text file is read up to its limit, whether or not its size is known first.</summary>
    /// <param name="content">The text.</param>
    /// <param name="size">The size the system reports, or null when it does not know.</param>
    /// <param name="expected">The text that is read, or null when the file is too large.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("abcd", 4, "abcd")]
    [Arguments("abcd", null, "abcd")]
    [Arguments("abcd", 5, null)]
    [Arguments("abcde", null, null)]
    [Arguments("", 0, "")]
    public async Task TextFile_IsReadUpToItsLimit(string content, int? size, string? expected)
    {
        const int limit = 4;
        var text = await Helpers.TryReadTextAsync(() => Task.FromResult((ulong?)size), () => Task.FromResult<Stream>(new MemoryStream(Encoding.UTF8.GetBytes(content))), limit);
        await Assert.That(text).IsEqualTo(expected);
    }

    /// <summary>Checks a text file that cannot be read gives no text, and other problems are not hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadableTextFile_IsLeftOut()
    {
        Exception[] problems = [new IOException(), new UnauthorizedAccessException()];
        foreach (var problem in problems)
        {
            await Assert.That(await Helpers.TryReadTextAsync(() => Task.FromException<ulong?>(problem), static () => Task.FromResult(Stream.Null), 1)).IsNull();
            await Assert.That(await Helpers.TryReadTextAsync(static () => Task.FromResult<ulong?>(null), () => Task.FromException<Stream>(problem), 1)).IsNull();
        }

        var other = Task.FromException<ulong?>(new TimeoutException());
        await Assert.That(() => Helpers.TryReadTextAsync(() => other, static () => Task.FromResult(Stream.Null), 1)).Throws<TimeoutException>();
    }

    /// <summary>Checks which image sources are accepted.</summary>
    /// <param name="source">The source.</param>
    /// <param name="expected">Whether it is accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, false)]
    [Arguments(" ", false)]
    [Arguments("data:image/png;base64,AQ==", true)]
    [Arguments("data:image/svg+xml,<svg/>", true)]
    [Arguments("data:image/png", false)]
    [Arguments("https://example.com/a.webp?size=2", true)]
    [Arguments("https://example.com/a.txt", false)]
    [Arguments("file:///pictures/a.gif", true)]
    [Arguments(" pictures/a.bmp ", true)]
    [Arguments("pictures/a", false)]
    public async Task ImageSource_IsAcceptedByItsType(string? source, bool expected) => await Assert.That(Helpers.IsSupportedImageSource(source)).IsEqualTo(expected);

    /// <summary>Checks which files are read as text.</summary>
    /// <param name="path">The name of the file.</param>
    /// <param name="expected">Whether it is text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a.TXT", true)]
    [Arguments("a.rtf", true)]
    [Arguments("a.exe", false)]
    [Arguments("a", false)]
    [Arguments(" ", false)]
    [Arguments(null, false)]
    public async Task TextFile_IsKnownByItsExtension(string? path, bool expected) => await Assert.That(Helpers.IsSupportedTextFilePath(path)).IsEqualTo(expected);

    /// <summary>Checks a missing path is not an image.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingPath_IsNotAnImage() => await Assert.That(Helpers.IsSupportedImagePath(null)).IsFalse();

    /// <summary>Checks each kind of formatting is noticed.</summary>
    /// <param name="html">The document.</param>
    /// <param name="expected">Whether its first piece has formatting.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a", false)]
    [Arguments("<b>a</b>", true)]
    [Arguments("<i>a</i>", true)]
    [Arguments("<u>a</u>", true)]
    [Arguments("<s>a</s>", true)]
    [Arguments("<font color='red'>a</font>", true)]
    [Arguments("<span style='background:red'>a</span>", true)]
    [Arguments("<span style='font-size:9px'>a</span>", true)]
    [Arguments("<font face='Arial'>a</font>", true)]
    [Arguments("<img src='a.png'>", true)]
    [Arguments("<p align='right'>a</p>", true)]
    public async Task Formatting_IsNoticed(string html, bool expected) => await Assert.That(Helpers.HasFormatting(HtmlContentParser.Parse(html)[0])).IsEqualTo(expected);

    /// <summary>Checks which commands of the menu are for formatting.</summary>
    /// <param name="header">The command.</param>
    /// <param name="expected">Whether it is for formatting.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Bold", true)]
    [Arguments("Italic", true)]
    [Arguments("Underline", true)]
    [Arguments("Strikethrough", true)]
    [Arguments("Font", true)]
    [Arguments("Font Size", true)]
    [Arguments("Foreground", true)]
    [Arguments("Highlight", true)]
    [Arguments("Paste", false)]
    [Arguments(null, false)]
    public async Task FormattingCommand_IsKnown(string? header, bool expected) => await Assert.That(Helpers.IsFormattingMenuHeader(header)).IsEqualTo(expected);

    /// <summary>Checks clipboard text is taken out of its HTML envelope.</summary>
    /// <param name="payload">The clipboard text.</param>
    /// <param name="expected">The text to paste.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "")]
    [Arguments(" ", "")]
    [Arguments("plain", "plain")]
    [Arguments("<html><body><!--StartFragment--><b>a</b><!--EndFragment--></body></html>", "<b>a</b>")]
    public async Task ClipboardText_LosesItsEnvelope(string? payload, string expected) => await Assert.That(Helpers.NormalizeClipboardText(payload)).IsEqualTo(expected);

    /// <summary>Checks a quote in an image source cannot end the attribute, and a missing control is ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageSource_CannotEndTheAttribute()
    {
        Helpers.SetAllowDrop(null, true);
        await Assert.That(Helpers.CreateImageHtml("a\" onload=\"b")).IsEqualTo("<img src=\"a%22 onload=%22b\" />");
    }
}
