// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reads the page size, margins, headers and footers of document sections. None of these add positions to the body text.</summary>
internal static class RichDocumentStructure
{
    /// <summary>The section identifier attribute.</summary>
    private const string SectionIdentifierAttribute = "data-section-id";

    /// <summary>The number of margin values.</summary>
    private const int MarginValueCount = 4;

    /// <summary>Checks that a page size and its margins leave a printable area.</summary>
    /// <param name="size">The page size. Width and height must be finite and above 0.</param>
    /// <param name="padding">The margins. Each must be finite and 0 or more, and opposite margins must total less than the page width or height.</param>
    /// <exception cref="ArgumentOutOfRangeException">The page size or the margins break the rules for <paramref name="size"/> or <paramref name="padding"/>.</exception>
    internal static void ValidateGeometry(Size size, in Thickness padding)
    {
        if (!double.IsFinite(size.Width) || !double.IsFinite(size.Height) || size.Width <= 0 || size.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        if (IsValidPadding(padding, size))
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(padding));
    }

    /// <summary>Splits a document into sections that cover its body text. Content outside a section element gets the default page settings.</summary>
    /// <param name="html">The document HTML.</param>
    /// <param name="size">The default page size.</param>
    /// <param name="padding">The default margins.</param>
    /// <returns>The sections in document order. There is always at least one.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The default or a section page size or margin leaves no valid printable area.</exception>
    /// <exception cref="FormatException">A section page size or margin attribute cannot be read.</exception>
    /// <remarks>Only <c>section</c> elements with a <c>data-section-id</c> attribute that are not inside another such element start a section.</remarks>
    internal static List<Section> ReadSections(string html, Size size, in Thickness padding)
    {
        ValidateGeometry(size, padding);
        var document = new HtmlParser(new HtmlParserOptions { IsKeepingSourceReferences = true }).ParseDocument(html);
        var sections = new List<Section>();
        var rangeEnd = 0;
        foreach (var element in document.QuerySelectorAll("section[data-section-id]"))
        {
            if (element.SourceReference is not { } source || element.ParentElement?.Closest("section[data-section-id]") is not null)
            {
                continue;
            }

            var start = HtmlTextProjection.Create(html[..source.Position.Index]).Length;
            if (start > rangeEnd)
            {
                sections.Add(CreateSection(document, string.Empty, rangeEnd, start, size, padding));
            }

            var sectionSize = new Size(ReadNumber(element, "data-page-width", size.Width), ReadNumber(element, "data-page-height", size.Height));
            var sectionPadding = ReadPadding(element.GetAttribute("data-page-padding"), padding);
            ValidateGeometry(sectionSize, sectionPadding);
            rangeEnd = start + HtmlTextProjection.Create(element.InnerHtml).Length;
            sections.Add(CreateSection(document, element.GetAttribute(SectionIdentifierAttribute) ?? string.Empty, start, rangeEnd, sectionSize, sectionPadding));
        }

        var length = HtmlTextProjection.Create(html).Length;
        if (rangeEnd < length || sections.Count == 0)
        {
            sections.Add(CreateSection(document, string.Empty, rangeEnd, length, size, padding));
        }

        return sections;
    }

    /// <summary>Checks finite nonnegative margins and positive content dimensions.</summary>
    /// <param name="padding">The margins.</param>
    /// <param name="size">The paper size.</param>
    /// <returns>Whether the margins are valid.</returns>
    private static bool IsValidPadding(in Thickness padding, Size size) =>
        IsNonnegative(padding.Left) && IsNonnegative(padding.Top) && IsNonnegative(padding.Right) && IsNonnegative(padding.Bottom)
        && padding.Left + padding.Right < size.Width && padding.Top + padding.Bottom < size.Height;

    /// <summary>Checks a margin.</summary>
    /// <param name="value">The margin.</param>
    /// <returns>Whether the margin is finite and nonnegative.</returns>
    private static bool IsNonnegative(double value) => double.IsFinite(value) && value >= 0;

    /// <summary>Creates a section and reads its header and footer, which repeat on its pages.</summary>
    /// <param name="document">The parsed source.</param>
    /// <param name="id">The section identifier. It is empty for content outside a section element.</param>
    /// <param name="start">The first body text position.</param>
    /// <param name="end">The body text position just after the section.</param>
    /// <param name="size">The page size.</param>
    /// <param name="padding">The margins.</param>
    /// <returns>The section.</returns>
    private static Section CreateSection(IDocument document, string id, int start, int end, Size size, in Thickness padding) =>
        new(start, end, size, padding, RichPageRegion.Read(document, id, "header"), RichPageRegion.Read(document, id, "footer"));

    /// <summary>Reads a page size value from a section attribute, using invariant culture number format.</summary>
    /// <param name="element">The section element.</param>
    /// <param name="attribute">The attribute name.</param>
    /// <param name="fallback">The value to use when the attribute is missing.</param>
    /// <returns>The attribute value or <paramref name="fallback"/>.</returns>
    /// <exception cref="FormatException">The attribute is not a finite number above 0.</exception>
    private static double ReadNumber(IElement element, string attribute, double fallback)
    {
        var value = element.GetAttribute(attribute);
        if (value is null)
        {
            return fallback;
        }

        return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) && number > 0
            ? number
            : throw new FormatException($"Invalid section geometry: {attribute}.");
    }

    /// <summary>Reads comma separated left, top, right and bottom margins, using invariant culture number format.</summary>
    /// <param name="value">The margin attribute text, or <see langword="null"/> when the attribute is missing.</param>
    /// <param name="fallback">The margins to use when <paramref name="value"/> is <see langword="null"/>.</param>
    /// <returns>The margins.</returns>
    /// <exception cref="FormatException">The text does not hold exactly four values, or a value is not a number.</exception>
    private static Thickness ReadPadding(string? value, in Thickness fallback)
    {
        if (value is null)
        {
            return fallback;
        }

        var values = value.Split(',');
        if (values.Length != MarginValueCount)
        {
            throw new FormatException("Section padding requires left, top, right, and bottom values.");
        }

        return new(
            double.Parse(values[0], CultureInfo.InvariantCulture),
            double.Parse(values[1], CultureInfo.InvariantCulture),
            double.Parse(values[2], CultureInfo.InvariantCulture),
            double.Parse(values[3], CultureInfo.InvariantCulture));
    }

    /// <summary>A printable section and the body text range that it covers.</summary>
    /// <param name="Start">The first body text position.</param>
    /// <param name="End">The body text position just after the section.</param>
    /// <param name="Size">The page size.</param>
    /// <param name="Padding">The page margins.</param>
    /// <param name="Header">The header that repeats on the pages of the section.</param>
    /// <param name="Footer">The footer that repeats on the pages of the section.</param>
    internal sealed record Section(int Start, int End, Size Size, Thickness Padding, RichPageRegion Header, RichPageRegion Footer);
}
