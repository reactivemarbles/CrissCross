// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="BbCodeValues"/>.</summary>
public sealed class BbCodeValuesTests
{
    /// <summary>The tolerance for a size.</summary>
    private const double Tolerance = 0.000_001D;

    /// <summary>A wide element fills the control, or has its minimum width when the control has no limit.</summary>
    /// <param name="available">The available width.</param>
    /// <param name="inset">The space around the element.</param>
    /// <param name="expected">The expected width.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(500D, 20D, 480D)]
    [Arguments(10D, 20D, 0D)]
    [Arguments(double.PositiveInfinity, 20D, 320D)]
    public async Task GetWideWidth_FillsTheControl(double available, double inset, double expected)
    {
        const double minimum = 320D;

        await Assert.That(BbCodeValues.GetWideWidth(available, inset, minimum)).IsEqualTo(expected);
    }

    /// <summary>The address of a link is its value or its text, and a mail address gets its scheme once.</summary>
    /// <param name="source">The link.</param>
    /// <param name="expected">The expected address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[url=https://a.b]text[/url]", "https://a.b")]
    [Arguments("[url]https://a.b[/url]", "https://a.b")]
    [Arguments("[email]me@a.b[/email]", "mailto:me@a.b")]
    [Arguments("[mail=me@a.b]Me[/mail]", "mailto:me@a.b")]
    [Arguments("[mail=MAILTO:me@a.b]Me[/mail]", "MAILTO:me@a.b")]
    public async Task GetLinkAddress_ReadsTheAddress(string source, string expected) =>
        await Assert.That(BbCodeValues.GetLinkAddress(Read(source))).IsEqualTo(expected);

    /// <summary>A video identifier becomes the address of its service.</summary>
    /// <param name="name">The name of the tag.</param>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("youtube", "abc", "https://www.youtube.com/watch?v=abc")]
    [Arguments("gvideo", "42", "https://video.google.com/videoplay?docid=42")]
    [Arguments("video", "https://a.b/c.mp4", "https://a.b/c.mp4")]
    public async Task GetMediaAddress_FitsTheService(string name, string value, string expected) =>
        await Assert.That(BbCodeValues.GetMediaAddress(name, value)).IsEqualTo(expected);

    /// <summary>The alignment is the name of the tag, or the value of an align tag.</summary>
    /// <param name="source">The tag.</param>
    /// <param name="expected">The expected alignment.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[center]x[/center]", TextAlignment.Center)]
    [Arguments("[right]x[/right]", TextAlignment.Right)]
    [Arguments("[justify]x[/justify]", TextAlignment.Justify)]
    [Arguments("[left]x[/left]", TextAlignment.Left)]
    [Arguments("[align=Center]x[/align]", TextAlignment.Center)]
    [Arguments("[align=other]x[/align]", TextAlignment.Left)]
    [Arguments("[align]x[/align]", TextAlignment.Left)]
    public async Task GetAlignment_ReadsTheTag(string source, TextAlignment expected) =>
        await Assert.That(BbCodeValues.GetAlignment(Read(source))).IsEqualTo(expected);

    /// <summary>The level comes from the name or the value, and is 2 without a valid level.</summary>
    /// <param name="source">The heading.</param>
    /// <param name="expected">The expected level.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[h1]x[/h1]", 1)]
    [Arguments("[h6]x[/h6]", 6)]
    [Arguments("[heading=3]x[/heading]", 3)]
    [Arguments("[header=99]x[/header]", 6)]
    [Arguments("[heading]x[/heading]", 2)]
    [Arguments("[heading=big]x[/heading]", 2)]
    [Arguments("[heading=0]x[/heading]", 2)]
    public async Task GetHeadingLevel_ReadsTheLevel(string source, int expected) =>
        await Assert.That(BbCodeValues.GetHeadingLevel(Read(source))).IsEqualTo(expected);

    /// <summary>A heading is 3 smaller for each level.</summary>
    /// <param name="level">The level.</param>
    /// <param name="expected">The expected size.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1, 32D)]
    [Arguments(2, 29D)]
    [Arguments(6, 17D)]
    public async Task GetHeadingFontSize_ShrinksWithTheLevel(int level, double expected) =>
        await Assert.That(BbCodeValues.GetHeadingFontSize(level)).IsEqualTo(expected);

