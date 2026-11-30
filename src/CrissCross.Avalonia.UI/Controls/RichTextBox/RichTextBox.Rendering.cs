// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the display, drag and drop and hit testing members of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>Refreshes the document in the formatted and paged views, then updates the display mode.</summary>
    private void UpdateFormattedPresenter()
    {
        if (_formattedPresenter is null)
        {
            return;
        }

        Document.Refresh();
        _formattedPresenter.Document = Document;
        _formattedPresenter.UpdateInlines();
        if (_imageOverlay is not null)
        {
            _imageOverlay.Children.Clear();
            _imageOverlay.IsVisible = false;
        }

        if (_pagedPresenter is not null)
        {
            _pagedPresenter.Document = Document;
            _pagedPresenter.PageSize = PageSize;
            _pagedPresenter.PagePadding = PagePadding;
            _pagedPresenter.PageSpacing = PageSpacing;
            _pagedPresenter.DefaultFontSize = FontSize;
            _pagedPresenter.DefaultFontFamily = FontFamily;
            _pagedPresenter.RefreshDocument();
            UpdatePageSelection();
        }

        UpdateDisplayMode();
    }

    /// <summary>Shows the paged view, the editing view or the formatted view to match the layout setting, edit mode and focus.</summary>
    private void UpdateDisplayMode()
    {
        if (_pageScrollViewer is not null)
        {
            _pageScrollViewer.IsVisible = IsPageLayoutEnabled;
        }

        if (IsPageLayoutEnabled && _pagedPresenter is not null)
        {
            if (_editingTextBox is not null)
            {
                _editingTextBox.IsVisible = false;
            }

            if (_displayScrollViewer is not null)
            {
                _displayScrollViewer.IsVisible = false;
            }

            UpdatePageSelection();
            return;
        }

        _displayScrollViewer?.SetCurrentValue(IsVisibleProperty, true);
        if (_editingTextBox is null || _formattedPresenter is null)
        {
            return;
        }

        var showEditing = ShouldShowEditingSurface();
        var showRichEditingSurface = showEditing && ContainsImageSegment();
        UpdateEditingSurface(showEditing, showRichEditingSurface);
        UpdateFormattedSurface(showEditing, showRichEditingSurface);
    }

    /// <summary>Determines whether the current document contains an image segment.</summary>
    /// <returns><see langword="true"/> when the document contains an image.</returns>
    private bool ContainsImageSegment()
    {
        foreach (var segment in Document.Segments)
        {
            if (segment.IsImage)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Applies state to the editable text surface.</summary>
    /// <param name="showEditing">Whether editing is active.</param>
    /// <param name="showRichEditingSurface">Whether formatted content overlays the editor.</param>
    private void UpdateEditingSurface(bool showEditing, bool showRichEditingSurface)
    {
        if (_editingTextBox is null)
        {
            return;
        }

        _editingTextBox.IsVisible = showEditing;
        _editingTextBox.IsHitTestVisible = showEditing;
        _editingTextBox.Opacity = showEditing ? 1 : 0;
        _editingTextBox.Foreground = showRichEditingSurface ? Brushes.Transparent : Foreground;
    }

    /// <summary>Applies state to the formatted text and image surfaces.</summary>
    /// <param name="showEditing">Whether editing is active.</param>
    /// <param name="showRichEditingSurface">Whether formatted content overlays the editor.</param>
    private void UpdateFormattedSurface(bool showEditing, bool showRichEditingSurface)
    {
        if (_formattedPresenter is null)
        {
            return;
        }

        _formattedPresenter.IsVisible = !showEditing || showRichEditingSurface;
        _formattedPresenter.IsHitTestVisible = !showEditing && IsDocumentEnabled;
        _imageOverlay?.SetCurrentValue(IsVisibleProperty, false);
        _displayScrollViewer?.SetCurrentValue(IsHitTestVisibleProperty, !showEditing && IsDocumentEnabled);
    }

    /// <summary>Determines whether the composed text input surface should be active.</summary>
    /// <returns><see langword="true"/> when the editing surface should be shown.</returns>
    private bool ShouldShowEditingSurface() =>
        EditMode switch
        {
            RichTextEditMode.Edit => true,
            RichTextEditMode.Display => false,
            _ => _editingTextBox?.IsFocused == true || IsFocused,
        };

    /// <summary>Shows whether the dragged data can be dropped. An event that is already handled is ignored.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The drag event data.</param>
    private void OnDragOver(object? sender, DragEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        e.DragEffects = CanAcceptDropData(e.DataTransfer) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    /// <summary>Moves the caret to the drop point and inserts the dropped data.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The drag event data.</param>
    private async void OnDrop(object? sender, DragEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        if (!CanAcceptDropData(e.DataTransfer))
        {
            e.DragEffects = DragDropEffects.None;
            e.Handled = true;
            return;
        }

        MoveSelectionToDropPoint(e.GetPosition(this));
        var inserted = await TryInsertDropDataAsync(e.DataTransfer);
        e.DragEffects = inserted ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    /// <summary>Determines whether the editor can accept dragged data.</summary>
    /// <param name="dataTransfer">The dragged data.</param>
    /// <returns><see langword="true"/> for text, a supported text file, or a supported image when image drop is enabled, and the control can be edited.</returns>
    private bool CanAcceptDropData(IDataTransfer dataTransfer)
    {
        if (!IsDragDropEnabled || IsReadOnlyInternal)
        {
            return false;
        }

        var textPayload = RichTextHelpers.NormalizeClipboardText(dataTransfer.TryGetText());
        if (!string.IsNullOrWhiteSpace(textPayload))
        {
            return true;
        }

        var files = dataTransfer.TryGetFiles();
        if (files is null)
        {
            return false;
        }

        foreach (var file in files)
        {
            var path = RichTextHelpers.GetStorageItemPath(file);
            if (RichTextHelpers.IsSupportedImagePath(path))
            {
                return IsImageDropEnabled;
            }

            if (file is IStorageFile && RichTextHelpers.IsSupportedTextFilePath(path))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Inserts dropped files, or dropped text when there are no files.</summary>
    /// <param name="dataTransfer">The dropped data.</param>
    /// <returns>A task that gives <see langword="true"/> when at least one item was inserted.</returns>
    private async Task<bool> TryInsertDropDataAsync(IDataTransfer dataTransfer)
    {
        var files = dataTransfer.TryGetFiles();
        if (files is { Length: > 0 })
        {
            var inserted = false;
            foreach (var file in files)
            {
                if (file is IStorageFile storageFile)
                {
                    if (await TryDropStorageFileAsync(storageFile).ConfigureAwait(true))
                    {
                        inserted = true;
                    }
                }
                else if (
                    RichTextHelpers.IsSupportedImagePath(RichTextHelpers.GetStorageItemPath(file))
                    && TryDropImage(file.Path.AbsoluteUri))
                {
                    inserted = true;
                }
            }

            return inserted;
        }

        return TryDropText(dataTransfer.TryGetText());
    }

    /// <summary>Inserts a dropped image file or UTF-8 text file. A text file larger than <see cref="MaxDroppedTextFileBytes"/> is rejected.</summary>
    /// <param name="file">The dropped file.</param>
    /// <returns>A task that gives <see langword="true"/> when the content was inserted.</returns>
    private async Task<bool> TryDropStorageFileAsync(IStorageFile file)
    {
        var path = RichTextHelpers.GetStorageItemPath(file);
        if (RichTextHelpers.IsSupportedImagePath(path))
        {
            var imageSource = await RichTextHelpers.TryCreateImageSourceAsync(file).ConfigureAwait(true);
            return !string.IsNullOrWhiteSpace(imageSource) && TryDropImage(imageSource);
        }

        if (!RichTextHelpers.IsSupportedTextFilePath(path))
        {
            return false;
        }

        var properties = await file.GetBasicPropertiesAsync().ConfigureAwait(true);
        if (properties.Size is { } size && size > (ulong)MaxDroppedTextFileBytes)
        {
            return false;
        }

        await using var readStream = await file.OpenReadAsync().ConfigureAwait(true);
        if (readStream.CanSeek && readStream.Length > MaxDroppedTextFileBytes)
        {
            return false;
        }

        using var reader = new StreamReader(readStream, Encoding.UTF8, true);
        var text = await reader.ReadToEndAsync().ConfigureAwait(true);
        return Encoding.UTF8.GetByteCount(text) <= MaxDroppedTextFileBytes && TryDropText(text);
    }

    /// <summary>Moves the caret to the document position nearest a drop point.</summary>
    /// <param name="point">The drop point in control coordinates.</param>
    private void MoveSelectionToDropPoint(Point point)
    {
        var position = GetPositionFromPoint(point, snapToText: true);
        if (position is null)
        {
            return;
        }

        Select(position.Offset, 0);
    }

    /// <summary>Tries to find the document position at a point by using the text layout that is on screen.</summary>
    /// <param name="point">The point in control coordinates.</param>
    /// <param name="offset">The document position. Use it only when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> when a position was found.</returns>
    private bool TryGetRenderedDocumentOffsetFromPoint(Point point, out int offset)
    {
        offset = 0;

        if (IsPageLayoutEnabled && _pagedPresenter is not null && this.TranslatePoint(point, _pagedPresenter) is { } pagePoint)
        {
            offset = _pagedPresenter.GetDocumentPosition(pagePoint);
            return true;
        }

        if (_editingTextBox is not null)
        {
            TextPresenter? textPresenter = null;
            foreach (var visual in _editingTextBox.GetVisualDescendants())
            {
                if (visual is not TextPresenter presenter)
                {
                    continue;
                }

                textPresenter = presenter;
                break;
            }

            if (TryHitTestTextLayout(textPresenter, point, out offset))
            {
                return true;
            }
        }

        return TryHitTestTextLayout(_formattedPresenter, point, out offset);
    }

    /// <summary>Tests a point against the text layout of a view.</summary>
    /// <param name="visual">The text view, or <see langword="null"/>.</param>
    /// <param name="point">The point in control coordinates.</param>
    /// <param name="offset">The nearest document position, or 0 when there is no usable text layout.</param>
    /// <returns><see langword="true"/> when the point is inside the text or the view.</returns>
    private bool TryHitTestTextLayout(Visual? visual, Point point, out int offset)
    {
        offset = 0;
        if (visual is null)
        {
            return false;
        }

        var textLayout = visual is TextPresenter presenter
            ? presenter.TextLayout
            : (visual as FormattedTextPresenter)?.TextLayout;

        if (textLayout is null)
        {
            return false;
        }

        var translatedPoint = this.TranslatePoint(point, visual);
        if (!translatedPoint.HasValue)
        {
            return false;
        }

        var hitTest = textLayout.HitTestPoint(translatedPoint.Value);
        offset = Math.Clamp(hitTest.TextPosition, 0, Document.Length);
        return hitTest.IsInside || new Rect(visual.Bounds.Size).Contains(translatedPoint.Value);
    }

    /// <summary>Gets the area used to test whether a point is on the content.</summary>
    /// <returns>The bounds of the editing or formatted view. Without either view, the control size or an estimate.</returns>
    private Rect GetTextHitTestBounds()
    {
        if (_editingTextBox is not null)
        {
            return _editingTextBox.Bounds;
        }

        if (_formattedPresenter is not null)
        {
            return _formattedPresenter.Bounds;
        }

        var width =
            Bounds.Width > 0
                ? Bounds.Width
                : Math.Max(Document.Length * GetEstimatedCharacterWidth(), GetEstimatedCharacterWidth());
        var height = Bounds.Height > 0 ? Bounds.Height : GetEstimatedLineHeight();
        return new(0, 0, width, height);
    }

    /// <summary>Estimates the document position at a point from average character and line sizes.</summary>
    /// <param name="point">The point in control coordinates.</param>
    /// <param name="bounds">The content area.</param>
    /// <returns>The estimated plain text position.</returns>
    private int EstimateDocumentOffsetFromPoint(Point point, in Rect bounds)
    {
        var text = Document.PlainText;
        if (text.Length == 0)
        {
            return 0;
        }

        var characterWidth = GetEstimatedCharacterWidth();
        var lineHeight = GetEstimatedLineHeight();
        var relativeX = Math.Max(0, point.X - bounds.X);
        var relativeY = Math.Max(0, point.Y - bounds.Y);
        var targetLine = Math.Max(0, (int)Math.Floor(relativeY / lineHeight));
        var targetColumn = Math.Max(0, (int)Math.Round(relativeX / characterWidth, MidpointRounding.AwayFromZero));
        var currentLine = 0;
        var currentColumn = 0;

        for (var offset = 0; offset < text.Length; offset++)
        {
            if (currentLine == targetLine && currentColumn >= targetColumn)
            {
                return Math.Clamp(offset, 0, Document.Length);
            }

            if (text[offset] == '\n')
            {
                if (currentLine == targetLine)
                {
                    return offset;
                }

                currentLine++;
                currentColumn = 0;
                continue;
            }

            currentColumn++;
        }

        return Document.Length;
    }

    /// <summary>Estimates the width of one character from the font size.</summary>
    /// <returns>The width, at least 1.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double GetEstimatedCharacterWidth() =>
        Math.Max(1, FontSize > 0 ? FontSize * CharacterWidthFontScale : DefaultCharacterWidth);

    /// <summary>Estimates the height of one line from the font size.</summary>
    /// <returns>The height, at least 1.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double GetEstimatedLineHeight() =>
        Math.Max(1, FontSize > 0 ? FontSize * LineHeightFontScale : DefaultLineHeight);
}
