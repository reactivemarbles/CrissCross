// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators;

/// <summary>Describes a color table. Name lists are joined into one string so that equal tables compare equal.</summary>
/// <param name="Namespace">The namespace of the class.</param>
/// <param name="ContainingTypes">The declarations of the enclosing types, outermost first, one to a line.</param>
/// <param name="Name">The class name.</param>
/// <param name="IsStatic">Whether the class is static.</param>
/// <param name="OverridesLookup">Whether the class derives from the base that looks colors up.</param>
/// <param name="DeclaresColors">Whether the class declares colors itself, rather than only inheriting them.</param>
/// <param name="Colors">The color property names, one to a line.</param>
internal sealed record NamedColorTable(
    string Namespace,
    string ContainingTypes,
    string Name,
    bool IsStatic,
    bool OverridesLookup,
    bool DeclaresColors,
    string Colors)
{
    /// <summary>Gets the generated file's unique name.</summary>
    public string HintName =>
        (ContainingTypes.Length == 0 ? $"{Namespace}.{Name}" : $"{Namespace}.{ContainingTypes.Replace("static ", string.Empty).Replace("partial class ", string.Empty).Replace('\n', '.')}.{Name}")
        + ".g.cs";
}