    /// <summary>A rating shows full and empty stars and stays in its range.</summary>
    /// <param name="source">The rating.</param>
    /// <param name="stars">The expected stars.</param>
    /// <param name="description">The expected description.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[rate=3][/rate]", "★★★☆☆ 3/5", "Rating 3 out of 5")]
    [Arguments("[rating]4.5[/rating]", "★★★★★ 4.5/5", "Rating 4.5 out of 5")]
    [Arguments("[rate=9][/rate]", "★★★★★ 5/5", "Rating 5 out of 5")]
    [Arguments("[rate=-2][/rate]", "☆☆☆☆☆ 0/5", "Rating 0 out of 5")]
    [Arguments("[rate=bad][/rate]", "☆☆☆☆☆ 0/5", "Rating 0 out of 5")]
    [Arguments("[rate=NaN][/rate]", "☆☆☆☆☆ 0/5", "Rating 0 out of 5")]
    [Arguments("[rate max=3]2[/rate]", "★★☆ 2/3", "Rating 2 out of 3")]
    [Arguments("[rate max=99]1[/rate]", "★☆☆☆☆☆☆☆☆☆ 1/10", "Rating 1 out of 10")]
    [Arguments("[rate max=x]1[/rate]", "★☆☆☆☆ 1/5", "Rating 1 out of 5")]
    public async Task GetRating_ShowsTheStars(string source, string stars, string description) =>
        await Assert.That(BbCodeValues.GetRating(Read(source))).IsEqualTo((stars, description));

    /// <summary>Each line is a row, with a bar between its cells.</summary>
    /// <param name="text">The table.</param>
    /// <param name="expected">The expected cells, with a comma between cells and a semicolon between rows.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("a|b\nc|d", "a,b;c,d")]
    [Arguments("| a | b |\r\n| c | d |", "a,b;c,d")]
    [Arguments("a||c", "a,,c")]
    [Arguments("\n\na\n", "a")]
    [Arguments("", "")]
    public async Task GetPipeRows_SplitsTheCells(string text, string expected) =>
        await Assert.That(Join(BbCodeValues.GetPipeRows(text))).IsEqualTo(expected);

    /// <summary>A color is a name or hexadecimal digits with alpha first.</summary>
    /// <param name="text">The color.</param>
    /// <param name="expected">The expected color as hexadecimal digits with alpha first, or null when the text is not a color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("red", "FFFF0000")]
    [Arguments(" CornflowerBlue ", "FF6495ED")]
    [Arguments("#102030", "FF102030")]
    [Arguments("#80102030", "80102030")]
    [Arguments("#1aF", "FF11AAFF")]
    [Arguments("#81aF", "8811AAFF")]
    [Arguments(null, null)]
    [Arguments("", null)]
    [Arguments("#", null)]
    [Arguments("#12345", null)]
    [Arguments("#GGGGGG", null)]
    [Arguments("#-12", null)]
    [Arguments("nocolor", null)]
    [Arguments("ActiveBorder", null)]
    public async Task TryParseColor_ReadsTheColor(string? text, string? expected)
    {
        var isColor = BbCodeValues.TryParseColor(text, out var color);

        await Assert.That(isColor).IsEqualTo(expected is not null);
        await Assert.That($"{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}").IsEqualTo(expected ?? "00000000");
    }

    /// <summary>The marker fits the style of the list and the number of the item.</summary>
    /// <param name="style">The style.</param>
    /// <param name="number">The number.</param>
    /// <param name="expected">The expected marker.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("1", 12, "12.")]
    [Arguments("a", 1, "a.")]
    [Arguments("a", 26, "z.")]
    [Arguments("A", 3, "C.")]
    [Arguments("i", 4, "iv.")]
    [Arguments("I", 9, "IX.")]
    [Arguments("I", 38, "XXXVIII.")]
    [Arguments("I", 40, "XL.")]
    [Arguments("I", 99, "XCIX.")]
    [Arguments("i", 444, "cdxliv.")]
    [Arguments("I", 1990, "MCMXC.")]
    [Arguments("circle", 1, "○")]
    [Arguments("square", 1, "▪")]
    [Arguments("disc", 1, "•")]
    public async Task CreateListMarker_FitsTheStyle(string style, int number, string expected) =>
        await Assert.That(BbCodeValues.CreateListMarker(style, number)).IsEqualTo(expected);

