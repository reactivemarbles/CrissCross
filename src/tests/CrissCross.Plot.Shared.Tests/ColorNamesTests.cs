// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how the color of a chart line is read from text.</summary>
[NotInParallel]
public sealed class ColorNamesTests
{
    /// <summary>The color of text that is not a color.</summary>
    private const string White = "#FFFFFF";

    /// <summary>Checks names and hex codes give their color, and other text gives white.</summary>
    /// <param name="text">The text.</param>
    /// <param name="isColor">Whether the text is a color.</param>
    /// <param name="expected">The color.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Red", true, "#FF0000")]
    [Arguments("red", true, "#FF0000")]
    [Arguments("#102030", true, "#102030")]
    [Arguments("#10203040", true, "#10203040")]
    [Arguments("#aAbBcC", true, "#AABBCC")]
    [Arguments("Transparent", true, "#FFFFFF00")]
    [Arguments("", false, White)]
    [Arguments(" ", false, White)]
    [Arguments("#", false, White)]
    [Arguments("#FFF", false, White)]
    [Arguments("#ZZZZZZ", false, White)]
    [Arguments("#1020304", false, White)]
    [Arguments("No color", false, White)]
    public async Task Text_GivesItsColorOrWhite(string text, bool isColor, string expected)
    {
        await Assert.That(ColorNames.IsColor(text)).IsEqualTo(isColor);
        await Assert.That(ColorNames.Resolve(text)).IsEqualTo(Color.FromHex(expected));
    }

    /// <summary>Checks a missing color gives white.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingText_GivesWhite() =>
        await Assert.That(ColorNames.Resolve(null)).IsEqualTo(Color.FromHex(White));

    /// <summary>Checks a line stays visible when its color is not a color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineWithAWrongColor_IsWhite()
    {
        var color = await PlotTestApp.Run(static () =>
        {
            using var line = new SignalXY_UI(new(), ("Speed", [1], [1], 0), "#FF0000");
            line.ChartSettings!.Color = "#ZZZZZZ";
            return line.PlotLine!.LineStyle.Color;
        });

        await Assert.That(color).IsEqualTo(Color.FromHex(White));
    }
}
