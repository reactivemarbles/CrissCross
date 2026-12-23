// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;
using Avalonia.Layout;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Comprehensive feature coverage for the Avalonia RichTextBox control surface.</summary>
public sealed partial class RichTextBoxFeatureTests
{
    /// <summary>Verifies that a text drop accepts plain text and HTML but rejects blank text and edits in read-only mode.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_DropText_AcceptsRawAndHtmlTextAndRejectsInvalidOrReadOnlyDrops()
    {
        var richTextBox = new RichTextBox();

        await Assert.That(richTextBox.TryDropText("plain text")).IsTrue();
        await Assert.That(richTextBox.PlainText).IsEqualTo("plain text");

        richTextBox.Select(richTextBox.Document.Length, 0);
        await Assert.That(richTextBox.TryDropText("<em> rich</em>")).IsTrue();
        await Assert.That(richTextBox.Html).IsEqualTo("plain text<em> rich</em>");

        await Assert.That(richTextBox.TryDropText("   ")).IsFalse();
        richTextBox.IsReadOnly = true;
        await Assert.That(richTextBox.TryDropText("blocked")).IsFalse();
        await Assert.That(richTextBox.PlainText).IsEqualTo("plain text rich");
    }

    /// <summary>Verifies that image drops accept supported file and data URIs and reject unsupported or disabled images.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_DropImage_AcceptsImagePathsAndDataUrisButRejectsUnsupportedImages()
    {
        var richTextBox = new RichTextBox();

        await Assert.That(richTextBox.TryDropImage(TestImageFileUri)).IsTrue();
        await Assert.That(HasDroppedImageSegment(richTextBox.Document, TestImageFileUri)).IsTrue();

        await Assert.That(richTextBox.TryDropImage(TestImageDataUri)).IsTrue();
        await Assert.That(HasDroppedImageSegment(richTextBox.Document, TestImageDataUri)).IsTrue();

        var before = richTextBox.Html;
        await Assert.That(richTextBox.TryDropImage("file:///tmp/readme.txt")).IsFalse();
        richTextBox.IsImageDropEnabled = false;
        await Assert.That(richTextBox.TryDropImage("file:///tmp/blocked.png")).IsFalse();
        await Assert.That(richTextBox.Html).IsEqualTo(before);
    }

    /// <summary>Verifies that an inserted image occupies one document position and later text follows it.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_DropImage_ConsumesSingleRenderedPositionAndKeepsFollowingDropsOrdered()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetPlainText(AlphabetText);
        richTextBox.Select(richTextBox.Document.Length, 0);
        await Assert.That(richTextBox.TryDropImage(TestImageFileUri)).IsTrue();
        richTextBox.ReplaceSelection("Z");

