// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The text to show for a string with an access key, and the position of the key.</summary>
/// <param name="Text">The text without the marker.</param>
/// <param name="KeyIndex">The position of the access key in the text, or -1 without a key.</param>
internal readonly record struct AccessTextParts(string Text, int KeyIndex)
{
    /// <summary>The character that marks the access key.</summary>
    private const char Marker = '_';

    /// <summary>Gets the access key, or an empty string without a key.</summary>
    internal string Key => KeyIndex < 0 ? string.Empty : Text[KeyIndex].ToString().ToUpperInvariant();

    /// <summary>Finds the access key in a string. The character after the first underscore is the key. Two underscores stand for one. A later single underscore is text.</summary>
    /// <param name="text">The string.</param>
    /// <returns>The text to show and the position of its key.</returns>
    internal static AccessTextParts Parse(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new(string.Empty, -1);
        }

        if (!text.Contains(Marker))
        {
            return new(text, -1);
        }

        var builder = new StringBuilder(text.Length);
        var keyIndex = -1;
        var isMarked = false;
        foreach (var character in text)
        {
            if (character == Marker && !isMarked)
            {
                isMarked = true;
                continue;
            }

            if (isMarked && character != Marker)
            {
                MarkCharacter(builder, ref keyIndex);
            }

            _ = builder.Append(character);
            isMarked = false;
        }

        if (isMarked)
        {
            _ = builder.Append(Marker);
        }

        return new(builder.ToString(), keyIndex);
    }

    /// <summary>Handles a single underscore. The first one marks the access key, and a later one is text.</summary>
    /// <param name="builder">The text so far.</param>
    /// <param name="keyIndex">The position of the access key, or -1 when there is none yet.</param>
    private static void MarkCharacter(StringBuilder builder, ref int keyIndex)
    {
        if (keyIndex < 0)
        {
            keyIndex = builder.Length;
            return;
        }

        _ = builder.Append(Marker);
    }
}
