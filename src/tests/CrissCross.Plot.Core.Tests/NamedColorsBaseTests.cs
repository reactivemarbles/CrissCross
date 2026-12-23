// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using CrissCross.Plot.NamedColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the generated color tables against the properties the classes really have.</summary>
public sealed class NamedColorsBaseTests
{
    /// <summary>Gets every built-in table.</summary>
    /// <returns>A factory for each table.</returns>
    public static IEnumerable<Func<NamedColorsBase>> BuiltInTables() =>
    [
        static () => new WebColors(),
        static () => new WindowsClassicColors(),
        static () => new WindowsStandardColors(),
        static () => new WindowsVistaColors(),
        static () => new XkcdColors(),
        static () => new Colors.Windows(),
        static () => new Colors.Xkcd(),
    ];

    /// <summary>Checks a built-in table lists every public color.</summary>
    /// <param name="table">The table.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(BuiltInTables))]
    public async Task GetAllColors_ListsEveryBuiltInColor(NamedColorsBase table)
    {
        var expected = ReadColors(table.GetType(), string.Empty).ConvertAll(static color => color.Value);

        await Assert.That(expected).IsNotEmpty();
        await Assert.That(table.GetAllColors().SequenceEqual(expected)).IsTrue();
    }

    /// <summary>Checks a table defined outside the library is still found by reflection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAllColors_FindsColorsOfOtherTables()
    {
        var own = new BrandColors().GetAllColors();
        var extended = new ExtendedVistaColors().GetAllColors();

        await Assert.That(own).IsEquivalentTo([BrandColors.Primary, BrandColors.Secondary]);
        await Assert.That(extended).Contains(ExtendedVistaColors.Extra);
        await Assert.That(extended.Length).IsEqualTo(new WindowsVistaColors().GetAllColors().Length + 1);
        await Assert.That(new NamedColorsBase().GetAllColors()).IsEmpty();
    }

    /// <summary>Checks the named list holds each color under its prefix, in declaration order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNamedColors_ListsEveryNameOnce()
    {
        var expected = ReadColors(typeof(Colors), "Colors.");
        expected.AddRange(ReadColors(typeof(WindowsStandardColors), "Colors.Windows."));
        expected.AddRange(ReadColors(typeof(XkcdColors), "Colors.Xkcd."));

        var actual = Colors.GetNamedColors();

        await Assert.That(actual.SequenceEqual(expected)).IsTrue();
        await Assert.That(new HashSet<string>(actual.ConvertAll(static color => color.Name), StringComparer.Ordinal).Count).IsEqualTo(actual.Count);
    }

    /// <summary>Reads a table's colors by reflection.</summary>
    /// <param name="type">The table type.</param>
    /// <param name="prefix">The text to put before each name.</param>
    /// <returns>The names and colors.</returns>
    private static List<(string Name, Color Value)> ReadColors(Type type, string prefix)
    {
        List<(string Name, Color Value)> colors = [];
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
        {
            if (property.PropertyType == typeof(Color))
            {
                colors.Add((prefix + property.Name, (Color)property.GetValue(null)!));
            }
        }

        return colors;
    }

    /// <summary>A table that a user might define.</summary>
    private sealed class BrandColors : NamedColorsBase
    {
        /// <summary>Gets the main color.</summary>
        public static Color Primary => Colors.Navy;

        /// <summary>Gets the accent color.</summary>
        public static Color Secondary => Colors.Orange;

        /// <summary>Gets a value that is not a color.</summary>
        public static int Count => 1;
    }

    /// <summary>A table that a user might build on a built-in one.</summary>
    private sealed class ExtendedVistaColors : WindowsVistaColors
    {
        /// <summary>Gets the added color.</summary>
        public static Color Extra => Colors.Magenta;
    }
}
