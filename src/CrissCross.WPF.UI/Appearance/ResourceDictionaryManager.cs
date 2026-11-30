// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Finds or replaces the app's merged resource dictionaries for one library.</summary>
/// <param name="searchNamespace">The lower-case assembly name fragment that must occur in a matching dictionary URI.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="ResourceDictionaryManager"/> class.
/// </remarks>
internal sealed class ResourceDictionaryManager(string searchNamespace)
{
    /// <summary>Gets the assembly name fragment used to filter resource dictionaries.</summary>
    internal string SearchNamespace { get; } = searchNamespace;

    /// <summary>Checks the app's merged dictionaries and their immediate children for a match.</summary>
    /// <param name="resourceLookup">The fragment to find in the dictionary URI. The search ignores case and surrounding spaces.</param>
    /// <returns><c>true</c> if the search finds a matching dictionary; otherwise, <c>false</c>.</returns>
    internal bool HasDictionary(string resourceLookup) => GetDictionary(resourceLookup) is not null;

    /// <summary>Searches the app's merged dictionaries and their immediate children.</summary>
    /// <param name="resourceLookup">The fragment to find in the dictionary URI. The search ignores case and surrounding spaces.</param>
    /// <returns>The first matching dictionary, or <see langword="null"/> if none match.</returns>
    internal ResourceDictionary? GetDictionary(string resourceLookup)
    {
        var applicationDictionaries = GetApplicationMergedDictionaries();

        if (applicationDictionaries.Count == 0)
        {
            return null;
        }

        resourceLookup = resourceLookup.ToLower().Trim();

        foreach (var dictionary in applicationDictionaries)
        {
            if (IsMatchingDictionary(dictionary, resourceLookup))
            {
                return dictionary;
            }

            ResourceDictionary? mergedDictionary = null;
            foreach (var child in dictionary.MergedDictionaries)
            {
                if (!IsMatchingDictionary(child, resourceLookup))
                {
                    continue;
                }

                mergedDictionary = child;
                break;
            }

            if (mergedDictionary is not null)
            {
                return mergedDictionary;
            }
        }

        return null;
    }

    /// <summary>Replaces the first matching app dictionary, searching through nested merged dictionaries.</summary>
    /// <param name="resourceLookup">The fragment to find in the dictionary URI. The search ignores case and surrounding spaces.</param>
    /// <param name="newResourceUri">The source of the replacement dictionary. A null URI leaves resources unchanged.</param>
    /// <returns><c>true</c> if the method replaces a dictionary; otherwise, <c>false</c>.</returns>
    internal bool UpdateDictionary(string resourceLookup, Uri? newResourceUri)
    {
        var applicationDictionaries = UiApplication.Current.Resources.MergedDictionaries;

        if (applicationDictionaries.Count == 0 || newResourceUri is null)
        {
            return false;
        }

        resourceLookup = resourceLookup.ToLower().Trim();

        return TryUpdateDictionary(applicationDictionaries, resourceLookup, newResourceUri);
    }

    /// <summary>Returns the live collection of dictionaries merged into app resources.</summary>
    /// <returns>The collection held by the current WPF application.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Collection<ResourceDictionary> GetApplicationMergedDictionaries() =>
        UiApplication.Current.Resources.MergedDictionaries;

    /// <summary>Determines whether the dictionary source matches the lookup.</summary>
    /// <param name="dictionary">The resource dictionary.</param>
    /// <param name="resourceLookup">The resource lookup text.</param>
    /// <returns><c>true</c> if the dictionary matches; otherwise, <c>false</c>.</returns>
    private bool IsMatchingDictionary(ResourceDictionary? dictionary, string resourceLookup)
    {
        var sourceUri = dictionary?.Source?.ToString().ToLower().Trim();
        return sourceUri?.Contains(SearchNamespace) == true && sourceUri.Contains(resourceLookup);
    }

    /// <summary>Updates the first matching dictionary in the collection.</summary>
    /// <param name="dictionaries">The dictionaries to inspect.</param>
    /// <param name="resourceLookup">The resource lookup text.</param>
    /// <param name="newResourceUri">The replacement resource URI.</param>
    /// <returns><c>true</c> if a dictionary was updated; otherwise, <c>false</c>.</returns>
    private bool TryUpdateDictionary(
        Collection<ResourceDictionary> dictionaries,
        string resourceLookup,
        Uri newResourceUri)
    {
        for (var i = 0; i < dictionaries.Count; i++)
        {
            if (IsMatchingDictionary(dictionaries[i], resourceLookup))
            {
                dictionaries[i] = new() { Source = newResourceUri };
                return true;
            }

            if (TryUpdateDictionary(dictionaries[i].MergedDictionaries, resourceLookup, newResourceUri))
            {
                return true;
            }
        }

        return false;
    }
}
