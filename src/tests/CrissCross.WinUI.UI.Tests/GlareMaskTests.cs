// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="GlareMask"/> multiplies the alpha of a mask into a brush.</summary>
public sealed class GlareMaskTests
{
    /// <summary>The tolerance for the opacity of a brush.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>The number of bits in a color channel.</summary>
    private const int ChannelBits = 8;

    /// <summary>The number of bits after the red channel.</summary>
    private const int RedShift = ChannelBits + ChannelBits;

    /// <summary>The number of bits after the alpha channel.</summary>
    private const int AlphaShift = RedShift + ChannelBits;

    /// <summary>The result has the color of the brush and the alpha of both, at every offset of both.</summary>
    /// <param name="colors">The stops with the colors.</param>
    /// <param name="colorOpacity">The opacity of the brush.</param>
    /// <param name="alphas">The stops of the mask.</param>
    /// <param name="maskOpacity">The opacity of the mask.</param>
    /// <param name="expected">The expected stops.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("0:FF102030", 1D, "0:FF000000", 1D, "0:FF102030 0:FF102030")]
    [Arguments("0:FF102030", 1D, "0:FFFFFFFF 1:00FFFFFF", 1D, "0:FF102030 0:FF102030 1:00102030")]
    [Arguments("0:FF102030", 0.4D, "0:FF000000", 0.5D, "0:33102030 0:33102030")]
    [Arguments("0:FF000000 1:FFC86432", 1D, "0.5:33000000", 1D, "0:33000000 0.5:33643219 1:33C86432")]
    [Arguments("0:00000000 1:FF000000", 1D, "0:FF000000", 1D, "0:00000000 0:00000000 1:FF000000")]
    public async Task Multiply_CombinesTheAlpha(string colors, double colorOpacity, string alphas, double maskOpacity, string expected) =>
        await Assert.That(Write(GlareMask.Multiply(Read(colors), colorOpacity, Read(alphas), maskOpacity))).IsEqualTo(expected);

    /// <summary>Two stops at one offset are a hard edge, and the edge stays hard.</summary>
    /// <param name="colors">The stops with the colors.</param>
    /// <param name="alphas">The stops of the mask.</param>
    /// <param name="expected">The expected stops.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(
        "0:FFFF0000 0.5:FFFF0000 0.5:FF0000FF 1:FF0000FF",
        "0:FF000000",
        "0:FFFF0000 0:FFFF0000 0.5:FFFF0000 0.5:FF0000FF 1:FF0000FF")]
    [Arguments(
        "0:FFFF0000",
        "0:FF000000 0.5:FF000000 0.5:00000000 1:00000000",
        "0:FFFF0000 0:FFFF0000 0.5:FFFF0000 0.5:00FF0000 1:00FF0000")]
    [Arguments(
        "0.5:FFFF0000 0.5:FF0000FF",
        "0.5:FF000000 0.5:33000000",
        "0.5:FFFF0000 0.5:FF0000FF 0.5:FF0000FF 0.5:330000FF")]
    public async Task Multiply_KeepsHardEdges(string colors, string alphas, string expected) =>
        await Assert.That(Write(GlareMask.Multiply(Read(colors), 1D, Read(alphas), 1D))).IsEqualTo(expected);

    /// <summary>A color between two stops is mixed, and the end colors continue outside the stops.</summary>
    /// <param name="offset">The offset.</param>
    /// <param name="expected">The expected color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, "0:00000000")]
    [Arguments(0.25D, "0.25:00000000")]
    [Arguments(0.5D, "0.5:64643214")]
    [Arguments(0.75D, "0.75:C8C86428")]
    [Arguments(1D, "1:C8C86428")]
    public async Task GetColor_MixesTheNearestStops(double offset, string expected)
    {
        var color = GlareMask.GetColor(Read("0.25:00000000 0.75:C8C86428"), offset);

        await Assert.That(Write([(offset, color)])).IsEqualTo(expected);
    }

    /// <summary>A gradient without stops shows nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetColor_IsTransparentWithoutStops() => await Assert.That(GlareMask.GetColor([], 0D).A).IsEqualTo((byte)0);

    /// <summary>A brush that cannot be masked is returned unchanged.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_ReturnsTheBrushWithoutAMask()
    {
        var isSame = await WinUiThread.Run(static () =>
        {
            var brush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 1, 1, 1));
            return ReferenceEquals(GlareMask.Apply(brush, null), brush) && GlareMask.Apply(null, brush) is null;
        });

        await Assert.That(isSame).IsTrue();
    }

    /// <summary>A gradient mask on a solid color gives a gradient with the direction of the mask, also when its stops are out of order.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_KeepsTheShapeOfAGradientMask()
    {
        var (end, stops) = await WinUiThread.Run(static () =>
        {
            var mask = new LinearGradientBrush { StartPoint = new(0D, 0D), EndPoint = new(0D, 1D) };
            mask.GradientStops.Add(new() { Offset = 1D, Color = Color.FromArgb(0, 0, 0, 0) });
            mask.GradientStops.Add(new() { Offset = 0D, Color = Color.FromArgb(byte.MaxValue, 0, 0, 0) });
            var masked = (LinearGradientBrush)GlareMask.Apply(new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, 0)), mask)!;
            return (masked.EndPoint, Write(Array.ConvertAll<GradientStop, (double Offset, Color Color)>([.. masked.GradientStops], static stop => (stop.Offset, stop.Color))));
        });

        await Assert.That(end.X).IsEqualTo(0D).Within(Tolerance);
        await Assert.That(end.Y).IsEqualTo(1D).Within(Tolerance);
        await Assert.That(stops).IsEqualTo("0:FFFF0000 0:FFFF0000 1:00FF0000");
    }

    /// <summary>A solid mask on a solid color gives a solid color.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_MasksASolidColor()
    {
        var alpha = await WinUiThread.Run(static () =>
        {
            const double half = 0.5D;
            var brush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 0, 0, 0)) { Opacity = half };
            return ((SolidColorBrush)GlareMask.Apply(brush, new SolidColorBrush(Color.FromArgb(byte.MaxValue, 0, 0, 0)) { Opacity = half })!).Color.A;
        });

        await Assert.That(alpha).IsEqualTo((byte)0x40);
    }

    /// <summary>Reads stops such as <c>0.5:FF102030</c>.</summary>
    /// <param name="text">The stops with a space between them.</param>
    /// <returns>The stops.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static (double Offset, Color Color)[] Read(string text) =>
        Array.ConvertAll(
            text.Split(' '),
            static part =>
            {
                var separator = part.IndexOf(':', StringComparison.Ordinal);
                var number = uint.Parse(part[(separator + 1)..], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                return (
                    double.Parse(part[..separator], CultureInfo.InvariantCulture),
                    Color.FromArgb((byte)(number >> AlphaShift), (byte)(number >> RedShift), (byte)(number >> ChannelBits), (byte)number));
            });

    /// <summary>Writes stops in the format of <see cref="Read"/>.</summary>
    /// <param name="stops">The stops.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Write((double Offset, Color Color)[] stops) =>
        string.Join(
            ' ',
            Array.ConvertAll(
                stops,
                static stop => string.Create(CultureInfo.InvariantCulture, $"{stop.Offset}:{stop.Color.A:X2}{stop.Color.R:X2}{stop.Color.G:X2}{stop.Color.B:X2}")));
}
