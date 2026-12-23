// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes random HTML documents, with sensible and senseless values.</summary>
internal static class HtmlDocuments
{
    /// <summary>The most elements in one document.</summary>
    private const int MostElements = 6;

    /// <summary>The elements a document is made from.</summary>
    private static readonly Gen<string> Tags = Gen.OneOf(
        Gen.OneOf("p", "div", "span", "a", "b", "u", "s", "font", "h1", "h6", "h7", "hr", "br", "img", "sup", "sub"),
        Gen.OneOf("ol", "ul", "li", "table", "colgroup", "col", "tr", "td", "th", "script", "style", "template", "pre", "section"));

    /// <summary>The attributes an element may have.</summary>
    private static readonly Gen<string> Attributes = Gen.OneOf("align", "width", "height", "start", "value", "rowspan", "colspan", "face", "color", "href", "src", "alt");

    /// <summary>The style properties an element may have.</summary>
    private static readonly Gen<string> Properties = Gen.OneOf(
        Gen.OneOf("text-align", "width", "font-size", "font-family", "font-weight", "color", "background", "text-decoration", "font-style"),
        Gen.OneOf("break-before", "break-after", "page-break-before", "page-break-after", "border", "border-width", "padding", "vertical-align", string.Empty));

    /// <summary>The values of attributes and style properties.</summary>
    private static readonly Gen<string> Values = Gen.OneOf(
        Gen.OneOf(string.Empty, " ", "'", "0", "1", "3", "-1", "99", "2147483647", "1e308", "NaN", "50%", "12px", "1em", "left", "right", "center", "justify"),
        Gen.OneOf("bold", "red", "#12", "#80FF0000", "rgb(1,2,3)", "rgb(", "page", "always", "\u00a0", "solid 1px red", "left,right", "a:b"),
        Gen.OneOf("Arial, serif", ",", "#", "a#b", "fonts:a#b", "avares://a/b#", "//9.", "super", "sub", "italic", "underline", "line-through"),
        Gen.String[0, MostElements]);

    /// <summary>Gets documents of nested and neighboring elements.</summary>
    internal static Gen<string> Any { get; } = Gen.Select(Tags, Attributes, Values, Properties, Values, Gen.Bool).Array[1, MostElements].Select(Write);

    /// <summary>Writes a document.</summary>
    /// <param name="elements">The elements, with an attribute, a style, and whether the next element goes inside.</param>
    /// <returns>The document.</returns>
    private static string Write((string Tag, string Attribute, string Value, string Property, string Setting, bool IsOpen)[] elements)
    {
        var html = new StringBuilder();
        foreach (var (tag, attribute, value, property, setting, isOpen) in elements)
        {
            var end = isOpen ? string.Empty : $"</{tag}>";
            _ = html.Append($"<{tag} {attribute}=\"{Escape(value)}\" style=\"{property}:{Escape(setting)}\">x{end}");
        }

        return html.ToString();
    }

    /// <summary>Escapes a value for an attribute.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The escaped value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Escape(string value) => value.Replace("&", "&amp;", StringComparison.Ordinal).Replace("\"", "&quot;", StringComparison.Ordinal);
}
