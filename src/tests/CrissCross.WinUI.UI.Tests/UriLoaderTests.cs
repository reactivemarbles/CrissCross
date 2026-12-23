// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which stream <see cref="UriLoader"/> opens for an address.</summary>
[NotInParallel(nameof(UriLoaderTests))]
public sealed class UriLoaderTests
{
    /// <summary>The content of the opened files.</summary>
    private const string Content = "GIF content";

    /// <summary>The start of a successful answer.</summary>
    private const string Success = "HTTP/1.1 200 OK\r\nConnection: close\r\n";

    /// <summary>The progress at the end.</summary>
    private const int Complete = 100;

    /// <summary>The longest wait for a download.</summary>
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    /// <summary>A relative address belongs to its markup, or else to the application.</summary>
    /// <param name="source">The address.</param>
    /// <param name="baseUri">The address of the markup, or null.</param>
    /// <param name="expected">The expected address.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("https://example.com/a.gif", "ms-appx:///Views/Page.xaml", "https://example.com/a.gif")]
    [Arguments("Assets/a.gif", null, "ms-appx:///Assets/a.gif")]
    [Arguments("/Assets/a.gif", "ms-appx:///Views/Page.xaml", "ms-appx:///Assets/a.gif")]
    [Arguments("a.gif", "ms-appx:///Views/Page.xaml", "ms-appx:///Views/a.gif")]
    public async Task Resolve_MakesAddressesAbsolute(string source, string? baseUri, string expected)
    {
        var resolved = UriLoader.Resolve(new(source, UriKind.RelativeOrAbsolute), baseUri is null ? null : new(baseUri));

        await Assert.That(resolved!.AbsoluteUri).IsEqualTo(expected);
    }

    /// <summary>No source has no address.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Resolve_AcceptsAMissingSource() =>
        await Assert.That(UriLoader.Resolve(null, null)).IsNull();

    /// <summary>The path follows the application folder, without the prefix of a resource address.</summary>
    /// <param name="address">The address.</param>
    /// <param name="folder">The expected folder below that of the application.</param>
    /// <param name="file">The expected file name.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("ms-appx:///Assets/a.gif", "Assets", "a.gif")]
    [Arguments("ms-appx:///My%20Assets/%C3%A9.gif", "My Assets", "é.gif")]
    [Arguments("ms-resource:///Files/Assets/a.gif", "Assets", "a.gif")]
    [Arguments("ms-resource:///files/Assets/a.gif", "Assets", "a.gif")]
    [Arguments("ms-appx:///Files/a.gif", "Files", "a.gif")]
    public async Task GetApplicationFilePath_FindsTheFile(string address, string folder, string file) =>
        await Assert.That(UriLoader.GetApplicationFilePath(new(address), "app")).IsEqualTo(Path.Combine("app", folder, file));

    /// <summary>Progress is a whole percentage, or -1 without a size.</summary>
    /// <param name="copied">The number of bytes so far.</param>
    /// <param name="length">The size.</param>
    /// <param name="expected">The expected percentage.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0L, 200L, 0)]
    [Arguments(199L, 200L, 99)]
    [Arguments(200L, 200L, 100)]
    [Arguments(5_000_000_000L, 10_000_000_000L, 50)]
    [Arguments(5L, 0L, -1)]
    [Arguments(5L, -1L, -1)]
    public async Task GetPercentage_ShowsTheProgress(long copied, long length, int expected) =>
        await Assert.That(UriLoader.GetPercentage(copied, length)).IsEqualTo(expected);

    /// <summary>The name depends on the whole address and is safe for a file.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetCacheFileName_DependsOnTheAddress()
    {
        var name = UriLoader.GetCacheFileName(new("https://example.com/a.gif?size=1"));

        await Assert.That(name).Matches("^[0-9A-F]{64}$");
        await Assert.That(UriLoader.GetCacheFileName(new("https://example.com/a.gif?size=1"))).IsEqualTo(name);
        await Assert.That(UriLoader.GetCacheFileName(new("https://example.com/a.gif?size=2"))).IsNotEqualTo(name);
    }

    /// <summary>A file address opens the file.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OpensAFile()
    {
        using var folder = new CacheFolder();
        var path = Path.Combine(folder.Location, "my file.gif");
        await File.WriteAllTextAsync(path, Content);

        await Assert.That(await ReadText(new(path), null)).IsEqualTo(Content);
    }

    /// <summary>A relative address opens a file next to the application.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OpensAnApplicationFile()
    {
        var name = Path.GetFileName(typeof(UriLoaderTests).Assembly.Location);

        await using var stream = await UriLoader.GetStreamFromUriAsync(new(name, UriKind.Relative), null);

        await Assert.That(stream.Length).IsEqualTo(new FileInfo(Path.Combine(AppContext.BaseDirectory, name)).Length);
    }

