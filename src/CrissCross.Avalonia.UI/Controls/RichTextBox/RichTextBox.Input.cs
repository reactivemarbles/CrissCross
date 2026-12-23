// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the keyboard, text input and property change members of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>Handles command gestures before the composed text editor consumes them.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The key event.</param>
    private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        _ = TryHandleShortcut(e);
    }

    /// <summary>Routes WPF-compatible editing and formatting gestures.</summary>
    /// <param name="e">The key event.</param>
    /// <returns><see langword="true"/> when a command handled the gesture.</returns>
    private bool TryHandleShortcut(KeyEventArgs e)
    {
        if ((e.KeyModifiers & KeyModifiers.Control) != KeyModifiers.Control)
        {
            return false;
        }

        var command = GetEditingShortcutCommand(e) ?? GetFormattingShortcutCommand(e);

        if (command is null)
        {
            return false;
        }

        command.Execute(null);
        e.Handled = true;
        return true;
    }

    /// <summary>Gets a standard editing command for a key gesture.</summary>
    /// <param name="e">The key event.</param>
    /// <returns>The editing command, or <see langword="null"/>.</returns>
    private ICommand? GetEditingShortcutCommand(KeyEventArgs e) => e.Key == Key.Y || (e.Key == Key.Z && ((e.KeyModifiers & KeyModifiers.Shift) == KeyModifiers.Shift))
        ? RedoCommand
        : e.Key switch
            {
                Key.C => CopyCommand,
                Key.X => CutCommand,
                Key.V => PasteCommand,
                Key.Z => UndoCommand,
                Key.A => SelectAllCommand,
                _ => null,
            };

    /// <summary>Gets a rich-text formatting command for a key gesture.</summary>
    /// <param name="e">The key event.</param>
    /// <returns>The formatting command, or <see langword="null"/>.</returns>
    private ICommand? GetFormattingShortcutCommand(KeyEventArgs e) => !IsFormattingEnabled || IsReadOnlyInternal
        ? null
        : e.Key switch
            {
                Key.B => ToggleBoldCommand,
                Key.I => ToggleItalicCommand,
                Key.U => ToggleUnderlineCommand,
                Key.S when (e.KeyModifiers & KeyModifiers.Shift) == KeyModifiers.Shift => ToggleStrikethroughCommand,
                _ => null,
            };

    /// <summary>Applies a change typed in the editing text box to the document.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event data.</param>
    private void OnTextBoxTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (Volatile.Read(ref _isUpdating) != 0)
        {
            return;
        }

        var newText = _editingTextBox?.Text ?? string.Empty;
        if (TryApplyTrackedTextChange(newText))
        {
            return;
        }

        var before = CaptureHistory();
        if (!RichTextEditingShim.ApplyPlainTextChange(Document, newText, EncodeTypedText))
        {
            return;
        }

        Volatile.Write(ref _isUpdating, 1);
        try
        {
            Text = Document.Text;
            UpdateFormattedPresenter();
        }
        finally
        {
            Volatile.Write(ref _isUpdating, 0);
        }

        // A handler may change the text again, so the update must be over before the event.
        CommitHistory(before);
        RaiseEvent(new TextChangedEventArgs(TextChangedEvent));
    }

    /// <summary>Copies selection and caret changes from the editing text box to the control. It is ignored when page layout is enabled.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The property change data.</param>
    private void OnTextBoxPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (IsPageLayoutEnabled || _isCopyingSelection || Volatile.Read(ref _isUpdating) != 0)
        {
            return;
        }

        if ((e.Property == global::Avalonia.Controls.TextBox.SelectionStartProperty
                || e.Property == global::Avalonia.Controls.TextBox.SelectionEndProperty)
            && _editingTextBox is not null)
        {
            var max = Document.Length;
            SetSelectionIndexes(
                Math.Clamp(_editingTextBox.SelectionStart, 0, max),
                Math.Clamp(_editingTextBox.SelectionEnd, 0, max),
                Math.Clamp(_editingTextBox.CaretIndex, 0, max));
            SynchronizeSelectionFromIndexes(raiseEvent: true);
            UpdateContextMenuState();
        }
        else if (e.Property == global::Avalonia.Controls.TextBox.CaretIndexProperty
            && _editingTextBox is not null)
        {
            CaretIndex = Math.Clamp(_editingTextBox.CaretIndex, 0, Document.Length);
        }
    }

    /// <summary>Updates the display mode and selection when the editing text box gets focus.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The focus event data.</param>
    private void OnTextBoxGotFocus(object? sender, FocusChangedEventArgs e)
    {
        UpdateDisplayMode();
        SynchronizeSelectionFromIndexes(raiseEvent: false);
    }

    /// <summary>Refreshes the formatted view and display mode when the editing text box loses focus.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The focus event data.</param>
    private void OnTextBoxLostFocus(object? sender, FocusChangedEventArgs e)
    {
        UpdateFormattedPresenter();
        UpdateDisplayMode();
    }

    /// <summary>Selects the whole document.</summary>
    private void SelectAllCore()
    {
        SetSelectionIndexes(0, Document.Length, Document.Length);
        ApplySelectionToTextBox();
        SynchronizeSelectionFromIndexes(raiseEvent: true);
        NotifyCommandStateChanged();
    }

    /// <summary>Clears formatting from the whole document when there is a selection; otherwise clears the formatting for text typed next.</summary>
    private void ClearFormattingCore()
    {
        if (IsReadOnlyInternal)
        {
            return;
        }

        if (!HasSelection)
        {
            ClearTypingFormatting();
            return;
        }

        var before = CaptureHistory();
        Document.ClearFormatting();
        SyncTextFromDocument();
        UpdateFormattedPresenter();
        CommitHistory(before);
    }

    /// <summary>Replaces the document content with HTML.</summary>
    /// <param name="html">The HTML content. May be <see langword="null"/>.</param>
    /// <param name="resetUndo"><see langword="true"/> to clear the undo and redo history and the formatting for text typed next.</param>
    private void SetHtmlCore(string? html, bool resetUndo)
    {
        if (resetUndo)
        {
            _typingStyles.Clear();
            _typingStylePosition = -1;
        }

        Volatile.Write(ref _isUpdating, 1);
        Document.SetText(html);
        Text = html;
        if (_editingTextBox is not null)
        {
            _editingTextBox.Text = Document.PlainText;
            _editingTextBox.CaretIndex = Document.Length;
        }

        Volatile.Write(ref _isUpdating, 0);
        ClampSelectionToDocument();
        UpdateFormattedPresenter();
        if (resetUndo)
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        NotifyCommandStateChanged();
    }

    /// <summary>Creates the property changed handler table.</summary>
    /// <returns>The property changed handler table.</returns>
    private Dictionary<AvaloniaProperty, Action> CreatePropertyChangedHandlers() =>
        new()
        {
            [TextProperty] = OnTextPropertyChanged,
            [AcceptsReturnProperty] = () =>
                UpdateEditingTextBox(textBox => textBox.AcceptsReturn = AcceptsReturn),
            [AcceptsTabProperty] = () =>
                UpdateEditingTextBox(textBox => textBox.AcceptsTab = AcceptsTab),
            [TextWrappingProperty] = OnTextWrappingPropertyChanged,
            [HorizontalScrollBarVisibilityProperty] = () =>
                UpdateEditingTextBox(textBox =>
                    ScrollViewer.SetHorizontalScrollBarVisibility(
                        textBox,
                        HorizontalScrollBarVisibility)),
            [VerticalScrollBarVisibilityProperty] = () =>
                UpdateEditingTextBox(textBox =>
                    ScrollViewer.SetVerticalScrollBarVisibility(
                        textBox,
                        VerticalScrollBarVisibility)),
            [CaretBrushProperty] = () =>
                UpdateEditingTextBox(textBox => textBox.CaretBrush = CaretBrush),
            [SelectionBrushProperty] = () =>
                UpdateEditingTextBox(textBox => textBox.SelectionBrush = SelectionBrush),
            [IsReadOnlyProperty] = OnReadOnlyStatePropertyChanged,
            [IsTextSelectionEnabledProperty] = OnTextSelectionEnabledPropertyChanged,
            [SelectionStartProperty] = OnSelectionIndexPropertyChanged,
            [SelectionEndProperty] = OnSelectionIndexPropertyChanged,
            [CaretIndexProperty] = OnCaretIndexPropertyChanged,
            [IsDocumentEnabledProperty] = OnDocumentEnabledPropertyChanged,
            [IsDragDropEnabledProperty] = OnDragDropEnabledPropertyChanged,
            [EditModeProperty] = OnEditModePropertyChanged,
        };

    /// <summary>Updates the editing text box when it is available.</summary>
    /// <param name="update">The update action.</param>
    private void UpdateEditingTextBox(Action<global::Avalonia.Controls.TextBox> update)
    {
        if (_editingTextBox is null)
        {
            return;
        }

        update(_editingTextBox);
    }

    /// <summary>Handles text property updates.</summary>
    private void OnTextPropertyChanged()
    {
        Volatile.Write(ref _isUpdating, 1);
        try
        {
            Document.SetText(Text);
            _editingTextBox?.Text = Document.PlainText;
            UpdateFormattedPresenter();
        }
        finally
        {
            Volatile.Write(ref _isUpdating, 0);
        }

        ClampSelectionToDocument();
        RaiseEvent(new TextChangedEventArgs(TextChangedEvent));
    }

    /// <summary>Handles text wrapping property updates.</summary>
    private void OnTextWrappingPropertyChanged()
    {
        UpdateEditingTextBox(textBox => textBox.TextWrapping = TextWrapping);
        if (_formattedPresenter is null)
        {
            return;
        }

        _formattedPresenter.TextWrapping = TextWrapping;
    }

    /// <summary>Handles read-only state property updates.</summary>
    private void OnReadOnlyStatePropertyChanged()
    {
        var readOnly = IsReadOnly || IsTextSelectionEnabled;
        UpdateEditingTextBox(textBox => textBox.IsReadOnly = readOnly);
        SetAllowDropOnSurfaces(IsDragDropEnabled && !readOnly);
    }

    /// <summary>Handles text selection mode property updates.</summary>
    private void OnTextSelectionEnabledPropertyChanged()
    {
        OnReadOnlyStatePropertyChanged();
        UpdateDisplayMode();
    }

    /// <summary>Handles selection index property updates.</summary>
    private void OnSelectionIndexPropertyChanged()
    {
        if (_isCopyingSelection)
        {
            return;
        }

        ClampSelectionToDocument();
        ApplySelectionToTextBox();
        SynchronizeSelectionFromIndexes(raiseEvent: true);
    }

    /// <summary>Handles caret index property updates.</summary>
    private void OnCaretIndexPropertyChanged()
    {
        if (_isCopyingSelection)
        {
            return;
        }

        var boundedCaret = Math.Clamp(CaretIndex, 0, Document.Length);
        if (CaretIndex != boundedCaret)
        {
            CaretIndex = boundedCaret;
        }

        if (IsPageLayoutEnabled || _editingTextBox is null)
        {
            return;
        }

        _editingTextBox.CaretIndex = boundedCaret;
    }

    /// <summary>Handles document enabled property updates.</summary>
    private void OnDocumentEnabledPropertyChanged()
    {
        if (_formattedPresenter is null)
        {
            return;
        }

        _formattedPresenter.IsHitTestVisible = IsDocumentEnabled;
    }

    /// <summary>Handles drag and drop enabled property updates.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnDragDropEnabledPropertyChanged() =>
        SetAllowDropOnSurfaces(IsDragDropEnabled && !IsReadOnlyInternal);

    /// <summary>Handles edit mode property updates.</summary>
    private void OnEditModePropertyChanged()
    {
        UpdateEditingTextBox(textBox => textBox.IsReadOnly = IsReadOnlyInternal);
        SetAllowDropOnSurfaces(IsDragDropEnabled && !IsReadOnlyInternal);
        UpdateDisplayMode();
        NotifyCommandStateChanged();
    }

    /// <summary>Sets drag and drop availability on all rich text surfaces.</summary>
    /// <param name="allowDrop">Whether drag and drop is allowed.</param>
    private void SetAllowDropOnSurfaces(bool allowDrop)
    {
        DragDrop.SetAllowDrop(this, allowDrop);
        RichTextHelpers.SetAllowDrop(_editingTextBox, allowDrop);
        RichTextHelpers.SetAllowDrop(_formattedPresenter, allowDrop);
    }

    /// <summary>Gets the clipboard adapter to use.</summary>
    /// <returns>The adapter that you set, or the default adapter of the control.</returns>
    private IRichTextClipboardAdapter GetClipboardAdapter() =>
        ClipboardAdapter ?? _defaultClipboardAdapter;

    /// <summary>Gets the clipboard associated with the current top-level control.</summary>
    /// <returns>The platform clipboard when the control is attached to a top level.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private global::Avalonia.Input.Platform.IClipboard? GetSystemClipboard() =>
        TopLevel.GetTopLevel(this)?.Clipboard;

    /// <summary>Determines whether the clipboard has content that can be pasted.</summary>
    /// <param name="clipboard">The clipboard adapter.</param>
    /// <returns><see langword="true"/> when pasteable content is available.</returns>
    private bool HasPasteContent(IRichTextClipboardAdapter clipboard) =>
        (IsRichClipboardEnabled && clipboard.ContainsHtml)
        || (IsRichClipboardEnabled && clipboard is IRichTextRtfClipboardAdapter { RtfText.Length: > 0 })
        || clipboard.ContainsPlainText
        || (
            IsImagePasteEnabled
            && clipboard.ContainsImage
            && RichTextHelpers.IsSupportedImageSource(clipboard.ImageSource));
}
