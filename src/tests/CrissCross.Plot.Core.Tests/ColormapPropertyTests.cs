// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every color map keeps the promises of <see cref="IColormap"/>.</summary>
public sealed class ColormapPropertyTests
{
    /// <summary>The most colors in a generated map.</summary>
    private const int MaximumColors = 60;

    /// <summary>The length of a generated picture.</summary>
    private const int PictureLength = 16;

    /// <summary>Makes positions inside the map, with the ends and the values beside them more often than chance would.</summary>
    private static readonly Gen<double> _positions = Gen.Frequency(
        (1, Gen.OneOf(0D, 1D, Math.BitDecrement(1D), double.Epsilon)),
        (4, Gen.Double.Unit));

    /// <summary>Makes maps of a few colors, smooth or stepped, forwards or backwards.</summary>
    private static readonly Gen<IColormap> _maps =
        from colors in Gen.UInt.Array[0, MaximumColors]
        from smooth in Gen.Bool
        from reversed in Gen.Bool
        let map = Colormap.FromColors(Array.ConvertAll(colors, Color.FromARGB), smooth)
        select reversed ? map.Reversed() : map;

    /// <summary>Checks a map gives a color for every position, clamps outside its range, and is transparent where there is no value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColor_KeepsItsPromises()
    {
        var builtIn = Colormap.GetColormaps();
        var maps = Gen.OneOf(_maps, Gen.Int[0, builtIn.Length - 1].Select(index => builtIn[index]));
        var checks = PropertyCheck.Holds(Gen.Select(maps, _positions), static input =>
        {
            var (map, position) = input;
            _ = map.GetColor(position);
            return map.GetColor(-position) == map.GetColor(0)
                && map.GetColor(1 + position) == map.GetColor(1)
                && map.GetColor(double.NaN) == Colors.Transparent;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a reversed map, and one inverted twice, give back the original colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reversed_AndInvertedTwice_MatchTheOriginal()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_maps, _positions), static input =>
        {
            var (map, position) = input;
            return map.Reversed().GetColor(position) == map.GetColor(1 - position)
                && map.Invert().Invert().GetColor(position) == map.GetColor(position);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a list of colors runs from one end of the wanted part to the other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColors_RunsFromEndToEnd()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_maps, Gen.Int[0, PictureLength], _positions, _positions), static input =>
        {
            var (map, count, first, second) = input;
            var (low, high) = (Math.Min(first, second), Math.Max(first, second));
            var colors = map.GetColors(count, low, high);
            return colors.Length == count
                && (count <= 1 || (colors[0] == map.GetColor(low) && map.GetColor(0, count, low, high) == colors[0]));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the built-in maps have different names and more than one color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuiltInMaps_AreDistinct()
    {
        var maps = Colormap.GetColormaps();
        var names = new HashSet<string>(Array.ConvertAll(maps, static map => map.Name), StringComparer.Ordinal);

        await Assert.That(names.Count).IsEqualTo(maps.Length);
        await Assert.That(Array.TrueForAll(maps, static map => new HashSet<Color>(map.GetColors(PictureLength)).Count > 1)).IsTrue();
        await Assert.That(Array.TrueForAll(maps, static map => new HashSet<Color>(map.InvertHue().GetColors(PictureLength)).Count > 1)).IsTrue();
    }

    /// <summary>Checks pictures of a map show its colors, even when they are one pixel long.</summary>
    /// <param name="length">The length of the picture.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(PictureLength)]
    public async Task Pictures_StartAtTheRightEnd(int length)
    {
        var map = new Colormaps.Viridis();
        using var across = map.GetImageHorizontal(1, length);
        using var up = map.GetImageVertical(length);
        using var saved = Colormap.GetImage(map, length, PictureLength);

        await Assert.That(across.GetArrayRGB()[0, 0]).IsEqualTo(map.GetColor(0));
        await Assert.That(up.GetArrayRGB()[0, 0]).IsEqualTo(map.GetColor(1));
        await Assert.That(length == 1 || up.GetArrayRGB()[length - 1, 0] == map.GetColor(0)).IsTrue();
        await Assert.That(saved.Width).IsEqualTo(length);
        await Assert.That(saved.GetArrayRGB()[0, 0]).IsNotEqualTo(Colors.Black);
    }

    /// <summary>Checks a value is placed within a range, and a range with no width uses the first color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColor_InRange_FollowsTheRange()
    {
        var map = new Colormaps.Viridis();

        await Assert.That(map.GetColor(PictureLength, new Range(0, PictureLength))).IsEqualTo(map.GetColor(1));
        await Assert.That(map.GetColor(1, new Range(1, 1))).IsEqualTo(map.GetColor(0));
        await Assert.That(map.GetColor(double.NaN, new(0, 1))).IsEqualTo(Colors.Transparent);
        await Assert.That(() => map.GetColors(1, double.NaN)).Throws<ArgumentException>();
        await Assert.That(() => map.GetColors(1, 0, double.PositiveInfinity)).Throws<ArgumentException>();
    }
}