    /// <summary>Other addresses are not supported.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_RejectsOtherSchemes() =>
        await Assert.That(static async () => await UriLoader.GetStreamFromUriAsync(new("ftp://example.com/a.gif"), null))
            .Throws<NotSupportedException>();

    /// <summary>A download reports its progress and is kept, so the second read needs no server.</summary>
    /// <param name="header">The header that declares the size, or nothing.</param>
    /// <param name="expected">The expected progress of the download.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("Content-Length: 11\r\n", 100)]
    [Arguments("", -1)]
    public async Task GetStreamFromUriAsync_CachesADownload(string header, int expected)
    {
        using var folder = new CacheFolder();
        var first = new ProgressLog();
        var second = new ProgressLog();
        var (address, answer) = Serve($"{Success}{header}\r\n{Content}");
        var downloaded = await ReadText(address, first);
        await answer;

        await Assert.That(downloaded).IsEqualTo(Content);
        await Assert.That(first.Values).Contains(expected);
        await Assert.That(first.Values[^1]).IsEqualTo(Complete);
        await Assert.That(await ReadText(address, second)).IsEqualTo(Content);
        await Assert.That(string.Join(' ', second.Values)).IsEqualTo("100");
        await Assert.That(Directory.GetFiles(folder.Location).Length).IsEqualTo(1);
    }

    /// <summary>A failed download leaves nothing in the cache.</summary>
    /// <param name="response">The answer of the server.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("HTTP/1.1 404 Not Found\r\nConnection: close\r\nContent-Length: 0\r\n\r\n")]
    [Arguments("HTTP/1.1 200 OK\r\nConnection: close\r\nContent-Length: 50\r\n\r\nGIF")]
    public async Task GetStreamFromUriAsync_DoesNotCacheAFailure(string response)
    {
        using var folder = new CacheFolder();
        var (address, answer) = Serve(response);
        await Assert.That(async () => await ReadText(address, null)).ThrowsException();
        await answer;

        await Assert.That(Directory.GetFiles(folder.Location)).IsEmpty();
    }

    /// <summary>Reads the text at an address.</summary>
    /// <param name="address">The address.</param>
    /// <param name="progress">Receives the progress.</param>
    /// <returns>The text.</returns>
    private static async Task<string> ReadText(Uri address, IProgress<int>? progress)
    {
        await using var stream = await UriLoader.GetStreamFromUriAsync(address, progress).WaitAsync(Timeout);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }

    /// <summary>Starts a local server for one request.</summary>
    /// <param name="response">The answer.</param>
    /// <returns>The address of a file on the server, and the completion of the answer.</returns>
    private static (Uri Address, Task Completion) Serve(string response)
    {
        var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        return (new($"http://{server.LocalEndpoint}/a.gif"), Answer(server, response));
    }

    /// <summary>Answers one request.</summary>
    /// <param name="server">The server.</param>
    /// <param name="response">The answer.</param>
    /// <returns>The completion of the answer.</returns>
    private static async Task Answer(TcpListener server, string response)
    {
        using var client = await Accept(server);
        await using var stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.ASCII);
        while (!string.IsNullOrEmpty(await reader.ReadLineAsync().WaitAsync(Timeout)))
        {
            // The request does not matter.
        }

        await stream.WriteAsync(Encoding.ASCII.GetBytes(response));
    }

    /// <summary>Accepts one connection and closes the server.</summary>
    /// <param name="server">The server.</param>
    /// <returns>The connection.</returns>
    private static async Task<TcpClient> Accept(TcpListener server)
    {
        try
        {
            return await server.AcceptTcpClientAsync().WaitAsync(Timeout);
        }
        finally
        {
            server.Dispose();
        }
    }

    /// <summary>A new folder that is the download cache until the end of a test.</summary>
    private sealed class CacheFolder : IDisposable
    {
        /// <summary>The cache before the test.</summary>
        private readonly string _previous = UriLoader.DownloadCacheLocation;

        /// <summary>The folder.</summary>
        private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory();

        /// <summary>Initializes a new instance of the <see cref="CacheFolder"/> class.</summary>
        internal CacheFolder() => UriLoader.DownloadCacheLocation = _folder.FullName;

        /// <summary>Gets the path of the folder.</summary>
        internal string Location => _folder.FullName;

        /// <inheritdoc />
        public void Dispose()
        {
            UriLoader.DownloadCacheLocation = _previous;
            _folder.Delete(true);
        }
    }

    /// <summary>Keeps the reported percentages in order.</summary>
    private sealed class ProgressLog : IProgress<int>
    {
        /// <summary>Gets the percentages.</summary>
        internal List<int> Values { get; } = [];

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Report(int value) => Values.Add(value);
    }
}
