// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform.Storage;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using AvaloniaContextMenu = Avalonia.Controls.ContextMenu;
using AvaloniaMenuItem = Avalonia.Controls.MenuItem;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Comprehensive feature coverage for the Avalonia RichTextBox control surface.</summary>
public sealed partial class RichTextBoxFeatureTests
{
    /// <summary>Verifies that copying preserves rich and plain text and that pasting works with plain text alone.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_Clipboard_PreservesRichSelectionAndFallsBackToPlainTextPaste()
    {
        var clipboard = new FakeRichTextClipboardAdapter();
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetHtml("<strong>Hello</strong> <em>world</em>");
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.Copy();

        await Assert.That(clipboard.PlainText).IsEqualTo("world");
        await Assert.That(clipboard.HtmlText).IsEqualTo("<em>world</em>");

        clipboard.HtmlText = null;
        clipboard.PlainText = "Avalonia";
        richTextBox.Select(HelloStartOffset, HelloLength);
        richTextBox.Paste();

        await Assert.That(richTextBox.PlainText).IsEqualTo("Avalonia world");
    }

    /// <summary>Verifies that pasting an image requires image support and a writable editor.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_Clipboard_CutAndPasteImagesHonorImagePolicyAndReadOnlyMode()
    {
        var clipboard = new FakeRichTextClipboardAdapter { ImageSource = TestImageDataUri };
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        await Assert.That(richTextBox.CanPaste).IsTrue();
        richTextBox.Paste();

        await Assert.That(HasImageSegment(richTextBox.Document, TestImageDataUri)).IsTrue();

        var before = richTextBox.Html;
        clipboard.ImageSource = "data:image/png;base64,BBBB";
        richTextBox.IsImagePasteEnabled = false;
        richTextBox.Paste();
        await Assert.That(richTextBox.Html).IsEqualTo(before);

        richTextBox.IsImagePasteEnabled = true;
        richTextBox.IsReadOnly = true;
        richTextBox.Paste();
        await Assert.That(richTextBox.Html).IsEqualTo(before);
    }

    /// <summary>Verifies that display mode preserves content and permits copying but blocks editing commands.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_DisplayMode_DisablesMutationsButPreservesContentAndCopySelection()
    {
        var clipboard = new FakeRichTextClipboardAdapter { PlainText = "blocked" };
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(HelloStartOffset, HelloLength);
        richTextBox.EditMode = RichTextEditMode.Display;

        await Assert.That(richTextBox.CanCopy).IsTrue();
        await Assert.That(richTextBox.CanCut).IsFalse();
        await Assert.That(richTextBox.CanPaste).IsFalse();
        await Assert.That(richTextBox.CanApplyFormatting).IsFalse();

        richTextBox.Copy();
        richTextBox.Cut();
        richTextBox.Paste();
        richTextBox.ToggleBold();

        await Assert.That(clipboard.PlainText).IsEqualTo("Hello");
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);