        await Assert.That(richTextBox.Document.Length).IsEqualTo(ImageDropDocumentLength);
        await Assert.That(richTextBox.CaretIndex).IsEqualTo(ImageDropDocumentLength);
        await Assert.That(richTextBox.Html).IsEqualTo($"{AlphabetText}<img src=\"{TestImageFileUri}\" />Z");
    }

    /// <summary>Verifies that hit testing maps a point to a visible document position rather than an HTML offset.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_GetPositionFromPoint_MapsPointToRenderedDocumentOffset()
    {
        var richTextBox = new RichTextBox { Width = HitTestWidth, Height = HitTestHeight };

        richTextBox.SetPlainText(AlphabetText);
        richTextBox.Select(richTextBox.Document.Length, 0);

        await Assert
            .That(richTextBox.GetPositionFromPoint(new(0, 0), snapToText: true)?.Offset)
            .IsEqualTo(0);
        await Assert
            .That(
                richTextBox
                    .GetPositionFromPoint(new(FarRightPointX, 0), snapToText: true)
                    ?.Offset)
            .IsEqualTo(richTextBox.Document.Length);
        await Assert
            .That(richTextBox.GetPositionFromPoint(new(OutsideLeftPointX, 0), snapToText: false))
            .IsNull();
    }

    /// <summary>Verifies that the editor offers a copy effect only when it accepts the drag payload.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_RuntimeDragOver_AdvertisesCopyOnlyForSupportedPayloads()
    {
        var richTextBox = new RichTextBox();

        var unsupported = RaiseDragOver(richTextBox, TestDataTransfer.Empty, new(0, 0));
        var supported = RaiseDragOver(richTextBox, TestDataTransfer.Text("drop"), new(0, 0));

        await Assert.That(unsupported.DragEffects).IsEqualTo(DragDropEffects.None);
        await Assert.That(unsupported.Handled).IsTrue();
        await Assert.That(supported.DragEffects).IsEqualTo(DragDropEffects.Copy);
        await Assert.That(supported.Handled).IsTrue();
    }

    /// <summary>Verifies that dropped text is inserted at the pointer location and moves the caret past the insertion.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_RuntimeDrop_TextUsesHitTestedDropPosition()
    {
        var richTextBox = new RichTextBox { Width = HitTestWidth, Height = HitTestHeight };

        richTextBox.SetPlainText(AlphabetText);
        richTextBox.Select(richTextBox.Document.Length, 0);

        _ = RaiseDrop(richTextBox, TestDataTransfer.Text("XX"), new(0, 0));

        await Assert.That(richTextBox.PlainText).IsEqualTo($"XX{AlphabetText}");
        await Assert.That(richTextBox.CaretIndex).IsEqualTo(DroppedTextLength);
    }

    /// <summary>Verifies that file drops reject disabled images, unsupported file types and oversized text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_RuntimeDrop_EnforcesImageAndTextFilePolicies()
    {
        var imageDisabled = new RichTextBox { IsImageDropEnabled = false };

        _ = RaiseDrop(
            imageDisabled,
            TestDataTransfer.File(CreateStorageFile(".png", string.Empty)),
            new(0, 0));

        await Assert.That(imageDisabled.Html).DoesNotContain("<img");

        var unsupported = new RichTextBox();
        _ = RaiseDrop(
            unsupported,
            TestDataTransfer.File(CreateStorageFile(".exe", "should-not-load")),
            new(0, 0));
        await Task.Delay(DropProcessingDelayMilliseconds);

        await Assert.That(unsupported.PlainText).IsEmpty();

        var oversized = new RichTextBox { MaxDroppedTextFileBytes = DroppedTextFileByteLimit };
        _ = RaiseDrop(
            oversized,
            TestDataTransfer.File(CreateStorageFile(".txt", "12345")),
            new(0, 0));
        await Task.Delay(DropProcessingDelayMilliseconds);

        await Assert.That(oversized.PlainText).IsEmpty();
    }

    /// <summary>Verifies that a dropped image file is embedded and inserted into the rich document.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_DroppedImageFile_EmbedsAndInsertsSupportedImage()
    {
        const string pngBase64 =
            "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQU"
            + "AAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAQSURBVBhXY/jPwPCfARkAAB7zAf+x9MCaAAAAAElFTkSuQmCC";
        var imageBytes = Convert.FromBase64String(pngBase64);
        var droppedFile = CreateStorageFile(".png", imageBytes);

        var imageSource = await RichTextBox.TryCreateDroppedImageSourceAsync(droppedFile);
        var richTextBox = new RichTextBox();

        await Assert.That(imageSource).StartsWith("file:");
        await Assert.That(richTextBox.TryDropImage(imageSource)).IsTrue();

        TextSegment? image = null;
        foreach (var segment in richTextBox.Document.Segments)
        {
            if (!segment.IsImage)
            {
                continue;
            }

            image = segment;
            break;
        }

        await Assert.That(image).IsNotNull();
        await Assert.That(image!.ImageSource).IsEqualTo(imageSource);
    }

    /// <summary>Verifies that a file with an image extension is rejected when its contents are not an image.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RichTextBox_DroppedImageFile_RejectsInvalidImageSignature()
    {
        var droppedFile = CreateStorageFile(".png", "not an image"u8.ToArray());

        var imageSource = await RichTextBox.TryCreateDroppedImageSourceAsync(droppedFile);

        await Assert.That(imageSource).IsNull();
    }

    /// <summary>Inline images preserve the preceding run and participate in measured document positions.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FormattedTextPresenter_ImageInline_KeepsPreviousTextRunSplitSafe()
    {
        var document = new FlowDocument();
        const string imageSource =
            "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAAXNSR0IArs4c6QAAA"
            + "ARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAQSURBVBhXY/jPwPCfARkAAB7zAf+x9MCaAAAAAElFTkSuQmCC";
        var presenter = new FormattedTextPresenter();

        document.SetText(
            $"{AlphabetText}<img src=\"{imageSource}\" "
                + $"width=\"{ExplicitImageWidth}\" height=\"{ExplicitImageWidth}\" />");
        presenter.Document = document;
        presenter.UpdateInlines();

        global::Avalonia.Controls.Documents.Run? firstRun = null;
        if (presenter.Inlines is not null)
        {
            foreach (var inline in presenter.Inlines)
            {
                if (inline is global::Avalonia.Controls.Documents.Run run)
                {
                    firstRun = run;
                }
            }
        }

        await Assert.That(firstRun?.Text).IsEqualTo(AlphabetText);
        await Assert.That(FindMeasuredInlineImageSource(presenter)).IsNotNull();
        var measured = presenter.MeasureDocument(ExplicitImageWidth * AlphabetText.Length);
        await Assert.That(measured.Height >= ExplicitImageWidth).IsTrue();
        await Assert.That(presenter.GetLayoutOffset(AlphabetText.Length)).IsEqualTo(AlphabetText.Length);
        await Assert.That(presenter.GetDocumentOffset(AlphabetText.Length + 1)).IsEqualTo(document.Length);
        await Assert.That(document.PlainText).IsEqualTo($"{AlphabetText}\uFFFC");
    }

    /// <summary>Verifies that remote images require an enabled loader and keep their requested size and alignment.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FormattedTextPresenter_RemoteImages_AreDisabledByDefaultAndUseOptInLoader()
    {
        var document = new FlowDocument();
        var remoteLoaderCalls = 0;
        var loadedImage = new TestImage(new global::Avalonia.Size(RemoteImageNaturalWidth, RemoteImageNaturalHeight));
        global::Avalonia.Media.IImage? LoadRemoteImage(Uri _)
        {
            remoteLoaderCalls++;
            return loadedImage;
        }

        var presenter = new FormattedTextPresenter { RemoteImageLoader = LoadRemoteImage };

        document.SetText("<img src=\"https://example.invalid/photo.png\" align=\"Right\" />");
        TextSegment? imageSegment = null;
        foreach (var segment in document.Segments)
        {
            if (!segment.IsImage)
            {
                continue;
            }

            imageSegment = segment;
            break;
        }

        ArgumentNullException.ThrowIfNull(imageSegment);

        await Assert.That(presenter.CreateImageElement(imageSegment)).IsNull();
        await Assert.That(remoteLoaderCalls).IsEqualTo(0);

        presenter.IsRemoteImageLoadingEnabled = true;
        var imageElement = presenter.CreateImageElement(imageSegment);

        await Assert.That(remoteLoaderCalls).IsEqualTo(1);
        await Assert.That(imageElement).IsNotNull();
        await Assert.That(imageElement!.Source).IsSameReferenceAs(loadedImage);
        await Assert.That(imageElement.Width).IsEqualTo(RemoteImageRenderedWidth);
        await Assert.That(imageElement.Height).IsEqualTo(RemoteImageRenderedHeight);
        await Assert.That(imageElement.HorizontalAlignment).IsEqualTo(HorizontalAlignment.Right);

        imageSegment.ImageWidth = ExplicitImageWidth;
        imageSegment.ImageHeight = ExplicitImageHeight;
        var explicitlySizedImage = presenter.CreateImageElement(imageSegment);
        await Assert.That(explicitlySizedImage!.Width).IsEqualTo(ExplicitImageWidth);
        await Assert.That(explicitlySizedImage.Height).IsEqualTo(ExplicitImageHeight);

        presenter.RemoteImageLoader = static _ => throw new InvalidOperationException("Loader failure");
        await Assert.That(presenter.CreateImageElement(imageSegment)).IsNull();
    }

    /// <summary>Finds a loaded image in the presenter's measured inline controls.</summary>
    /// <param name="presenter">The rich presenter.</param>
    /// <returns>The loaded inline image source.</returns>
    private static global::Avalonia.Media.IImage? FindMeasuredInlineImageSource(FormattedTextPresenter presenter)
    {
        if (presenter.Inlines is null)
        {
            return null;
        }

        foreach (var inline in presenter.Inlines)
        {
            if (inline is global::Avalonia.Controls.Documents.InlineUIContainer container
                && container.Child is global::Avalonia.Controls.Image image)
            {
                return image.Source;
            }
        }

        return null;
    }

    /// <summary>Determines whether a document contains a dropped image source.</summary>
    /// <param name="document">The document to search.</param>
    /// <param name="imageSource">The expected source.</param>
    /// <returns>Whether the image exists.</returns>
    private static bool HasDroppedImageSegment(FlowDocument document, string imageSource)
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
}
