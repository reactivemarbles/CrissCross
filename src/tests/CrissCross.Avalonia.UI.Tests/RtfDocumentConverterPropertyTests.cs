// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using AngleSharp.Html.Parser;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks any RTF is read or refused, and text survives being written and read back.</summary>
public sealed class RtfDocumentConverterPropertyTests
{
    /// <summary>The number of documents to damage.</summary>
    private const int Iterations = 2_000;

    /// <summary>The most changes made to one document.</summary>
    private const int MostChanges = 6;

    /// <summary>The most characters in one paragraph.</summary>
    private const int LongestText = 20;

    /// <summary>A document that uses every part of the format the reader knows.</summary>
    private const string Document = "{\\rtf1\\ansi\\ansicpg1252\\deff0{\\fonttbl{\\f0 Calibri;}{\\f1 Arial;}}{\\colortbl;\\red255\\green0\\blue10;}"
        + "\\pard\\qc\\uc1\\b\\i\\ul\\strike\\super\\fs30\\cf1\\highlight1 A\\'e9\\u937?\\u-10179?\\u-8704?\\plain\\par "
        + "{\\field{\\*\\fldinst HYPERLINK \"https://example.com\"}{\\fldrslt link}}\\line\\page "
        + "{\\pict\\pngblip\\picwgoal150\\pichgoal300 89504e47}{\\pict\\jpegblip\\bin3 {\\}}"
        + "\\trowd\\trleft10\\clvmgf\\clmgf\\clbrdrt\\brdrs\\brdrw10\\brdrcf1\\cellx1000\\clmrg\\clcbpat1\\cellx2000\\intbl a\\cell b\\cell\\row "
        + "\\trowd\\trleft10\\clvmrg\\cellx1000\\cellx2000\\intbl\\cell{\\itap2 in\\nestcell{\\*\\nesttableprops\\trowd\\cellx500\\nestrow}}\\cell\\row\\pard end}";

    /// <summary>The pieces a damaged document may gain.</summary>
    private static readonly Gen<string> Pieces = Gen.OneOf(
        Gen.OneOf("{", "}", "\\", "\\'", "\\'4", "\\u", "\\u-10179 ", "\\u56832 ", "\\bin", "\\bin9 ", "\\uc0 ", "\\uc-1 "),
        Gen.OneOf("\\cell ", "\\row ", "\\nestrow ", "\\itap3 ", "\\itap0 ", "\\itap99 ", "\\trowd ", "\\intbl ", "\\clmrg", "\\clvmrg", "\\cellx5 ", "\\pard "),
        Gen.OneOf("\\fs-1 ", "\\cf9 ", "\\f-7 ", "\\red999", "\\page ", "\\par ", "\\~", "\\\n", "99999999999", "{\\field}", "{\\pict\\pngblip 8}", "{\\*\\x}"),
        Gen.Char.Select(static c => c.ToString()));

    /// <summary>The characters of a paragraph, from plain letters to pairs of surrogates.</summary>
    private static readonly Gen<string> Letters = Gen.OneOf(
        Gen.Char['!', '~'].Select(static c => c.ToString()),
        Gen.OneOf("\\", "{", "}", "'", "&", "<", "é", "€", "\u0081", "Ω", "中", "😀", "\u00ad", "\u2011", "—"),
        Gen.Int[0x10000, 0x10FFFF].Select(char.ConvertFromUtf32));

    /// <summary>Checks damaged documents are read, or refused with the documented exceptions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DamagedDocument_IsReadOrRefused()
    {
        await Assert.That(RtfDocumentConverter.ToHtml(Document)).Contains("https://example.com");
        Gen.Select(Gen.Select(Gen.Int[0, Document.Length], Gen.Int[0, MostChanges], Pieces).Array[1, MostChanges], Gen.Int[1, Document.Length], Gen.Bool)
            .Sample(
                static (changes, length, isCut) => IsReadOrRefused(Damage(changes, isCut ? length : Document.Length)),
                iter: Iterations);
    }

    /// <summary>Checks the text of every paragraph comes back unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_SurvivesTheRoundTrip()
    {
        var parser = new HtmlParser();
        Letters.Array[1, LongestText].Select(string.Concat).Array[1, MostChanges].Sample(texts =>
        {
            var html = string.Concat(Array.ConvertAll(texts, static text => $"<p>{WebUtility.HtmlEncode(text)}</p>"));
            var paragraphs = parser.ParseDocument(RtfDocumentConverter.ToHtml(RtfDocumentConverter.ToRtf(html))).QuerySelectorAll("p");
            List<string> found = [];
            foreach (var paragraph in paragraphs)
            {
                found.Add(paragraph.TextContent);
            }

            return found.SequenceEqual(texts);
        });
        await Assert.That(RtfDocumentConverter.ToHtml("{\\rtf1}")).IsEqualTo(string.Empty);
    }

    /// <summary>Replaces parts of the document.</summary>
    /// <param name="changes">Where to change it, how many characters to drop, and what to add.</param>
    /// <param name="length">Where to cut the document off.</param>
    /// <returns>The damaged document.</returns>
    private static string Damage((int Position, int Dropped, string Added)[] changes, int length)
    {
        var text = Document[..length];
        foreach (var (position, dropped, added) in changes)
        {
            var start = Math.Min(position, text.Length);
            text = string.Concat(text.AsSpan(0, start), added, text.AsSpan(Math.Min(start + dropped, text.Length)));
        }

        return text;
    }

    /// <summary>Reads a document.</summary>
    /// <param name="rtf">The document.</param>
    /// <returns>True when it was read or refused. Any other exception escapes.</returns>
    private static bool IsReadOrRefused(string rtf)
    {
        try
        {
            return RtfDocumentConverter.ToHtml(rtf) is not null;
        }
        catch (Exception exception) when (exception is FormatException or NotSupportedException)
        {
            return true;
        }
    }
}
