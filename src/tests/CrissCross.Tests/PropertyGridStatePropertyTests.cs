// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks searching, grouping and counting for any properties.</summary>
public sealed class PropertyGridStatePropertyTests
{
    /// <summary>The most properties.</summary>
    private const int MaximumProperties = 6;

    /// <summary>Generates properties with few names and categories, so that searches and groups overlap.</summary>
    private static readonly Gen<PropertyDescriptorModel> Property = Gen.Select(
        Gen.OneOf("width", "height"),
        Gen.OneOf(null, " ", "Layout", "layout"),
        Gen.OneOf<object?>(null, 1, true, "Wide"),
        Gen.OneOf<object?>(null, 1, true, "Wide"),
        Gen.Bool,
        Gen.Enum<ValidationSeverity>().Nullable(),
        static (key, category, value, original, readOnly, severity) => new PropertyDescriptorModel(key, "Extent", new()
        {
            Category = category,
            Value = value,
            OriginalValue = original,
            IsReadOnly = readOnly,
            ValidationMessages = severity is { } kind ? [new(null, null, "message", kind)] : null,
        }));

    /// <summary>Checks the visible properties, that groups hold each of them once, and that counts ignore the search.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_SearchesAndGroups()
    {
        var inputs = Gen.Select(Property.Array[0, MaximumProperties], Gen.OneOf(null, " ", "WID", " lay ", "general", "extent", "missing"), Gen.Bool);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (properties, search, committing) = input;
            var state = new PropertyGridState(properties, search, committing);
            var visible = Array.FindAll(properties, candidate => Matches(candidate, search?.Trim() ?? string.Empty));
            var modified = Array.FindAll(properties, static candidate => !Equals(candidate.Value, candidate.OriginalValue)).Length;
            var invalid = Array.FindAll(properties, static candidate => Array.Exists([.. candidate.ValidationMessages], static message => message.Severity == ValidationSeverity.Error)).Length;
            return state.VisibleDescriptors.SequenceEqual(visible)
                && HoldsEachOnce(state.Categories, visible)
                && state.ModifiedDescriptorCount == modified
                && state.InvalidDescriptorCount == invalid
                && state.CanCommit == (modified > 0 && invalid == 0 && !committing);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks that the groups have distinct names and hold the visible properties, in order, under their own category.</summary>
    /// <param name="groups">The groups.</param>
    /// <param name="visible">The visible properties.</param>
    /// <returns>Whether every visible property is in its group and nothing else is.</returns>
    private static bool HoldsEachOnce(IReadOnlyList<PropertyDescriptorGroup> groups, PropertyDescriptorModel[] visible)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        var grouped = 0;
        foreach (var group in groups)
        {
            if (!names.Add(group.Name) || !group.Descriptors.SequenceEqual(Array.FindAll(visible, candidate => candidate.Category == group.Name)))
            {
                return false;
            }

            grouped += group.Count;
        }

        return grouped == visible.Length;
    }

    /// <summary>Checks whether any text a property shows contains the search text.</summary>
    /// <param name="property">The property.</param>
    /// <param name="search">The trimmed search text.</param>
    /// <returns>Whether it matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Matches(PropertyDescriptorModel property, string search) =>
        Array.Exists(
            [property.Key, property.DisplayName, property.Category, property.Value?.ToString() ?? string.Empty],
            text => text.Contains(search, StringComparison.OrdinalIgnoreCase));
}
