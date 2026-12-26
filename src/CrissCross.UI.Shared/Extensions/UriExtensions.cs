// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Checks URI suffixes and combines or removes URI path segments.</summary>
public static class UriExtensions
{
    /// <summary>Adds operations for inspecting and combining URIs.</summary>
    /// <param name="uri">The URI to inspect or use as a base.</param>
    extension(Uri uri)
    {
        /// <summary>Trims the length of the last path segment from the URI text.</summary>
        /// <returns>The resulting URI, or the original if it has fewer than two path segments.</returns>
        /// <exception cref="ArgumentNullException">The URI is null.</exception>
        /// <exception cref="InvalidOperationException">The URI is relative.</exception>
        /// <remarks>Use a URI without a query or fragment when removing a path segment. The trim starts at the end of the full URI text.</remarks>
        public Uri TrimLastSegment()
        {
            ArgumentExceptionHelper.ThrowIfNull(uri);

            if (uri.Segments.Length < 2)
            {
                return uri;
            }

#if NET5_0_OR_GREATER
            var uriLastSegmentLength = uri.Segments[^1].Length;
#else
            var uriLastSegmentLength = uri.Segments[uri.Segments.Length - 1].Length;
#endif
            var uriOriginalString = uri.ToString();

            return new(
                uriOriginalString!.Substring(0, uriOriginalString.Length - uriLastSegmentLength),
                UriKind.RelativeOrAbsolute);
        }

        /// <summary>Checks the end of the URI text with an ordinal, case-sensitive comparison.</summary>
        /// <param name="value">The suffix to match.</param>
        /// <returns><see langword="true"/> if a URI is present and its text ends with the suffix; otherwise, <see langword="false"/>.</returns>
        public bool EndsWith(string value) => uri?.ToString().EndsWith(value, System.StringComparison.Ordinal) == true;

        /// <summary>Appends path segments to the absolute URI text, separated by forward slashes.</summary>
        /// <param name="segments">The segments to append in order. Leading slashes and backslashes are removed from each segment.</param>
        /// <returns>A new absolute URI built from the trimmed base text and supplied segments.</returns>
        /// <exception cref="ArgumentNullException">The base URI is null.</exception>
        /// <exception cref="InvalidOperationException">The base URI is relative.</exception>
        public Uri Append(params string[] segments)
        {
            ArgumentExceptionHelper.ThrowIfNull(uri);

            StringBuilder path = new(uri.AbsoluteUri.TrimEnd('/', '\\'));
            foreach (var segment in segments)
            {
                _ = path.Append('/').Append(segment.TrimStart('/', '\\'));
            }

            return new(path.ToString());
        }

        /// <summary>Joins the text of two URIs with a forward slash, without resolving one against the other.</summary>
        /// <param name="value">The URI to append.</param>
        /// <returns>A new relative or absolute URI from the joined text.</returns>
        /// <exception cref="ArgumentNullException">Either URI is null.</exception>
        public Uri Append(Uri value)
        {
            ArgumentExceptionHelper.ThrowIfNull(uri);

            ArgumentExceptionHelper.ThrowIfNull(value);

            return new(
                $"{uri.ToString().TrimEnd('/').TrimEnd('\\')}/{value.ToString().TrimStart('/').TrimStart('\\')}",
                UriKind.RelativeOrAbsolute);
        }
    }
}
