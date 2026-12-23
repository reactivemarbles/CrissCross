// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks formatting against a document kept as one letter at a time.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextDocumentPropertyTests
{
    /// <summary>The most runs, or letters in a run.</summary>
    private const int Most = 5;

    /// <summary>The number of ways four formats can be combined.</summary>
    private const int Combinations = 16;

    /// <summary>The flag of bold letters.</summary>
    private const int BoldFlag = 1;

    /// <summary>The flag of italic letters.</summary>
    private const int ItalicFlag = 2;

    /// <summary>The flag of underlined letters.</summary>
    private const int UnderlineFlag = 4;

    /// <summary>The flag of struck out letters.</summary>
    private const int StrikethroughFlag = 8;

    /// <summary>The formats in the order of their flags, with the element that turns each one on.</summary>
    private static readonly (TextFormatType Type, string Tag)[] Formats =
    [
        (TextFormatType.Bold, "b"),
        (TextFormatType.Italic, "i"),
        (TextFormatType.Underline, "u"),
        (TextFormatType.Strikethrough, "s"),
    ];

    /// <summary>Runs of text: the letters, the formats they have, and whether those are written as styles.</summary>
    private static readonly Gen<(string Text, int Flags, bool IsStyled)[]> Runs =
        Gen.Select(Gen.String[Gen.Char["ab<&\"é"], 1, Most], Gen.Int[0, Combinations - 1], Gen.Bool).Array[1, Most];

    /// <summary>Checks a toggled format changes the selected letters and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToggledFormat_ChangesTheSelectedLetters()
    {
        Gen.Select(Runs, Gen.Int[0, Most * Most], Gen.Int[1, Most * Most], Gen.Int[0, Formats.Length - 1])
            .Sample(static (runs, start, length, format) =>
            {
                var expected = GetLetters(runs);
                var document = new RichTextDocument();
                document.SetText(Write(runs));
                var isApplied = document.ToggleFormatting(start, length, Formats[format].Type);
                return isApplied == Toggle(expected, start, length, 1 << format) && ReadLetters(document) == Describe(expected);
            });
        await Assert.That(ReadLetters(CreateBold())).IsEqualTo("a1");
    }

    /// <summary>Toggles a format in the model.</summary>
    /// <param name="letters">The letters and their formats.</param>
    /// <param name="start">The first letter.</param>
    /// <param name="length">The number of letters.</param>
    /// <param name="flag">The format.</param>
    /// <returns>Whether the format was turned on.</returns>
    private static bool Toggle(List<(char Letter, int Flags)> letters, int start, int length, int flag)
    {
        var end = Math.Min(letters.Count, start + length);
        var isApplied = false;
        for (var index = start; index < end; index++)
        {
            isApplied |= (letters[index].Flags & flag) == 0;
        }

        for (var index = start; index < end; index++)
        {
            var (letter, flags) = letters[index];
            letters[index] = (letter, isApplied ? flags | flag : flags & ~flag);
        }

        return isApplied;
    }

    /// <summary>Lists the letters of the runs.</summary>
    /// <param name="runs">The runs.</param>
    /// <returns>The letters and their formats.</returns>
    private static List<(char Letter, int Flags)> GetLetters((string Text, int Flags, bool IsStyled)[] runs)
    {
        List<(char Letter, int Flags)> letters = [];
        foreach (var (text, flags, _) in runs)
        {
            foreach (var letter in text)
            {
                letters.Add((letter, flags));
            }
        }

        return letters;
    }

    /// <summary>Reads the letters of a document and their formats.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The letters.</returns>
    private static string ReadLetters(RichTextDocument document)
    {
        List<(char Letter, int Flags)> letters = [];
        foreach (var segment in document.Segments)
        {
            bool[] states = [segment.IsBold, segment.IsItalic, segment.IsUnderline, segment.IsStrikethrough];
            var flags = 0;
            for (var index = 0; index < states.Length; index++)
            {
                flags |= states[index] ? 1 << index : 0;
            }

            foreach (var letter in segment.Text)
            {
                letters.Add((letter, flags));
            }
        }

        return Describe(letters);
    }

    /// <summary>Writes letters and their formats in one line.</summary>
    /// <param name="letters">The letters.</param>
    /// <returns>The line.</returns>
    private static string Describe(List<(char Letter, int Flags)> letters)
    {
        var text = new StringBuilder();
        foreach (var (letter, flags) in letters)
        {
            _ = text.Append(letter).Append(flags);
        }

        return text.ToString();
    }

    /// <summary>Writes runs as HTML.</summary>
    /// <param name="runs">The runs.</param>
    /// <returns>The HTML.</returns>
    private static string Write((string Text, int Flags, bool IsStyled)[] runs)
    {
        var html = new StringBuilder();
        foreach (var (text, flags, isStyled) in runs)
        {
            var content = WebUtility.HtmlEncode(text);
            if (isStyled)
            {
                _ = html.Append($"<span style=\"{GetStyle(flags)}\">{content}</span>");
                continue;
            }

            for (var index = 0; index < Formats.Length; index++)
            {
                var tag = Formats[index].Tag;
                content = (flags & (1 << index)) == 0 ? content : $"<{tag}>{content}</{tag}>";
            }

            _ = html.Append(content);
        }

        return html.ToString();
    }

    /// <summary>Writes formats as one style, with both decorations in one value.</summary>
    /// <param name="flags">The formats.</param>
    /// <returns>The style.</returns>
    private static string GetStyle(int flags)
    {
        var weight = (flags & BoldFlag) == 0 ? "normal" : "bold";
        var slant = (flags & ItalicFlag) == 0 ? "normal" : "italic";
        var underline = (flags & UnderlineFlag) == 0 ? string.Empty : "underline ";
        var line = (flags & StrikethroughFlag) == 0 ? string.Empty : "line-through";
        return $"font-weight:{weight};font-style:{slant};text-decoration:{underline}{line}";
    }

    /// <summary>Creates a document of one bold letter.</summary>
    /// <returns>The document.</returns>
    private static RichTextDocument CreateBold()
    {
        var document = new RichTextDocument();
        document.SetText("<b>a</b>");
        return document;
    }
}
