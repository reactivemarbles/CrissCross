// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a document cannot make the editor contact a file server.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class LocalImagePathTests
{
    /// <summary>Checks every way to write a path on a file server is refused.</summary>
    /// <param name="source">The image source.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("file://server/share/a.png")]
    [Arguments("FILE://server/share/a.png")]
    [Arguments("file:////server/share/a.png")]
    [Arguments("file://///server/share/a.png")]
    [Arguments(@"file:\\server\share\a.png")]
    [Arguments(@"\\server\share\a.png")]
    [Arguments(@" \\server\share\a.png")]
    [Arguments(@"\/server/share/a.png")]
    [Arguments(@"/\server/share/a.png")]
    [Arguments("//server/share/a.png")]
    [Arguments(@"\\?\UNC\server\share\a.png")]
    [Arguments(@"\\.\UNC\server\share\a.png")]
    public async Task ServerPath_IsNotLocal(string source) => await Assert.That(LocalImagePath.Get(source)).IsNull();

    /// <summary>Checks sources that are not files are refused.</summary>
    /// <param name="source">The image source.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments(" ")]
    [Arguments("https://example.com/a.png")]
    [Arguments("avares://Assembly/a.png")]
    public async Task OtherSource_IsNotLocal(string? source) => await Assert.That(LocalImagePath.Get(source)).IsNull();

    /// <summary>Checks files on this computer are found by path and by address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LocalFile_IsFound()
    {
        const string relative = "images/a b.png";
        var path = Path.Combine(Path.GetTempPath(), "a b.png");
        await Assert.That(LocalImagePath.Get(path)).IsEqualTo(path);
        await Assert.That(LocalImagePath.Get(new Uri(path).AbsoluteUri)).IsEqualTo(path);
        await Assert.That(LocalImagePath.Get(relative)).IsEqualTo(relative);
        await Assert.That(LocalImagePath.IsNetworkPath("/")).IsFalse();
    }

    /// <summary>Checks an image on a file server is only loaded by the application's own loader, once that is allowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ServerImage_NeedsPermission()
    {
        const string source = "file://server/share/a.png";
        List<Uri> requested = [];
        IImage? Load(Uri address)
        {
            requested.Add(address);
            return null;
        }

        await Show(source, Load, isAllowed: false);
        await Assert.That(requested).IsEmpty();
        await Show(source, Load, isAllowed: true);
        await Assert.That(requested).Contains(new Uri(source));
    }

    /// <summary>Lays out a document with one image.</summary>
    /// <param name="source">The image source.</param>
    /// <param name="load">Loads images from the network.</param>
    /// <param name="isAllowed">Whether images may come from the network.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task Show(string source, Func<Uri, IImage?> load, bool isAllowed)
    {
        var document = new FlowDocument();
        document.SetText($"<img src=\"{WebUtility.HtmlEncode(source)}\" alt=\"missing\">");
        var presenter = new FormattedTextPresenter { IsRemoteImageLoadingEnabled = isAllowed, RemoteImageLoader = load, Document = document };
        using var host = new ControlHost(presenter);
        await Assert.That(presenter.IsVisible).IsTrue();
    }
}
