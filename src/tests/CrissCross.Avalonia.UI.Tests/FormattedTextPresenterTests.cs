// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the view that draws a formatted document: its pictures, its links, and the positions of its text.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class FormattedTextPresenterTests
{
    /// <summary>The bytes of a small PNG picture, as Base64 text.</summary>
    private const string Png =
        "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAQSURBVBhXY/jPwPCfARkAAB7zAf+x9MCaAAAAAElFTkSuQmCC";

    /// <summary>The distance into a letter that is clicked.</summary>
    private const double InsideLetter = 0.5;

    /// <summary>Checks a picture held in the document itself is drawn, however its text is written.</summary>
    /// <param name="start">The text in front of the picture's bytes.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("data:image/png;base64,")]
    [Arguments("DATA:image/png;BASE64, ")]
    public async Task EmbeddedPicture_IsLoaded(string start)
    {
        const int Side = 2;
        var image = new FormattedTextPresenter().LoadUncachedImage(start + Png);
        await Assert.That(image!.Size).IsEqualTo(new(Side, Side));
    }

    /// <summary>Checks a source with no usable picture gives none, instead of closing the app.</summary>
    /// <param name="source">The source.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("data:image/png;base64")]
    [Arguments("data:image/png,abcd")]
    [Arguments("data:image/png;base64,")]
    [Arguments("data:image/png;base64,%20")]
    [Arguments("data:image/png;base64,!!!!")]
    [Arguments("data:image/png;base64,AAAA")]
    [Arguments("no-such-picture.png")]
    [Arguments("file:///no/such/picture.png")]
    [Arguments("avares://CrissCross.Avalonia.UI/no-such-picture.png")]
    [Arguments("avares://NoSuchAssembly/picture.png")]
    [Arguments("ftp://example.com/picture.png")]
    [Arguments("mailto:someone")]
    [Arguments("https://example.com/picture.png")]
    public async Task UnusablePicture_IsLeftOut(string source) =>
        await Assert.That(new FormattedTextPresenter().LoadUncachedImage(source)).IsNull();

    /// <summary>Checks picture files are loaded by path and by address, and a file that is not a picture is left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PictureFile_IsLoaded()
    {
        var folder = Directory.CreateTempSubdirectory("crisscross-pictures-");
        try
        {
            var picture = Path.Combine(folder.FullName, "picture.png");
            var text = Path.Combine(folder.FullName, "text.png");
            await File.WriteAllBytesAsync(picture, Convert.FromBase64String(Png));
            await File.WriteAllTextAsync(text, "not a picture");
            var presenter = new FormattedTextPresenter();

            await Assert.That(presenter.LoadUncachedImage(picture)).IsNotNull();
            await Assert.That(presenter.LoadUncachedImage(new Uri(picture).AbsoluteUri)).IsNotNull();
            await Assert.That(presenter.LoadUncachedImage(text)).IsNull();
            await Assert.That(presenter.LoadUncachedImage(folder.FullName)).IsNull();
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>Checks a loader that fails leaves the picture out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FailedDownload_IsLeftOut()
    {
        var presenter = new FormattedTextPresenter { IsRemoteImageLoadingEnabled = true, RemoteImageLoader = static _ => throw new HttpRequestException("There is no network.") };
        await Assert.That(presenter.LoadUncachedImage("https://example.com/picture.png")).IsNull();
    }

    /// <summary>Checks a click on a link raises its address, in a paragraph and in a table, and other clicks do not.</summary>
    /// <param name="html">A document with a link.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("plain <a href=\"https://example.com/\">link</a>")]
    [Arguments("<table><tr><td>plain</td><td><a href=\"https://example.com/\">link</a></td></tr></table>")]
    public async Task Click_OpensTheLink(string html)
    {
        var addresses = new List<string>();
        var presenter = new FormattedTextPresenter { Document = CreateDocument(html), Background = Brushes.White };
        presenter.HyperlinkActivated += (_, args) => addresses.Add(args.NavigationUri);
        using var host = new ControlHost(presenter);
        var text = presenter.Document!.PlainText;
        var link = GetLetterPoint(host, presenter, text.IndexOf("link", StringComparison.Ordinal));

        Click(host, GetLetterPoint(host, presenter, text.IndexOf("plain", StringComparison.Ordinal)), MouseButton.Left);
        Click(host, link, MouseButton.Right);
        await Assert.That(addresses).IsEmpty();

        Click(host, link, MouseButton.Left);
        await Assert.That(addresses).Count().IsEqualTo(1);
        await Assert.That(addresses[0]).IsEqualTo("https://example.com/");
    }

    /// <summary>Checks a point on any letter finds that letter, wherever paragraphs, lists and tables put it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointOnALetter_FindsTheLetter()
    {
        var word = Gen.String[Gen.Char['a', 'z'], 1, 6];
        var row = word.Array[2].Select(static cells => $"<tr><td>{cells[0]}</td><td>{cells[1]}</td></tr>");
        var block = Gen.OneOf(
            word.Select(static text => $"<p>{text}</p>"),
            word.Select(static text => $"<p style=\"text-align:right\">{text} <b>{text}</b></p>"),
            word.Select(static text => $"<li>{text}</li>").Array[1, 3].Select(static items => $"<ol>{string.Concat(items)}</ol>"),
            row.Array[1, 3].Select(static rows => $"<table>{string.Concat(rows)}</table>"));
        await Assert.That(() => block.Array[1, 4].Sample(
            static blocks =>
            {
                var presenter = new FormattedTextPresenter { Document = CreateDocument(string.Concat(blocks)), TextWrapping = TextWrapping.Wrap };
                using var host = new ControlHost(presenter);
                var text = presenter.Document!.PlainText;
                for (var index = 0; index < text.Length; index++)
                {
                    if (char.IsAsciiLetter(text[index]) && presenter.GetDocumentPosition(GetLetterPoint(presenter, index)) != index)
                    {
                        return false;
                    }
                }

                return true;
            },
            threads: 1)).ThrowsNothing();
    }

    /// <summary>Creates a document.</summary>
    /// <param name="html">The content.</param>
    /// <returns>The document.</returns>
    private static FlowDocument CreateDocument(string html)
    {
        var document = new FlowDocument();
        document.SetText(html);
        return document;
    }

    /// <summary>Finds a point on the left side of a letter.</summary>
    /// <param name="presenter">The view.</param>
    /// <param name="offset">The position of the letter in the document.</param>
    /// <returns>The point on the view.</returns>
    private static Point GetLetterPoint(FormattedTextPresenter presenter, int offset)
    {
        var caret = presenter.GetDocumentCaretRect(offset);
        return new(caret.X + InsideLetter, caret.Center.Y);
    }

    /// <summary>Finds a point on the left side of a letter.</summary>
    /// <param name="host">The window.</param>
    /// <param name="presenter">The view.</param>
    /// <param name="offset">The position of the letter in the document.</param>
    /// <returns>The point on the window.</returns>
    private static Point GetLetterPoint(ControlHost host, FormattedTextPresenter presenter, int offset)
    {
        var point = GetLetterPoint(presenter, offset);
        return host.GetPosition(presenter, point.X, point.Y);
    }

    /// <summary>Presses and releases a mouse button.</summary>
    /// <param name="host">The window.</param>
    /// <param name="point">The point on the window.</param>
    /// <param name="button">The button.</param>
    private static void Click(ControlHost host, Point point, MouseButton button)
    {
        host.Window.MouseDown(point, button);
        host.Window.MouseUp(point, button);
    }
}
