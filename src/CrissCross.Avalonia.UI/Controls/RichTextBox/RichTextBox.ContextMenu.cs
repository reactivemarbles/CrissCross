// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using Avalonia.Input;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the context menu and selection synchronization members of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>Creates the editor context menu and assigns it to the control.</summary>
    /// <returns>The new context menu.</returns>
    private ContextMenu CreateContextMenu()
    {
        _contextMenu = new();
        _contextMenu.Opened += (_, _) => UpdateContextMenuState();
        _contextMenu.ItemsSource = CreateContextMenuItems();
        ContextMenu = _contextMenu;
        return _contextMenu;
    }

    /// <summary>Moves the caret to a link that is under the pointer before the menu opens, so that the menu works on that link.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The request to open the menu.</param>
    private void OnContextRequested(object? sender, ContextRequestedEventArgs e)
    {
        if (e.TryGetPosition(this, out var point)
            && TryGetRenderedDocumentOffsetFromPoint(point, out var offset)
            && FindHyperlink(Document.Segments, offset) is not null)
        {
            Select(offset, 0);
        }
    }

    /// <summary>Creates the context menu item hierarchy.</summary>
    /// <returns>The editor context menu items.</returns>
    private object[] CreateContextMenuItems() =>
        [
            RichTextMenuItemFactory.CreateGestureMenuItem("Cut", Key.X, CutCommand),
            RichTextMenuItemFactory.CreateGestureMenuItem("Copy", Key.C, CopyCommand),
            RichTextMenuItemFactory.CreateGestureMenuItem("Paste", Key.V, PasteCommand),
            new Separator(),
            RichTextMenuItemFactory.CreateGestureMenuItem("Select All", Key.A, SelectAllCommand),
            new Separator(),
            RichTextMenuItemFactory.CreateGestureMenuItem("Undo", Key.Z, UndoCommand),
            RichTextMenuItemFactory.CreateGestureMenuItem("Redo", Key.Y, RedoCommand),
            new Separator(),
            RichTextMenuItemFactory.CreateGestureMenuItem("Bold", Key.B, ToggleBoldCommand),
            RichTextMenuItemFactory.CreateGestureMenuItem("Italic", Key.I, ToggleItalicCommand),
            RichTextMenuItemFactory.CreateGestureMenuItem("Underline", Key.U, ToggleUnderlineCommand),
            RichTextMenuItemFactory.CreateCommandMenuItem("Strikethrough", ToggleStrikethroughCommand),
            RichTextMenuItemFactory.CreateChoiceMenuItem(
                "Font",
                SetFontFamilyCommand,
                [("Consolas", "Consolas"), ("Segoe UI", "Segoe UI"), ("Times New Roman", "Times New Roman")]),
            RichTextMenuItemFactory.CreateChoiceMenuItem(
                "Font Size",
                SetFontSizeCommand,
                [("12", SmallFontSize), ("16", MediumFontSize), ("20", LargeFontSize)]),
            RichTextMenuItemFactory.CreateChoiceMenuItem(
                "Foreground",
                SetForegroundCommand,
                [("White", Colors.White), ("DeepSkyBlue", Colors.DeepSkyBlue), ("Orange", Colors.Orange)]),
            RichTextMenuItemFactory.CreateChoiceMenuItem(
                "Highlight",
                SetHighlightCommand,
                [("Transparent", Colors.Transparent), ("Yellow", Colors.Yellow), ("LightGreen", Colors.LightGreen)]),
            new Separator(),
            RichTextMenuItemFactory.CreateCommandMenuItem("Clear Formatting", ClearFormattingCommand),
            new Separator(),
            RichTextMenuItemFactory.CreateCommandMenuItem("Open Hyperlink", new RichTextCommand(_ => OpenSelectedHyperlink(), _ => SelectedHyperlink is not null)),
            CreateHyperlinkEditMenu(),
            RichTextMenuItemFactory.CreateCommandMenuItem(
                "Remove Hyperlink",
                new RichTextCommand(_ => RemoveHyperlink(), _ => !IsReadOnlyInternal && IsFormattingEnabled && SelectedHyperlink is not null)),
        ];

    /// <summary>Enables or disables the context menu items to match the selection and edit state.</summary>
    private void UpdateContextMenuState()
    {
        if (_contextMenu?.ItemsSource is not object[] items)
        {
            return;
        }

        var hasSelection = HasSelection;
        var canEdit = !IsReadOnlyInternal;
        UpdateHyperlinkMenu();

        foreach (var item in items)
        {
            if (item is global::Avalonia.Controls.MenuItem menuItem)
            {
                menuItem.IsEnabled = IsContextMenuItemEnabled(menuItem, hasSelection, canEdit);
            }
        }
    }

    /// <summary>Determines whether a context menu item should be enabled.</summary>
    /// <param name="menuItem">The menu item.</param>
    /// <param name="hasSelection">Whether the editor has selected text.</param>
    /// <param name="canEdit">Whether editing is currently allowed.</param>
    /// <returns><see langword="true"/> when the item should be enabled.</returns>
    private bool IsContextMenuItemEnabled(
        global::Avalonia.Controls.MenuItem menuItem,
        bool hasSelection,
        bool canEdit)
    {
        var header = menuItem.Header?.ToString();
        return RichTextHelpers.IsFormattingMenuHeader(header)
            ? canEdit && IsFormattingEnabled
            : header switch
            {
                "Cut" => CanCut,
                "Copy" => hasSelection,
                "Paste" => CanPaste,
                "Undo" => CanUndo,
                "Redo" => CanRedo,
                "Select All" => Document.Length > 0,
                "Clear Formatting" => ClearFormattingCommand.CanExecute(null),
                "Open Hyperlink" => SelectedHyperlink is not null,
                "Edit Hyperlink" or "Remove Hyperlink" => canEdit && IsFormattingEnabled && SelectedHyperlink is not null,
                _ => true,
            };
    }

    /// <summary>Copies the document content to the control and the editing text box, then refreshes the selection and display.</summary>
    private void SyncTextFromDocument()
    {
        Volatile.Write(ref _isUpdating, 1);
        Text = Document.Text;

        _editingTextBox?.Text = Document.PlainText;

        Volatile.Write(ref _isUpdating, 0);
        ClampSelectionToDocument();
        UpdateFormattedPresenter();
    }

    /// <summary>Limits the selection and caret positions to the document length without raising the selection event.</summary>
    private void ClampSelectionToDocument()
    {
        var max = Document.Length;
        SetSelectionIndexes(Math.Clamp(SelectionStart, 0, max), Math.Clamp(SelectionEnd, 0, max), Math.Clamp(CaretIndex, 0, max));
        SynchronizeSelectionFromIndexes(raiseEvent: false);
    }

    /// <summary>Sets the selection and caret together, so that the editing text box never sees half of the change.</summary>
    /// <param name="start">The start of the selection.</param>
    /// <param name="end">The end of the selection.</param>
    /// <param name="caret">The caret position.</param>
    private void SetSelectionIndexes(int start, int end, int caret)
    {
        var isNested = _isCopyingSelection;
        _isCopyingSelection = true;
        try
        {
            SelectionStart = start;
            SelectionEnd = end;
            CaretIndex = caret;
        }
        finally
        {
            _isCopyingSelection = isNested;
        }
    }

    /// <summary>Copies the selection and caret to the editing text box. Nothing happens when page layout is enabled.</summary>
    private void ApplySelectionToTextBox()
    {
        if (_editingTextBox is null || IsPageLayoutEnabled || _isCopyingSelection)
        {
            return;
        }

        var length = _editingTextBox.Text?.Length ?? 0;
        _isCopyingSelection = true;
        try
        {
            // Moving the caret clears the text box's selection, so the caret goes first.
            _editingTextBox.CaretIndex = Math.Clamp(CaretIndex, 0, length);
            _editingTextBox.SelectionStart = Math.Clamp(SelectionStart, 0, length);
            _editingTextBox.SelectionEnd = Math.Clamp(SelectionEnd, 0, length);
        }
        finally
        {
            _isCopyingSelection = false;
        }
    }

    /// <summary>Updates the selection object from the start and end positions.</summary>
    /// <param name="raiseEvent"><see langword="true"/> to raise the selection changed event.</param>
    private void SynchronizeSelectionFromIndexes(bool raiseEvent)
    {
        Selection.Select(SelectionStart, SelectionEnd);
        if (!raiseEvent)
        {
            return;
        }

        RaiseEvent(new(SelectionChangedEvent));
    }
}
