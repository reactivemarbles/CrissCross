// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Controls.BBCode;
using Image = CrissCross.WPF.UI.Controls.Image;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Checks the list markers, list items and image sizes of <see cref="BbCodeRenderHelpers"/>.</summary>
public sealed class BbCodeRenderHelpersTests
{
    /// <summary>The width in the tested image tags.</summary>
    private const double ImageWidth = 120D;

    /// <summary>The height in the tested image tags.</summary>
    private const double ImageHeight = 80D;

    /// <summary>A Roman marker is right for large numbers too.</summary>
    /// <param name="number">The number of the item.</param>
    /// <param name="expected">The expected marker.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1, "I.")]
    [Arguments(39, "XXXIX.")]
    [Arguments(40, "XL.")]
    [Arguments(94, "XCIV.")]
    [Arguments(449, "CDXLIX.")]
    [Arguments(1990, "MCMXC.")]
    public async Task CreateListMarker_WritesRomanNumbers(int number, string expected) =>
        await Assert.That(BbCodeRenderHelpers.CreateListMarker("I", number)).IsEqualTo(expected);

    /// <summary>Line breaks around the items do not become items.</summary>
    /// <param name="source">The source of the list.</param>
    /// <param name="expected">The number of items.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[list]\n[*]a\n[*]b\n[/list]", 2)]
    [Arguments("[list]\n[li]a[/li]\n[li]b[/li]\n[/list]", 2)]
    [Arguments("[list]intro[*]a[/list]", 2)]
    [Arguments("[list][*][b]a[/b][/list]", 1)]
    public async Task ExtractListItems_IgnoresLineBreaks(string source, int expected) =>
        await Assert.That(BbCodeRenderHelpers.ExtractListItems(new BbCodeParser(source).Parse().Children[0]).Count).IsEqualTo(expected);

    /// <summary>An image has the size of its tag, also when its address contains the letter x.</summary>
    /// <param name="source">The source of the image.</param>
    /// <param name="attributes">The settings that follow the address, separated by commas.</param>
    /// <param name="width">The expected width, or NaN for none.</param>
    /// <param name="height">The expected height, or NaN for none.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[img=120x80]a.png[/img]", "", ImageWidth, ImageHeight)]
    [Arguments("[img=120]a.png[/img]", "", ImageWidth, double.NaN)]
    [Arguments("[img=https://a.example/b.png,width=120,height=80][/img]", "width=120,height=80", ImageWidth, ImageHeight)]
    [Arguments("[img=https://a.example/b.png,width=120][/img]", "width=120", ImageWidth, double.NaN)]
    public async Task ApplyImageSize_ReadsTheSize(string source, string attributes, double width, double height)
    {
        var size = await WpfTestDispatcher.RunAsync(() =>
        {
            var image = new Image();
            var node = new BbCodeParser(source).Parse().Children[0];
            BbCodeRenderHelpers.AddLegacyImageAttributes(node, attributes.Split(','));
            BbCodeRenderHelpers.ApplyImageSize(image, node);
            return (image.Width, image.Height);
        });

        await Assert.That(size).IsEqualTo((width, height));
    }
}
