// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Windows.Storage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Opens image streams from files, the application's files or cached web downloads.</summary>
internal static class UriLoader
{
    /// <summary>The completed download percentage.</summary>
    private const int CompletedDownloadPercentage = 100;

    /// <summary>The progress report for a download of unknown size.</summary>
    private const int UnknownDownloadPercentage = -1;

    /// <summary>The size of the download buffer in bytes.</summary>
    private const int DownloadBufferSize = 81_920;

    /// <summary>The scheme of files in the application package or folder.</summary>
    private const string ApplicationScheme = "ms-appx";

    /// <summary>The scheme that markup uses when it resolves a relative address of an application file.</summary>
    private const string ResourceScheme = "ms-resource";

    /// <summary>The scheme of files in the application's data folders.</summary>
    private const string ApplicationDataScheme = "ms-appdata";

    /// <summary>The first part of an application file's path in a resource address.</summary>
    private const string ResourceFilesPrefix = "Files/";

    /// <summary>The HTTP client shared by GIF downloads.</summary>
    private static readonly HttpClient HttpClient = new();

    /// <summary>Gets or sets the folder used to cache web downloads. The default is the system temporary folder.</summary>
    internal static string DownloadCacheLocation { get; set; } = Path.GetTempPath();

    /// <summary>Opens an image stream and caches the download if it came from the web.</summary>
    /// <param name="uri">The address of a file, an application file or a web resource. A relative address names an application file.</param>
    /// <param name="progress">Receives download percentages, or -1 if the size is unknown. May be null.</param>
    /// <returns>A task that yields the open stream. The caller must dispose it.</returns>
    /// <exception cref="FileNotFoundException">The application has no such file.</exception>
    /// <exception cref="NotSupportedException">The address uses an unknown scheme.</exception>
    internal static Task<Stream> GetStreamFromUriAsync(Uri uri, IProgress<int>? progress)
    {
        var address = uri.IsAbsoluteUri ? uri : Resolve(uri, null)!;
        return address.Scheme switch
        {
            "http" or "https" => GetNetworkStreamAsync(address, progress),
            "file" => Task.FromResult<Stream>(File.OpenRead(address.LocalPath)),
            ApplicationScheme or ResourceScheme => GetApplicationStreamAsync(address),
            ApplicationDataScheme => GetStorageStreamAsync(address),
            _ => throw new NotSupportedException(
                "Only ms-appx:, ms-resource:, ms-appdata:, file:, http: and https: URIs are supported"),
        };
    }

    /// <summary>Makes a source address absolute.</summary>
    /// <param name="source">The address as the user wrote it.</param>
    /// <param name="baseUri">The address of the markup that names the source, or null if it is unknown.</param>
    /// <returns>The absolute address. Without a base address, a relative source names a file of the application.</returns>
    internal static Uri? Resolve(Uri? source, Uri? baseUri) =>
        source is null || source.IsAbsoluteUri ? source : new(baseUri ?? new($"{ApplicationScheme}:///"), source);

    /// <summary>Finds where an application file is on disk.</summary>
    /// <param name="uri">The application or resource address.</param>
    /// <param name="applicationFolder">The folder that holds the application.</param>
    /// <returns>The full path of the file.</returns>
    internal static string GetApplicationFilePath(Uri uri, string applicationFolder)
    {
        var path = Uri.UnescapeDataString(uri.AbsolutePath).TrimStart('/');
        if (uri.Scheme == ResourceScheme && path.StartsWith(ResourceFilesPrefix, StringComparison.OrdinalIgnoreCase))
        {
            path = path[ResourceFilesPrefix.Length..];
        }

        return Path.Combine(applicationFolder, path.Replace('/', Path.DirectorySeparatorChar));
    }

    /// <summary>Works out the percentage to report while a download runs.</summary>
    /// <param name="copied">The number of bytes received.</param>
    /// <param name="length">The size of the download, or zero if it is unknown.</param>
    /// <returns>The percentage, or -1 if the size is unknown.</returns>
    internal static int GetPercentage(long copied, long length) =>
        length > 0 ? (int)(CompletedDownloadPercentage * copied / length) : UnknownDownloadPercentage;

    /// <summary>Derives a cache file name from the full URI.</summary>
    /// <param name="uri">The absolute URI to hash.</param>
    /// <returns>The SHA-256 hash as uppercase hexadecimal text, without a file extension.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetCacheFileName(Uri uri) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(uri.AbsoluteUri)));

