// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks SVG documents keep the letters of their labels.</summary>
public sealed class SvgImageTests
{
    /// <summary>A label without letters, as Skia writes it when Windows gives it a wrong glyph.</summary>
    private const string Blank = "<text transform=\"translate(28.7 15)\" font-size=\"12\" x=\"\" y=\"\">\n</text>";

    /// <summary>A label with its letters.</summary>
    private const string Complete = "<text transform=\"translate(28.7 15)\" font-size=\"12\" x=\"-3.2, \" y=\"12.9, \">5</text>";

    /// <summary>Checks a drawing with a blank label is replaced by a complete one, and no more are made than needed.</summary>
    /// <param name="blanks">The number of drawings with a blank label before a complete one.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(SvgImage.MostAttempts - 1)]
    public async Task BlankLabel_IsDrawnAgain(int blanks)
    {
        var drawn = 0;
        var document = SvgImage.DrawComplete(() =>
        {
            drawn++;
            return drawn <= blanks ? Blank : Complete;
        });
        await Assert.That(document).IsEqualTo(Complete);
        await Assert.That(drawn).IsEqualTo(blanks + 1);
    }

    /// <summary>Checks a label that stays blank does not stop the export.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelThatStaysBlank_IsKept()
    {
        var drawn = 0;
        var document = SvgImage.DrawComplete(() =>
        {
            drawn++;
            return Blank;
        });
        await Assert.That(document).IsEqualTo(Blank);
        await Assert.That(drawn).IsEqualTo(SvgImage.MostAttempts);
    }

    /// <summary>Checks a label of spaces is not mistaken for one that lost its letters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Spaces_AreDrawnOnce()
    {
        const int side = 50;
        var drawn = 0;
        using var paint = Paint.NewDisposablePaint();
        var label = new LabelStyle { Text = "  " };
        _ = SvgImage.Draw(side, side, canvas =>
        {
            drawn++;
            label.Render(canvas, new(1, 1), paint);
        });
        await Assert.That(drawn).IsEqualTo(1);
    }
}
