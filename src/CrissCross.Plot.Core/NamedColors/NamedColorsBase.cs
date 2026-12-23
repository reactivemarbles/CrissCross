// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;

namespace CrissCross.Plot.NamedColors;

/// <summary>Provides enumeration of named colors exposed by derived color tables.</summary>
public class NamedColorsBase : INamedColors
{
    /// <summary>Gets every color exposed by the concrete derived color table.</summary>
    /// <returns>An array containing the colors declared by the derived type.</returns>
    public Color[] GetAllColors() => CreateGeneratedColors() ?? ReflectColors(GetType());

    /// <summary>Lists the colors that the source generator found in this exact type.</summary>
    /// <returns>A new array, or <see langword="null"/> for a type the generator did not see.</returns>
    private protected virtual Color[]? CreateGeneratedColors() => null;

    /// <summary>Finds the public static colors of a table defined outside this library.</summary>
    /// <param name="type">The color table type.</param>
    /// <returns>The colors the type declares or inherits.</returns>
    [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage(
        "Trimming",
        "IL2070",
        Justification = "Built-in tables use generated code. A table derived elsewhere has a runtime type that cannot be annotated here.")]
    private static Color[] ReflectColors(Type type)
    {
        List<Color> colors = [];
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
        {
            if (property.PropertyType == typeof(Color))
            {
                colors.Add((Color)property.GetValue(null)!);
            }
        }

        return colors.ToArray();
    }
}