    /// <summary>Opens a cached image or downloads it before opening.</summary>
    /// <param name="uri">The absolute HTTP or HTTPS address.</param>
    /// <param name="progress">Receives download updates when supplied. A cache hit only reports 100.</param>
    /// <returns>A task that yields the open cache stream.</returns>
    private static async Task<Stream> GetNetworkStreamAsync(Uri uri, IProgress<int>? progress)
    {
        _ = Directory.CreateDirectory(DownloadCacheLocation);
        var path = Path.Combine(DownloadCacheLocation, GetCacheFileName(uri));
        if (!File.Exists(path))
        {
            await DownloadAsync(uri, path, progress).ConfigureAwait(false);
        }

        var stream = File.OpenRead(path);
        progress?.Report(CompletedDownloadPercentage);
        return stream;
    }

    /// <summary>Downloads an image. The cache file appears only when the download is complete.</summary>
    /// <param name="uri">The absolute HTTP or HTTPS address.</param>
    /// <param name="path">The path of the cache file.</param>
    /// <param name="progress">Receives the percentage after each copied chunk, or -1 if the size is unknown. May be null.</param>
    /// <returns>A task that completes when the cache file is ready.</returns>
    private static async Task DownloadAsync(Uri uri, string path, IProgress<int>? progress)
    {
        var temporaryPath = $"{path}.{Guid.NewGuid():N}";
        try
        {
            using var response = await HttpClient
                .GetAsync(uri, HttpCompletionOption.ResponseHeadersRead)
                .ConfigureAwait(false);
            _ = response.EnsureSuccessStatusCode();
            var length = response.Content.Headers.ContentLength ?? 0;
            await using (var source = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            await using (var target = File.Create(temporaryPath))
            {
                await CopyAsync(source, target, length, progress).ConfigureAwait(false);
            }

            PublishCacheFile(temporaryPath, path);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    /// <summary>Copies a download and reports its progress.</summary>
    /// <param name="source">The stream to read.</param>
    /// <param name="target">The stream to write.</param>
    /// <param name="length">The size of the download, or zero if it is unknown.</param>
    /// <param name="progress">Receives the percentage after each copied chunk. May be null.</param>
    /// <returns>A task that completes after the last write.</returns>
    private static async Task CopyAsync(Stream source, Stream target, long length, IProgress<int>? progress)
    {
        var buffer = new byte[DownloadBufferSize];
        long copied = 0;
        for (var read = await source.ReadAsync(buffer).ConfigureAwait(false);
            read > 0;
            read = await source.ReadAsync(buffer).ConfigureAwait(false))
        {
            await target.WriteAsync(buffer.AsMemory(0, read)).ConfigureAwait(false);
            copied += read;
            progress?.Report(GetPercentage(copied, length));
        }
    }

    /// <summary>Gives a finished download its cache name, unless another download of the same address was faster.</summary>
    /// <param name="temporaryPath">The path of the finished download.</param>
    /// <param name="path">The path of the cache file.</param>
    private static void PublishCacheFile(string temporaryPath, string path)
    {
        try
        {
            File.Move(temporaryPath, path);
        }
        catch (IOException) when (File.Exists(path)) { }
    }

    /// <summary>Opens a file that ships with the application.</summary>
    /// <param name="uri">The application or resource address.</param>
    /// <returns>A task that yields the open stream.</returns>
    /// <exception cref="FileNotFoundException">The application has no such file.</exception>
    private static async Task<Stream> GetApplicationStreamAsync(Uri uri)
    {
        var path = GetApplicationFilePath(uri, AppContext.BaseDirectory);
        if (File.Exists(path))
        {
            return File.OpenRead(path);
        }

        try
        {
            // The package can hold the file under a qualified name, such as one for a display scale.
            return await GetStorageStreamAsync(uri).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            throw new FileNotFoundException("Cannot find file with the specified URI", path, exception);
        }
    }

    /// <summary>Opens a file through the application's package identity.</summary>
    /// <param name="uri">The application or application data address.</param>
    /// <returns>A task that yields the open stream.</returns>
    private static async Task<Stream> GetStorageStreamAsync(Uri uri)
    {
        var file = await StorageFile.GetFileFromApplicationUriAsync(uri);
        return await file.OpenStreamForReadAsync().ConfigureAwait(false);
    }
}
