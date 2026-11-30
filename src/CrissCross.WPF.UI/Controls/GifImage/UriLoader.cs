// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Packaging;
using System.Net.Http;
using System.Security.Cryptography;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Extensions;
#else
using CrissCross.WPF.UI.Controls.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Opens image streams from files, application resources or cached web downloads.</summary>
internal static class UriLoader
{
    /// <summary>The completed download percentage.</summary>
    private const int CompletedDownloadPercentage = 100;

    /// <summary>The number of hexadecimal characters used for one byte.</summary>
    private const int HexCharactersPerByte = 2;

    /// <summary>The HTTP client shared by GIF downloads.</summary>
    private static readonly HttpClient HttpClient = new();

    /// <summary>Gets or sets the folder used to cache web downloads. The default is the system temporary folder.</summary>
    internal static string DownloadCacheLocation { get; set; } = Path.GetTempPath();

    /// <summary>Opens an image stream and caches the download if it came from the web.</summary>
    /// <param name="uri">The absolute file, pack, HTTP or HTTPS URI.</param>
    /// <param name="progress">Receives download percentages, or -1 if the size is unknown. May be null.</param>
    /// <returns>A task that yields the open stream. The caller must dispose it.</returns>
    internal static Task<Stream> GetStreamFromUriAsync(Uri uri, IProgress<int>? progress) => uri.IsAbsoluteUri && (uri.Scheme == "http" || uri.Scheme == "https")
        ? GetNetworkStreamAsync(uri, progress)!
        : GetStreamFromUriCoreAsync(uri);

    /// <summary>Opens a cached image or downloads it before opening.</summary>
    /// <param name="uri">The absolute HTTP or HTTPS address.</param>
    /// <param name="progress">Receives download updates when supplied. A cache hit only reports 100.</param>
    /// <returns>A task that yields the open cache stream, or null if the file is absent when opened.</returns>
    private static async Task<Stream?> GetNetworkStreamAsync(Uri uri, IProgress<int>? progress)
    {
        var cacheFileName = GetCacheFileName(uri);
        var cacheStream = await OpenTempFileStreamAsync(cacheFileName);
        if (cacheStream is null)
        {
            await DownloadToCacheFileAsync(uri, cacheFileName, progress);
            cacheStream = await OpenTempFileStreamAsync(cacheFileName);
        }

        progress?.Report(CompletedDownloadPercentage);
        return cacheStream;
    }

    /// <summary>Downloads an image to its cache file and removes the file if the transfer fails.</summary>
    /// <param name="uri">The absolute HTTP or HTTPS address.</param>
    /// <param name="fileName">The file name within the download cache.</param>
    /// <param name="progress">Receives the percentage after each copied chunk, or -1 if the size is unknown. May be null.</param>
    /// <returns>A task that completes after the data is written and the file is closed.</returns>
    private static async Task DownloadToCacheFileAsync(Uri uri, string fileName, IProgress<int>? progress)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            var response = await HttpClient.SendAsync(request);
            _ = response.EnsureSuccessStatusCode();
            var length = response.Content.Headers.ContentLength ?? 0;
#if NET8_0_OR_GREATER
            await using var responseStream = await response.Content.ReadAsStreamAsync();
            await using var fileStream = await CreateTempFileStreamAsync(fileName);
#else
            using var responseStream = await response.Content.ReadAsStreamAsync();
            using var fileStream = await CreateTempFileStreamAsync(fileName);
#endif
            var absoluteProgress = default(IProgress<long>)!;
            if (progress is not null)
            {
                absoluteProgress = new Progress<long>(bytesCopied =>
                {
                    if (length > 0)
                    {
                        progress.Report((int)(CompletedDownloadPercentage * bytesCopied / length));
                    }
                    else
                    {
                        progress.Report(-1);
                    }
                });
            }

            await responseStream.CopyToAsync(fileStream, absoluteProgress);
        }
        catch
        {
            DeleteTempFile(fileName);
            throw;
        }
    }

    /// <summary>Opens a local file, application resource or site-of-origin resource.</summary>
    /// <param name="uri">The absolute file or pack URI.</param>
    /// <returns>A task that yields the open stream. The caller must dispose it.</returns>
    /// <exception cref="FileNotFoundException">The requested file or resource does not exist.</exception>
    /// <exception cref="NotSupportedException">The URI uses a scheme other than file or pack.</exception>
    private static Task<Stream> GetStreamFromUriCoreAsync(Uri uri)
    {
        if (uri.Scheme == PackUriHelper.UriSchemePack)
        {
            var sri =
                uri.Authority == "siteoforigin:,,,"
                    ? Application.GetRemoteStream(uri)
                    : Application.GetResourceStream(uri);

            if (sri is not null)
            {
                return Task.FromResult(sri.Stream);
            }

            throw new FileNotFoundException("Cannot find file with the specified URI");
        }

        if (uri.Scheme == Uri.UriSchemeFile)
        {
            return Task.FromResult<Stream>(File.OpenRead(uri.LocalPath));
        }

        throw new NotSupportedException("Only pack:, file:, http: and https: URIs are supported");
    }

    /// <summary>Ensures the cache directory exists and opens a cached download for reading.</summary>
    /// <param name="fileName">The file name within the download cache.</param>
    /// <returns>A completed task containing a read-only stream, or null if the file does not exist.</returns>
    private static Task<Stream?> OpenTempFileStreamAsync(string fileName)
    {
        if (!Directory.Exists(DownloadCacheLocation))
        {
            _ = Directory.CreateDirectory(DownloadCacheLocation);
        }

        var path = Path.Combine(DownloadCacheLocation, fileName);
        Stream? stream = default;
        try
        {
            stream = File.OpenRead(path);
        }
        catch (FileNotFoundException) { }

        return Task.FromResult(stream);
    }

    /// <summary>Opens a cache file for writing and clears any content in the file.</summary>
    /// <param name="fileName">The file name within the download cache.</param>
    /// <returns>A completed task containing the writable stream.</returns>
    private static Task<Stream> CreateTempFileStreamAsync(string fileName)
    {
        var path = Path.Combine(DownloadCacheLocation, fileName);
        Stream stream = File.OpenWrite(path);
        stream.SetLength(0);
        return Task.FromResult(stream);
    }

    /// <summary>Removes the cache entry if it exists.</summary>
    /// <param name="fileName">The file name within the download cache.</param>
    private static void DeleteTempFile(string fileName)
    {
        var path = Path.Combine(DownloadCacheLocation, fileName);
        if (!File.Exists(path))
        {
            return;
        }

        File.Delete(path);
    }

    /// <summary>Derives a cache file name from the full URI.</summary>
    /// <param name="uri">The absolute URI to hash.</param>
    /// <returns>The SHA-256 hash as uppercase hexadecimal text, without a file extension.</returns>
    private static string GetCacheFileName(Uri uri)
    {
        // Use SHA256 instead of SHA1 to address CA5350
        var bytes = Encoding.UTF8.GetBytes(uri.AbsoluteUri);
#if NET5_0_OR_GREATER
        var hash = SHA256.HashData(bytes);
#else
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(bytes);
#endif
        return ToHex(hash);
    }

    /// <summary>Formats bytes as uppercase hexadecimal without separators.</summary>
    /// <param name="bytes">The data to format in byte order.</param>
    /// <returns>Two hexadecimal characters per byte.</returns>
    private static string ToHex(byte[] bytes)
    {
        StringBuilder text = new(bytes.Length * HexCharactersPerByte);
        foreach (var value in bytes)
        {
            _ = text.Append(value.ToString("X2", CultureInfo.InvariantCulture));
        }

        return text.ToString();
    }
}
