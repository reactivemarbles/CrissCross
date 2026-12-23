// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform.Storage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the helper types of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>A saved editor state for undo and redo.</summary>
    /// <param name="Html">The document HTML.</param>
    /// <param name="SelectionStart">The selection start position.</param>
    /// <param name="SelectionEnd">The selection end position.</param>
    /// <param name="CaretIndex">The caret position.</param>
    private readonly record struct RichTextHistoryEntry(
        string Html,
        int SelectionStart,
        int SelectionEnd,
        int CaretIndex);

    /// <summary>Checks clipboard, drag and drop, file and image content for the editor.</summary>
    internal static class RichTextHelpers
    {
        /// <summary>The file extensions that are accepted as text files.</summary>
        private static readonly string[] SupportedTextFileExtensions =
        [
            ".txt",
            ".md",
            ".markdown",
            ".csv",
            ".log",
            ".json",
            ".xml",
            ".html",
            ".htm",
            ".rtf",];

        /// <summary>Expected signature at the start of a PNG image.</summary>
        private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        /// <summary>Expected signature at the start of a JPEG image.</summary>
        private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];

        /// <summary>Sets drag and drop availability on a control when it exists.</summary>
        /// <param name="control">The target control.</param>
        /// <param name="allowDrop">Whether drag and drop is allowed.</param>
        internal static void SetAllowDrop(Control? control, bool allowDrop)
        {
            if (control is null)
            {
                return;
            }

            DragDrop.SetAllowDrop(control, allowDrop);
        }

        /// <summary>Determines whether a context menu header controls formatting.</summary>
        /// <param name="header">The menu header.</param>
        /// <returns><see langword="true"/> when the header represents a formatting command.</returns>
        internal static bool IsFormattingMenuHeader(string? header) =>
            header
                is "Bold"
                    or "Italic"
                    or "Underline"
                    or "Strikethrough"
                    or "Font"
                    or "Font Size"
                    or "Foreground"
                    or "Highlight";

        /// <summary>Determines whether one segment contains formatting.</summary>
        /// <param name="segment">The segment to inspect.</param>
        /// <returns><see langword="true"/> when formatting is present.</returns>
        internal static bool HasFormatting(TextSegment segment) =>
            HasCharacterFormatting(segment)
            || HasObjectFormatting(segment)
            || segment.ParagraphAlignment.HasValue;

        /// <summary>Gets the path of a storage item.</summary>
        /// <param name="file">The storage item.</param>
        /// <returns>The local path when there is one. Otherwise the path part of the item URI.</returns>
        internal static string? GetStorageItemPath(IStorageItem file)
        {
            var localPath = file.TryGetLocalPath();
            if (!string.IsNullOrWhiteSpace(localPath))
            {
                return localPath;
            }

            return file.Path.IsAbsoluteUri ? file.Path.AbsolutePath : file.Path.ToString();
        }

        /// <summary>Creates an image source for a storage file after checking its extension and content.</summary>
        /// <param name="file">The image file.</param>
        /// <returns>
        /// A file URI for a valid local image, a data URI for a valid image on a file server or with no local path, or the web address of an HTTP or HTTPS file that cannot be checked.
        /// Otherwise <see langword="null"/>.
        /// </returns>
        internal static async Task<string?> TryCreateImageSourceAsync(IStorageFile file)
        {
            var path = GetStorageItemPath(file);
            if (!IsSupportedImagePath(path))
            {
                return null;
            }

            var dataUri = await TryCreateImageDataUriAsync(file.OpenReadAsync, path).ConfigureAwait(true);
            if (!string.IsNullOrWhiteSpace(dataUri))
            {
                var localPath = file.TryGetLocalPath();
                return string.IsNullOrWhiteSpace(localPath) || LocalImagePath.IsNetworkPath(localPath)
                    ? dataUri
                    : new Uri(localPath, UriKind.Absolute).AbsoluteUri;
            }

            return file.Path.Scheme is "http" or "https" ? file.Path.AbsoluteUri : null;
        }

        /// <summary>Makes a simple guess whether text is HTML.</summary>
        /// <param name="text">The text to test.</param>
        /// <returns><see langword="true"/> when the text contains both angle bracket characters.</returns>
        internal static bool LooksLikeHtml(string text) =>
            text.Contains('<', StringComparison.Ordinal)
            && text.Contains('>', StringComparison.Ordinal);

        /// <summary>Removes any clipboard wrapper from text.</summary>
        /// <param name="textPayload">The clipboard or dropped text. May be <see langword="null"/>.</param>
        /// <returns>The extracted fragment, or the original text when the fragment is blank. Blank input gives an empty string.</returns>
        internal static string NormalizeClipboardText(string? textPayload)
        {
            if (string.IsNullOrWhiteSpace(textPayload))
            {
                return string.Empty;
            }

            var fragment = HtmlClipboardUtilities.ExtractFragment(textPayload);
            return string.IsNullOrWhiteSpace(fragment) ? textPayload : fragment;
        }

        /// <summary>Determines whether the editor accepts an image source.</summary>
        /// <param name="source">A data URI, URI or file path. May be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> for an image data URI that has data, or a URI or path with a supported image extension.</returns>
        internal static bool IsSupportedImageSource(string? source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return false;
            }

            var value = source.Trim();
            if (value.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
            {
                return value.Contains(";base64,", StringComparison.OrdinalIgnoreCase)
                    || value.Contains(',', StringComparison.Ordinal);
            }

            if (Uri.TryCreate(value, UriKind.Absolute, out var uri))
            {
                return IsSupportedImagePath(uri.IsFile ? uri.LocalPath : uri.AbsolutePath);
            }

            return IsSupportedImagePath(value);
        }

        /// <summary>Determines whether a path has a supported image extension, ignoring case.</summary>
        /// <param name="path">The path to test. May be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> for .png, .jpg, .jpeg, .gif, .bmp or .webp.</returns>
        internal static bool IsSupportedImagePath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            var extension = Path.GetExtension(path) ?? string.Empty;
            return extension.Equals(".png", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".gif", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase)
                || extension.Equals(".webp", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Determines whether a path has a supported text file extension, ignoring case.</summary>
        /// <param name="path">The path to test. May be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> for .txt, .md, .markdown, .csv, .log, .json, .xml, .html, .htm or .rtf.</returns>
        internal static bool IsSupportedTextFilePath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            var extension = Path.GetExtension(path) ?? string.Empty;
            foreach (var supportedExtension in SupportedTextFileExtensions)
            {
                if (extension.Equals(supportedExtension, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Creates an HTML image element.</summary>
        /// <param name="imageSource">The image source. Double quote characters in it are encoded.</param>
        /// <returns>The image element.</returns>
        internal static string CreateImageHtml(string imageSource) =>
            $"<img src=\"{imageSource.Replace("\"", "%22", StringComparison.Ordinal)}\" />";

        /// <summary>Gets the media type of an image from its file extension.</summary>
        /// <param name="path">The image path.</param>
        /// <returns>The media type, or <c>image/png</c> for any unknown extension.</returns>
        internal static string GetImageMimeType(string? path) => Path.GetExtension(path)?.ToUpperInvariant() switch
        {
            ".JPG" or ".JPEG" => "image/jpeg",
            ".GIF" => "image/gif",
            ".BMP" => "image/bmp",
            ".WEBP" => "image/webp",
            _ => "image/png",
        };

        /// <summary>Reads an image file into a Base64 data URI.</summary>
        /// <param name="open">Opens the image file.</param>
        /// <param name="path">The image path, which gives the expected image type.</param>
        /// <returns>The data URI, or <see langword="null"/> when the file cannot be read or its content does not match its extension.</returns>
        internal static async Task<string?> TryCreateImageDataUriAsync(Func<Task<Stream>> open, string? path)
        {
            try
            {
                await using var stream = await open().ConfigureAwait(true);
                await using var buffer = new MemoryStream();
                await stream.CopyToAsync(buffer).ConfigureAwait(true);
                var bytes = buffer.ToArray();
                return HasExpectedImageSignature(bytes, path) ? $"data:{GetImageMimeType(path)};base64,{Convert.ToBase64String(bytes)}" : null;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException or ArgumentException)
            {
                return null;
            }
        }

        /// <summary>Reads a text file that is not too large.</summary>
        /// <param name="getSize">Gets the size of the file in bytes, or <see langword="null"/> when it is not known.</param>
        /// <param name="open">Opens the file.</param>
        /// <param name="limit">The largest size to read, in bytes.</param>
        /// <returns>The text, or <see langword="null"/> when the file is too large or cannot be read.</returns>
        internal static async Task<string?> TryReadTextAsync(Func<Task<ulong?>> getSize, Func<Task<Stream>> open, long limit)
        {
            try
            {
                if (await getSize().ConfigureAwait(true) > (ulong)limit)
                {
                    return null;
                }

                await using var stream = await open().ConfigureAwait(true);
                if (stream.CanSeek && stream.Length > limit)
                {
                    return null;
                }

                using var reader = new StreamReader(stream, Encoding.UTF8, true);
                var text = await reader.ReadToEndAsync().ConfigureAwait(true);
                return Encoding.UTF8.GetByteCount(text) <= limit ? text : null;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Determines whether one segment contains character formatting.</summary>
        /// <param name="segment">The segment to inspect.</param>
        /// <returns><see langword="true"/> when character formatting is present.</returns>
        private static bool HasCharacterFormatting(TextSegment segment) =>
            segment.IsBold
            || segment.IsItalic
            || segment.IsUnderline
            || segment.IsStrikethrough
            || segment.Foreground is not null
            || segment.Background is not null
            || segment.FontSize.HasValue
            || segment.FontFamily is not null;

        /// <summary>Determines whether one segment contains object formatting.</summary>
        /// <param name="segment">The segment to inspect.</param>
        /// <returns><see langword="true"/> when object formatting is present.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool HasObjectFormatting(TextSegment segment) => segment.IsImage;

        /// <summary>Checks that file content starts with the signature expected for its image extension.</summary>
        /// <param name="bytes">The image file bytes.</param>
        /// <param name="path">The image file path.</param>
        /// <returns><see langword="true"/> when the signature matches; <see langword="false"/> when it does not or the extension is unknown.</returns>
        private static bool HasExpectedImageSignature(ReadOnlySpan<byte> bytes, string? path)
        {
            var extension = Path.GetExtension(path) ?? string.Empty;
            return extension.ToUpperInvariant() switch
            {
                ".PNG" => bytes.StartsWith(PngSignature),
                ".JPG" or ".JPEG" => bytes.StartsWith(JpegSignature),
                ".GIF" => bytes.StartsWith("GIF87a"u8) || bytes.StartsWith("GIF89a"u8),
                ".BMP" => bytes.StartsWith("BM"u8),
                ".WEBP" => HasWebPImageSignature(bytes),
                _ => false,
            };
        }

        /// <summary>Checks for the RIFF and WebP markers in a WebP image header.</summary>
        /// <param name="bytes">The image file bytes.</param>
        /// <returns><see langword="true"/> when the bytes are long enough and both markers are present.</returns>
        private static bool HasWebPImageSignature(ReadOnlySpan<byte> bytes) =>
            bytes.Length >= WebPHeaderLength
            && bytes[..RiffSignatureLength].SequenceEqual("RIFF"u8)
            && bytes[WebPSignatureOffset..WebPHeaderLength].SequenceEqual("WEBP"u8);
    }
}