    /// <summary>An item starts at an asterisk or is a tag of its own, and blank text is not an item.</summary>
    /// <param name="source">The list.</param>
    /// <param name="expected">The expected text of each item.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[list][*]a[*]b[i]c[/i][/list]", "a;b,c")]
    [Arguments("[list]\n[*]a\n[/list]", "a\n")]
    [Arguments("[ul]\n[li]a[/li]\n[li]b[/li]\n[/ul]", "a;b")]
    [Arguments("[ul][li][/li][/ul]", "")]
    [Arguments("[list][*][br][/list]", "")]
    [Arguments("[list][/list]", "")]
    public async Task ExtractListItems_GroupsTheContent(string source, string expected) =>
        await Assert.That(Join(BbCodeValues.ExtractListItems(Read(source)))).IsEqualTo(expected);

    /// <summary>An empty item tag and an item with only a line break are still items, and a list without content has none.</summary>
    /// <param name="source">The list.</param>
    /// <param name="expected">The expected number of items.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[ul][li][/li][/ul]", 1)]
    [Arguments("[list][*][br][/list]", 1)]
    [Arguments("[list] [/list]", 0)]
    public async Task ExtractListItems_CountsTheItems(string source, int expected) =>
        await Assert.That(BbCodeValues.ExtractListItems(Read(source)).Count).IsEqualTo(expected);

    /// <summary>Only rows and their cells are read.</summary>
    /// <param name="source">The table.</param>
    /// <param name="expected">The expected cells.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("[table][tr][th]A[/th][th]B[/th][/tr] [tr][td]1[/td]x[td]2[/td][/tr][/table]", "A,B;1,2")]
    [Arguments("[table][row][cell]1[/cell][/row][row][/row][/table]", "1;")]
    [Arguments("[table]text[/table]", "")]
    public async Task GetRows_ReadsTheCells(string source, string expected) =>
        await Assert.That(Join(BbCodeValues.GetRows(Read(source)))).IsEqualTo(expected);

    /// <summary>A link opens only web, mail and command addresses.</summary>
    /// <param name="address">The address.</param>
    /// <param name="expected">Whether it is allowed.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("http://a.b", true)]
    [Arguments("HTTPS://a.b", true)]
    [Arguments("mailto:me@a.b", true)]
    [Arguments("cmd://save", true)]
    [Arguments("javascript:alert(1)", false)]
    [Arguments("file:///c:/a.exe", false)]
    [Arguments("ftp://a.b", false)]
    [Arguments("page.html", false)]
    [Arguments("", false)]
    public async Task TryCreateAllowedUri_ChecksTheScheme(string address, bool expected)
    {
        var isAllowed = BbCodeValues.TryCreateAllowedUri(address, out var uri);

        await Assert.That(isAllowed).IsEqualTo(expected);
        await Assert.That(uri is not null).IsEqualTo(expected);
    }

    /// <summary>A size is a name, a number or a percentage of 14, above 0 and at most 200.</summary>
    /// <param name="text">The size.</param>
    /// <param name="expected">The expected size, or null when it is not valid.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("small", 11D)]
    [Arguments(" LARGE ", 22D)]
    [Arguments("x-large", 28D)]
    [Arguments("12.5", 12.5D)]
    [Arguments("200", 200D)]
    [Arguments("150%", 21D)]
    [Arguments("200.1", null)]
    [Arguments("0", null)]
    [Arguments("-5", null)]
    [Arguments("NaN", null)]
    [Arguments("huge", null)]
    [Arguments("%", null)]
    [Arguments(" ", null)]
    [Arguments(null, null)]
    public async Task TryParseFontSize_ReadsTheSize(string? text, double? expected)
    {
        var isSize = BbCodeValues.TryParseFontSize(text, out var size);

        await Assert.That(isSize).IsEqualTo(expected.HasValue);
        await Assert.That(isSize ? size : 0D).IsEqualTo(expected.GetValueOrDefault()).Within(Tolerance);
    }

    /// <summary>Reads the first tag of a source.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The tag.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static BbCodeNode Read(string source) => new BbCodeParser(source).Parse().Children[0];

    /// <summary>Joins the text of grouped nodes.</summary>
    /// <param name="groups">The groups.</param>
    /// <returns>The text, with a comma between nodes and a semicolon between groups.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Join(List<IReadOnlyList<BbCodeNode>> groups) =>
        string.Join(';', groups.ConvertAll(static group => string.Join(',', Array.ConvertAll([.. group], static node => node.GetText()))));
}