        richTextBox.EditMode = RichTextEditMode.Edit;
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.Paste();
        await Assert.That(richTextBox.PlainText).IsEqualTo("Hello Hello");
    }

    /// <summary>Applies formatting to a selection and checks the resulting HTML and unchanged visible text.</summary>
    /// <param name="apply">The formatting operation to run on the editor.</param>
    /// <param name="expectedHtml">The exact markup expected after applying the formatting.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private static async Task AssertFormattingAsync(Action<RichTextBox> apply, string expectedHtml)
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(WorldStartOffset, WorldLength);
        apply(richTextBox);

        await Assert.That(richTextBox.Html).IsEqualTo(expectedHtml);
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);
    }

    /// <summary>Finds the first document segment whose text exactly matches the requested text.</summary>
    /// <param name="document">The document to search.</param>
    /// <param name="text">The complete segment text to match.</param>
    /// <returns>The first segment with matching text.</returns>
    /// <exception cref="InvalidOperationException">No segment has exactly the requested text.</exception>
    private static TextSegment SingleTextSegment(FlowDocument document, string text)
    {
        foreach (var segment in document.Segments)
        {
            if (segment.Text == text)
            {
                return segment;
            }
        }

        throw new InvalidOperationException($"No text segment contains '{text}'.");
    }

    /// <summary>Determines whether a document contains an image source.</summary>
    /// <param name="document">The document to search.</param>
    /// <param name="imageSource">The expected source.</param>
    /// <returns>Whether the image exists.</returns>
    private static bool HasImageSegment(FlowDocument document, string imageSource)
    {
        foreach (var segment in document.Segments)
        {
            if (segment.IsImage && segment.ImageSource == imageSource)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Extracts the color from a solid brush.</summary>
    /// <param name="brush">The brush to inspect.</param>
    /// <returns>The solid color, or null for a missing brush or a brush with no single color.</returns>
    private static Color? GetSolidColor(IBrush? brush) =>
        brush is SolidColorBrush solidColorBrush ? solidColorBrush.Color : null;

    /// <summary>Simulates dragging a payload over the editor.</summary>
    /// <param name="richTextBox">The editor receiving the drag event.</param>
    /// <param name="dataTransfer">The payload offered by the drag source.</param>
    /// <param name="point">The pointer location relative to the editor.</param>
    /// <returns>The event data after the editor has processed it.</returns>
    private static DragEventArgs RaiseDragOver(
        RichTextBox richTextBox,
        IDataTransfer dataTransfer,
        global::Avalonia.Point point)
    {
        var args = new DragEventArgs(DragDrop.DragOverEvent, dataTransfer, richTextBox, point, KeyModifiers.None);
        richTextBox.RaiseEvent(args);
        return args;
    }

    /// <summary>Simulates dropping a payload on the editor.</summary>
    /// <param name="richTextBox">The editor receiving the drop event.</param>
    /// <param name="dataTransfer">The payload offered by the drag source.</param>
    /// <param name="point">The drop location relative to the editor.</param>
    /// <returns>The event data after the editor has processed it.</returns>
    private static DragEventArgs RaiseDrop(
        RichTextBox richTextBox,
        IDataTransfer dataTransfer,
        global::Avalonia.Point point)
    {
        var args = new DragEventArgs(DragDrop.DropEvent, dataTransfer, richTextBox, point, KeyModifiers.None);
        richTextBox.RaiseEvent(args);
        return args;
    }

    /// <summary>Writes UTF-8 text to a temporary file for a drag-and-drop test.</summary>
    /// <param name="extension">The file name suffix, including its leading dot.</param>
    /// <param name="content">The text to write.</param>
    /// <returns>The storage item for the temporary file.</returns>
    private static IStorageFile CreateStorageFile(string extension, string content)
    {
        var path = Path.Combine(Path.GetTempPath(), $"rtb-drop-{Guid.NewGuid():N}{extension}");
        File.WriteAllText(path, content, Encoding.UTF8);
        var storageFileType = typeof(IStorageFile).Assembly.GetType(
            "Avalonia.Platform.Storage.FileIO.BclStorageFile",
            throwOnError: true)!;
        return (IStorageFile)Activator.CreateInstance(storageFileType, new FileInfo(path))!;
    }

    /// <summary>Creates an Avalonia storage file containing binary test data.</summary>
    /// <param name="extension">The file name suffix, including its leading dot.</param>
    /// <param name="content">The bytes to write to the temporary file.</param>
    /// <returns>The storage file.</returns>
    private static IStorageFile CreateStorageFile(string extension, byte[] content)
    {
        var path = Path.Combine(Path.GetTempPath(), $"rtb-drop-{Guid.NewGuid():N}{extension}");
        File.WriteAllBytes(path, content);
        var storageFileType = typeof(IStorageFile).Assembly.GetType(
            "Avalonia.Platform.Storage.FileIO.BclStorageFile",
            throwOnError: true)!;
        return (IStorageFile)Activator.CreateInstance(storageFileType, new FileInfo(path))!;
    }

    /// <summary>Finds the first item in the context menu with the requested header text.</summary>
    /// <param name="menu">The context menu to search, including its submenus.</param>
    /// <param name="header">The exact text to match.</param>
    /// <returns>The matching item, or null if no item has that header.</returns>
    private static AvaloniaMenuItem? FindMenuItem(AvaloniaContextMenu menu, string header)
    {
        foreach (var item in FlattenMenuItems(menu.ItemsSource))
        {
            if (string.Equals(item.Header?.ToString(), header, StringComparison.Ordinal))
            {
                return item;
            }
        }

        return null;
    }

    /// <summary>Raises the routed click event for a context menu item.</summary>
    /// <param name="menuItem">The item to click.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void InvokeMenuItem(AvaloniaMenuItem menuItem) =>
        menuItem.RaiseEvent(new(AvaloniaMenuItem.ClickEvent, menuItem));

    /// <summary>Enumerates context menu items and their submenu items in display order.</summary>
    /// <param name="source">The menu or submenu item source.</param>
    /// <returns>The menu items, excluding separators and other entries.</returns>
    private static IEnumerable<AvaloniaMenuItem> FlattenMenuItems(object? source)
    {
        if (source is not IEnumerable<object> items)
        {
            yield break;
        }

        foreach (var item in items)
        {
            if (item is not AvaloniaMenuItem menuItem)
            {
                continue;
            }

            yield return menuItem;
            foreach (var child in FlattenMenuItems(menuItem.ItemsSource))
            {
                yield return child;
            }
        }
    }

    /// <summary>Stores clipboard formats in memory so tests do not need the system clipboard.</summary>
    private sealed class FakeRichTextClipboardAdapter : IRichTextClipboardAdapter
    {
        /// <summary>Gets or sets the plain text.</summary>
        public string? PlainText { get; set; }

        /// <summary>Gets or sets the HTML text.</summary>
        public string? HtmlText { get; set; }

        /// <summary>Gets or sets the image source.</summary>
        public string? ImageSource { get; set; }

        /// <summary>Gets a value indicating whether plain text is available.</summary>
        public bool ContainsPlainText => !string.IsNullOrEmpty(PlainText);

        /// <summary>Gets a value indicating whether HTML text is available.</summary>
        public bool ContainsHtml => !string.IsNullOrEmpty(HtmlText);

        /// <summary>Gets a value indicating whether an image is available.</summary>
        public bool ContainsImage => !string.IsNullOrEmpty(ImageSource);

        /// <summary>Stores the plain text clipboard content.</summary>
        /// <param name="text">The text to store, or null to clear this format.</param>
        public void SetPlainText(string? text) => PlainText = text;

        /// <summary>Stores the HTML clipboard content.</summary>
        /// <param name="html">The markup to store, or null to clear this format.</param>
        public void SetHtml(string? html) => HtmlText = html;

        /// <summary>Stores the clipboard image source.</summary>
        /// <param name="imageSource">The image reference to store, or null to clear this format.</param>
        public void SetImage(string? imageSource) => ImageSource = imageSource;
    }

    /// <summary>An image test double that avoids requiring a platform renderer.</summary>
    /// <param name="size">The natural image size.</param>
    private sealed class TestImage(global::Avalonia.Size size) : IImage
    {
        /// <inheritdoc/>
        public global::Avalonia.Size Size { get; } = size;

        /// <inheritdoc/>
        public void Draw(DrawingContext context, global::Avalonia.Rect sourceRect, global::Avalonia.Rect destRect) { }
    }

    /// <summary>Supplies drag payloads and their formats without involving the platform clipboard.</summary>
    /// <param name="items">The items carried by the drag operation.</param>
    private sealed class TestDataTransfer(params IDataTransferItem[] items) : IDataTransfer
    {
        /// <summary>A drag payload with no items or formats.</summary>
        public static readonly TestDataTransfer Empty = new();

        /// <summary>Gets the available formats.</summary>
        public IReadOnlyList<DataFormat> Formats { get; } = GetFormats(items);

        /// <summary>Gets the data transfer items.</summary>
        public IReadOnlyList<IDataTransferItem> Items { get; } = items;

        /// <summary>Creates a drag payload containing plain text.</summary>
        /// <param name="text">The text carried by the drag operation.</param>
        /// <returns>The text payload.</returns>
        public static TestDataTransfer Text(string text) => new(new TestDataTransferItem(DataFormat.Text, text));

        /// <summary>Creates a drag payload containing a storage item.</summary>
        /// <param name="file">The storage item carried by the drag operation.</param>
        /// <returns>The file payload.</returns>
        public static TestDataTransfer File(IStorageItem file) => new(new TestDataTransferItem(DataFormat.File, file));

        /// <summary>Completes disposal. The test payload owns no resources.</summary>
        public void Dispose() { }

        /// <summary>Collects the distinct transfer formats.</summary>
        /// <param name="source">The transfer items.</param>
        /// <returns>The distinct formats.</returns>
        private static List<DataFormat> GetFormats(IEnumerable<IDataTransferItem> source)
        {
            var formats = new List<DataFormat>();
            foreach (var item in source)
            {
                foreach (var format in item.Formats)
                {
                    if (!formats.Contains(format))
                    {
                        formats.Add(format);
                    }
                }
            }

            return formats;
        }
    }

    /// <summary>Supplies one drag item in a single transfer format.</summary>
    /// <param name="format">The format advertised by the item.</param>
    /// <param name="value">The raw payload returned for that format.</param>
    private sealed class TestDataTransferItem(DataFormat format, object value) : IDataTransferItem
    {
        /// <summary>Gets the available formats.</summary>
        public IReadOnlyList<DataFormat> Formats { get; } = [format];

        /// <summary>Reads the payload if the requested format is available.</summary>
        /// <param name="format">The format the recipient requests.</param>
        /// <returns>The raw payload for the matching format, or null if the format differs.</returns>
        public object? TryGetRaw(DataFormat format)
        {
            foreach (var availableFormat in Formats)
            {
                if (availableFormat == format)
                {
                    return value;
                }
            }

            return null;
        }
    }
}
