// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="HexTextEditor"/> reads and shows colors.</summary>
public sealed class HexTextEditorTests
{
    /// <summary>Only a full color is complete. Eight digits need the opacity, and other characters do not count.</summary>
    /// <param name="text">The typed text.</param>
    /// <param name="showAlpha">Whether the text can include the opacity.</param>
    /// <param name="expected">Whether the text is a whole color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("#112233", false, true)]
    [Arguments("aabbcc", true, true)]
    [Arguments("#FF112233", true, true)]
    [Arguments("#FF112233", false, false)]
    [Arguments("#11 22 33", false, true)]
    [Arguments("#ABC", true, false)]
    [Arguments("#FABC", true, false)]
    [Arguments("#FF11223", true, false)]
    [Arguments("#FF1122334", true, false)]
    [Arguments("", true, false)]
    public async Task IsComplete_NeedsAllDigits(string text, bool showAlpha, bool expected) =>
        await Assert.That(HexTextEditor.IsComplete(text, showAlpha)).IsEqualTo(expected);

    /// <summary>The text box shows the color, with the opacity only when it is on.</summary>
    /// <param name="showAlpha">Whether the text includes the opacity.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, "#8001AB00")]
    [Arguments(false, "#01AB00")]
    public async Task Attach_ShowsTheColor(bool showAlpha, string expected)
    {
        var text = await WinUiThread.Run(() =>
        {
            var textBox = new NativeTextBox();
            new HexTextEditor(static _ => { }, isLive: true).Attach(textBox, Color.FromArgb(0x80, 1, 0xAB, 0), showAlpha);
            return textBox.Text;
        });

        await Assert.That(text).IsEqualTo(expected);
    }
}
