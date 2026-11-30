// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Net;
using System.Text;
using AngleSharp.Html.Parser;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reads and writes HTML in the format that the rich text box exchanges through the clipboard.</summary>
internal static class HtmlClipboardUtilities
{
    /// <summary>HTML line-break element used for plain-text line endings.</summary>
    private const string HtmlLineBreak = "<br />";

    /// <summary>Cached Windows HTML Clipboard header format.</summary>
    private static readonly CompositeFormat ClipboardHeaderFormat = CompositeFormat.Parse(
        "Version:1.0\r\nStartHTML:{0:D10}\r\nEndHTML:{1:D10}\r\nStartFragment:{2:D10}\r\nEndFragment:{3:D10}\r\n");

    /// <summary>Extracts the copied fragment from clipboard HTML. A fragment is the part of the page that the user selected.</summary>
    /// <remarks>
    /// The fragment comment markers are used first. Without them, the byte offsets in the Windows HTML Clipboard header are used.
    /// When neither is usable, the whole input is the fragment.
    /// When the input contains a style element, the styles are applied to the fragment and the result is normalized.
    /// </remarks>
    /// <param name="html">The HTML read from the clipboard, with or without a header.</param>
    /// <returns>The fragment, or an empty string when <paramref name="html"/> is empty or white space.</returns>
    internal static string ExtractFragment(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        const string startMarker = "<!--StartFragment-->";
        const string endMarker = "<!--EndFragment-->";
        var startMarkerIndex = html.IndexOf(startMarker, StringComparison.OrdinalIgnoreCase);
        if (
            startMarkerIndex >= 0
            && html.IndexOf(endMarker, startMarkerIndex + startMarker.Length, StringComparison.OrdinalIgnoreCase)
                is var endMarkerIndex
            && endMarkerIndex >= startMarkerIndex + startMarker.Length)
        {
            startMarkerIndex += startMarker.Length;
            return PreserveDocumentStyles(html, html[startMarkerIndex..endMarkerIndex]);
        }

        var start = GetFragmentIndex(html, "StartFragment:");
        var end = GetFragmentIndex(html, "EndFragment:");
        var bytes = Encoding.UTF8.GetBytes(html);
        var fragment = start >= 0 && end >= start && end <= bytes.Length
            ? Encoding.UTF8.GetString(bytes, start, end - start)
            : html;
        return PreserveDocumentStyles(html, fragment);
    }

    /// <summary>Wraps an HTML fragment in the Windows HTML Clipboard Format envelope.</summary>
    /// <param name="fragment">The HTML fragment to wrap.</param>
    /// <returns>A header with UTF-8 byte offsets, followed by an HTML document that contains the marked fragment.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fragment"/> is <see langword="null"/>.</exception>
    internal static string CreateClipboardHtml(string fragment)
    {
        ArgumentNullException.ThrowIfNull(fragment);

        const string startMarker = "<!--StartFragment-->";
        const string endMarker = "<!--EndFragment-->";
        var body = $"<html><body>{startMarker}{fragment}{endMarker}</body></html>";
        var emptyHeader = string.Format(CultureInfo.InvariantCulture, ClipboardHeaderFormat, 0, 0, 0, 0);
        var startHtml = Encoding.UTF8.GetByteCount(emptyHeader);
        var startFragment = startHtml + Encoding.UTF8.GetByteCount($"<html><body>{startMarker}");
        var endFragment = startFragment + Encoding.UTF8.GetByteCount(fragment);
        var endHtml = startHtml + Encoding.UTF8.GetByteCount(body);
        var header = string.Format(
            CultureInfo.InvariantCulture,
            ClipboardHeaderFormat,
            startHtml,
            endHtml,
            startFragment,
            endFragment);
        return header + body;
    }

    /// <summary>Converts plain text to HTML. Special characters are encoded and each line ending becomes a line break element.</summary>
    /// <param name="text">The plain text. May be <see langword="null"/>.</param>
    /// <returns>The HTML, or an empty string when <paramref name="text"/> is <see langword="null"/> or empty.</returns>
    internal static string EncodePlainText(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var encoded = WebUtility.HtmlEncode(text);
        return encoded
            .Replace("\r\n", HtmlLineBreak, StringComparison.Ordinal)
            .Replace("\n", HtmlLineBreak, StringComparison.Ordinal)
            .Replace("\r", HtmlLineBreak, StringComparison.Ordinal);
    }

    /// <summary>Reads the number that follows a field name in the clipboard header.</summary>
    /// <param name="html">The clipboard HTML, including its header.</param>
    /// <param name="marker">The field name to find, including the colon. The search ignores case.</param>
    /// <returns>The byte offset, or -1 when the field is missing or its value is not a valid number.</returns>
    private static int GetFragmentIndex(string html, string marker)
    {
        var markerIndex = html.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (markerIndex < 0)
        {
            return -1;
        }

        var indexStart = markerIndex + marker.Length;
        var indexEnd = indexStart;
        while (indexEnd < html.Length && char.IsDigit(html[indexEnd]))
        {
            indexEnd++;
        }

        return indexEnd > indexStart
            && int.TryParse(
                html[indexStart..indexEnd],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value)
            ? value
            : -1;
    }

    /// <summary>Inlines stylesheet declarations that live outside a clipboard fragment.</summary>
    /// <param name="payload">The complete clipboard envelope.</param>
    /// <param name="fragment">The selected fragment.</param>
    /// <returns>The normalized fragment with supported class formatting, or the unchanged fragment when the envelope has no style element.</returns>
    private static string PreserveDocumentStyles(string payload, string fragment)
    {
        if (!payload.Contains("<style", StringComparison.OrdinalIgnoreCase))
        {
            return fragment;
        }

        var document = new HtmlParser().ParseDocument(payload);
        var styles = new StringBuilder();
        foreach (var element in document.QuerySelectorAll("style"))
        {
            _ = styles.Append(element.OuterHtml);
        }

        _ = styles.Append(fragment);
        return HtmlDocumentNormalizer.Normalize(styles.ToString(), normalizeWhitespace: true);
    }
}
