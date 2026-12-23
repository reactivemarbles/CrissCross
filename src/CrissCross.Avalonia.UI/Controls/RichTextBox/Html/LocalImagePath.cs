// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Finds the files on this computer that a document names as its images.</summary>
/// <remarks>
/// Windows signs in to a file server as soon as a path on it is opened, so a document could learn who the user is by naming its own server.
/// A network path is therefore never a local one.
/// </remarks>
internal static class LocalImagePath
{
    /// <summary>Gets the path of a local image.</summary>
    /// <param name="source">The image source from the document.</param>
    /// <returns>The path, or <see langword="null"/> when the source is on the network or is not a file.</returns>
    internal static string? Get(string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return null;
        }

        var path = source;
        if (Uri.TryCreate(source, UriKind.Absolute, out var uri))
        {
            if (!uri.IsFile || uri.IsUnc)
            {
                return null;
            }

            path = uri.LocalPath;
        }

        return IsNetworkPath(path) ? null : path;
    }

    /// <summary>Determines whether Windows would read a path from the network, or as a device path that can name the network.</summary>
    /// <param name="path">The path.</param>
    /// <returns><see langword="true"/> when the path starts with two slashes of either kind.</returns>
    internal static bool IsNetworkPath(string path)
    {
        var text = path.AsSpan().TrimStart();
        return text is ['\\' or '/', '\\' or '/', ..];
    }
}
