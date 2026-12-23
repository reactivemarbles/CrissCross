// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests local image handling for rich text clipboard HTML.</summary>
public sealed class RichTextClipboardImageTests
{
    /// <summary>A valid one-pixel PNG used by the local image fixture.</summary>
    private const string TinyPngBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+j5XcAAAAASUVORK5CYII=";

    /// <summary>Embeds file URI images and preserves other image attributes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task EmbedLocalImagesAsync_EmbedsFileUriAndPreservesAttributes()
    {
        var path = Path.Combine(Path.GetTempPath(), $"clipboard-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, Convert.FromBase64String(TinyPngBase64));
        try
        {
            var source = new Uri(path).AbsoluteUri;
            var html = $"<p style=\"color:red\"><img src=\"{source}\" alt=\"tiny\" width=\"1\"></p>";
            var result = await RichTextClipboardImages.EmbedLocalImagesAsync(html, CancellationToken.None);

            await Assert.That(result).Contains("src=\"data:image/png;base64,");
            await Assert.That(result).Contains("alt=\"tiny\"");
            await Assert.That(result).Contains("width=\"1\"");
            await Assert.That(result).Contains("style=\"color:red\"");
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    /// <summary>Returns the exact original HTML when it contains no local image candidate.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task EmbedLocalImagesAsync_RemoteImageUsesFastPath()
    {
        const string html = "<p><img src=\"https://example.test/image.png\"></p>";

        var result = await RichTextClipboardImages.EmbedLocalImagesAsync(html, CancellationToken.None);

        await Assert.That(result).IsSameReferenceAs(html);
    }

    /// <summary>Checks a picture is embedded with the type that its file name gives.</summary>
    /// <param name="extension">The end of the file name.</param>
    /// <param name="mime">The type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(".PNG", "image/png")]
    [Arguments(".jpg", "image/jpeg")]
    [Arguments(".jpeg", "image/jpeg")]
    [Arguments(".gif", "image/gif")]
    [Arguments(".bmp", "image/bmp")]
    [Arguments(".webp", "image/webp")]
    public async Task LocalImage_KeepsItsType(string extension, string mime)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}{extension}");
        await File.WriteAllBytesAsync(path, [1]);
        try
        {
            var result = await RichTextClipboardImages.EmbedLocalImagesAsync($"<img src=\"{path}\">", CancellationToken.None);
            await Assert.That(result).Contains($"src=\"data:{mime};base64,AQ==\"");
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks pictures that cannot or must not be read leave the HTML alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusableImage_IsLeftAlone()
    {
        var empty = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(empty, []);
        try
        {
            string[] sources = [empty, $"{empty}.missing.png", Path.ChangeExtension(empty, ".txt"), "relative.png", "file://server/share/a.png", " "];
            foreach (var source in sources)
            {
                var html = $"<img src=\"{source}\">";
                await Assert.That(await RichTextClipboardImages.EmbedLocalImagesAsync(html, CancellationToken.None)).IsSameReferenceAs(html);
            }

            const string noSource = "<img alt=\"none\">";
            await Assert.That(await RichTextClipboardImages.EmbedLocalImagesAsync(noSource, CancellationToken.None)).IsSameReferenceAs(noSource);
        }
        finally
        {
            File.Delete(empty);
        }
    }

    /// <summary>Observes cancellation before parsing clipboard HTML.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task EmbedLocalImagesAsync_ObservesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.That(async () => await RichTextClipboardImages.EmbedLocalImagesAsync("<p>text</p>", cancellation.Token))
            .Throws<OperationCanceledException>();
    }
}
