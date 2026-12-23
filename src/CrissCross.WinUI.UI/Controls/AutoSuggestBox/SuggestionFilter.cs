// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects the suggestions that fit a search text.</summary>
internal static class SuggestionFilter
{
    /// <summary>Gets the items whose text contains every word of the search text. Case is ignored.</summary>
    /// <param name="items">All items.</param>
    /// <param name="text">The search text, with spaces between its words.</param>
    /// <param name="getText">Gets the text of an item.</param>
    /// <returns>The items that fit, in their original order. An empty search text returns the original list.</returns>
    internal static IList Filter(IList items, string text, Func<object, string> getText)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return items;
        }

        var matches = new List<object>();
        for (var i = 0; i < items.Count; i++)
        {
            if (items[i] is not { } item || !ContainsAll(getText(item), words))
            {
                continue;
            }

            matches.Add(item);
        }

        return matches;
    }

    /// <summary>Checks whether a text contains all words.</summary>
    /// <param name="text">The text.</param>
    /// <param name="words">The words.</param>
    /// <returns>True if the text contains each word; otherwise, false.</returns>
    private static bool ContainsAll(string text, string[] words)
    {
        foreach (var word in words)
        {
            if (!text.Contains(word, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }
}
