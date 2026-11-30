// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Markdig;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Converts Markdown text for display in the rich text box.</summary>
internal static class MarkdownUtilities
{
    /// <summary>Converts Markdown to HTML.</summary>
    /// <param name="markdown">The Markdown text. May be <see langword="null"/>.</param>
    /// <returns>
    /// The HTML, or an empty string when <paramref name="markdown"/> is <see langword="null"/>, empty or white space.
    /// When conversion fails, the original text is returned unchanged.
    /// </returns>
    internal static string ToHtml(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return string.Empty;
        }

        try
        {
            return Markdown.ToHtml(markdown);
        }
        catch
        {
            return markdown;
        }
    }
}
