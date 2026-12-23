// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <see cref="BbCodeImage"/> reads image tags.</summary>
public sealed class BbCodeImageTests
{
    /// <summary>The address, the caption and the size come from the tag in any of its forms.</summary>
    /// <param name="source">The image tag.</param>
    /// <param name="address">The expected address.</param>
    /// <param name="caption">The expected caption.</param>
    /// <param name="width">The expected width.</param>
    /// <param name="height">The expected height.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[img]https://a.b/c.png[/img]", "https://a.b/c.png", null, double.NaN, double.NaN)]
    [Arguments("[img] https://a.b/c.png [/img]", "https://a.b/c.png", null, double.NaN, double.NaN)]
    [Arguments("[img=100x50]https://a.b/c.png[/img]", "https://a.b/c.png", null, 100D, 50D)]
    [Arguments("[img=100X50]https://a.b/c.png[/img]", "https://a.b/c.png", null, 100D, 50D)]
    [Arguments("[img=100]https://a.b/c.png[/img]", "https://a.b/c.png", null, 100D, double.NaN)]
    [Arguments("[img=big]https://a.b/c.png[/img]", "https://a.b/c.png", null, double.NaN, double.NaN)]
    [Arguments("[img=100xbig]https://a.b/c.png[/img]", "https://a.b/c.png", null, 100D, double.NaN)]
    [Arguments("[img=https://a.b/c.png]A cat[/img]", "https://a.b/c.png", "A cat", double.NaN, double.NaN)]
    [Arguments("[img=https://a.b/c.png][/img]", "https://a.b/c.png", null, double.NaN, double.NaN)]
    [Arguments("[img=https://a.b/c.png, width = 30, HEIGHT=20, bad, alt=Cat]x[/img]", "https://a.b/c.png", "Cat", 30D, 20D)]
    [Arguments("[img src=https://a.b/c.png alt=\"A cat\" title=T width=30]x[/img]", "https://a.b/c.png", "A cat", 30D, double.NaN)]
    [Arguments("[img title=T]https://a.b/c.png[/img]", "https://a.b/c.png", "T", double.NaN, double.NaN)]
    [Arguments("[img width=-5 height=99999]https://a.b/c.png[/img]", "https://a.b/c.png", null, double.NaN, 4096D)]
    [Arguments("[img][/img]", null, null, double.NaN, double.NaN)]
    public async Task Read_UnderstandsTheForms(string source, string? address, string? caption, double width, double height)
    {
        var expected = new BbCodeImage(address is null ? null : new Uri(address), caption, width, height);

        await Assert.That(BbCodeImage.Read(new BbCodeParser(source).Parse().Children[0])).IsEqualTo(expected);
    }

    /// <summary>Web, package and WPF addresses and a leading slash look like an address.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">Whether it looks like an address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("http://a.b", true)]
    [Arguments("HTTPS://a.b", true)]
    [Arguments("ms-appx:///a.png", true)]
    [Arguments("pack://application:,,,/a.png", true)]
    [Arguments("/a.png", true)]
    [Arguments("a.png", false)]
    [Arguments("100x50", false)]
    [Arguments("", false)]
    public async Task LooksLikeAddress_ChecksTheStart(string text, bool expected) =>
        await Assert.That(BbCodeImage.LooksLikeAddress(text)).IsEqualTo(expected);

    /// <summary>A picture comes from the web or the application package, and from nowhere else.</summary>
    /// <param name="text">The address.</param>
    /// <param name="expected">The expected address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("http://a.b/c.png", "http://a.b/c.png")]
    [Arguments("ms-appx:///Assets/a.png", "ms-appx:///Assets/a.png")]
    [Arguments("Assets/a.png", "ms-appx:///Assets/a.png")]
    [Arguments("/Assets/a.png", "ms-appx:///Assets/a.png")]
    [Arguments("pack://application:,,,/Assets/a.png", "ms-appx:///Assets/a.png")]
    [Arguments("pack://application:,,,/My.Lib;component/Assets/a.png", "ms-appx:///My.Lib/Assets/a.png")]
    [Arguments("/My.Lib;component/a.png", "ms-appx:///My.Lib/a.png")]
    [Arguments("", null)]
    [Arguments("file:///c:/a.png", null)]
    [Arguments("c:/a.png", null)]
    [Arguments("c:\\a.png", null)]
    [Arguments("\\\\server\\a.png", null)]
    [Arguments("//server/a.png", null)]
    [Arguments("ftp://a.b/c.png", null)]
    [Arguments("data:image/png;base64,AA", null)]
    public async Task GetAddress_StaysInTheAllowedPlaces(string text, string? expected) =>
        await Assert.That(BbCodeImage.GetAddress(text)?.AbsoluteUri).IsEqualTo(expected);
}
