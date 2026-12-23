// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Represents a rich editing control that provides multi-line text editing capabilities with visual formatting.
/// Supports bold, italic, underline, and strikethrough formatting via keyboard shortcuts and context menu.
/// </summary>
/// <remarks>
/// Key features matching WPF RichTextBox:
/// <list type="bullet">
/// <item><description>Multi-line text editing with word wrap.</description></item>
/// <item><description>Visual text formatting (Bold, Italic, Underline, Strikethrough).</description></item>
/// <item><description>Keyboard shortcuts (Ctrl+B, Ctrl+I, Ctrl+U).</description></item>
/// <item><description>Context menu with formatting options.</description></item>
/// <item><description>Undo/Redo support.</description></item>
/// <item><description>Save/Load content to/from files or streams.</description></item>
/// </list>
/// </remarks>
public partial class RichTextBox : TemplatedControl
{
    /// <summary>Identifies the <see cref="Text"/> property.</summary>
    public static readonly StyledProperty<string?> TextProperty = AvaloniaProperty.Register<
        RichTextBox,
        string?
    >(nameof(Text), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="AcceptsReturn"/> property.</summary>
    public static readonly StyledProperty<bool> AcceptsReturnProperty = AvaloniaProperty.Register<
        RichTextBox,
        bool
    >(nameof(AcceptsReturn), true);

    /// <summary>Identifies the <see cref="AcceptsTab"/> property.</summary>
    public static readonly StyledProperty<bool> AcceptsTabProperty = AvaloniaProperty.Register<
        RichTextBox,
        bool
    >(nameof(AcceptsTab), true);

    /// <summary>Identifies the <see cref="IsReadOnly"/> property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<
        RichTextBox,
        bool
    >(nameof(IsReadOnly), false);

    /// <summary>Identifies the <see cref="IsTextSelectionEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsTextSelectionEnabledProperty =
        AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsTextSelectionEnabled), false);

    /// <summary>Identifies the <see cref="TextWrapping"/> property.</summary>
    public static readonly StyledProperty<TextWrapping> TextWrappingProperty =
        AvaloniaProperty.Register<RichTextBox, TextWrapping>(
            nameof(TextWrapping),
            TextWrapping.Wrap);

    /// <summary>Identifies the <see cref="HorizontalScrollBarVisibility"/> property.</summary>
    public static readonly StyledProperty<ScrollBarVisibility> HorizontalScrollBarVisibilityProperty =
        AvaloniaProperty.Register<RichTextBox, ScrollBarVisibility>(
            nameof(HorizontalScrollBarVisibility),
            ScrollBarVisibility.Disabled);

    /// <summary>Identifies the <see cref="VerticalScrollBarVisibility"/> property.</summary>
    public static readonly StyledProperty<ScrollBarVisibility> VerticalScrollBarVisibilityProperty =
        AvaloniaProperty.Register<RichTextBox, ScrollBarVisibility>(
            nameof(VerticalScrollBarVisibility),
            ScrollBarVisibility.Auto);

    /// <summary>Identifies the <see cref="CaretBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> CaretBrushProperty = AvaloniaProperty.Register<
        RichTextBox,
        IBrush?
    >(nameof(CaretBrush), Brushes.White);

    /// <summary>Identifies the <see cref="SelectionBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> SelectionBrushProperty =
        AvaloniaProperty.Register<RichTextBox, IBrush?>(
            nameof(SelectionBrush),
            Brush.Parse("#400078D4"));

    /// <summary>Identifies the <see cref="Watermark"/> property.</summary>
    public static readonly StyledProperty<string?> WatermarkProperty = AvaloniaProperty.Register<
        RichTextBox,
        string?
    >(nameof(Watermark));

    /// <summary>Identifies the <see cref="IsFormattingEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsFormattingEnabledProperty =
        AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsFormattingEnabled), true);

    /// <summary>Identifies the <see cref="IsDocumentEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsDocumentEnabledProperty =
        AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsDocumentEnabled), false);

    /// <summary>Identifies the <see cref="IsDragDropEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsDragDropEnabledProperty =
        AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsDragDropEnabled), true);

    /// <summary>Identifies the <see cref="EditMode"/> property.</summary>
    public static readonly StyledProperty<RichTextEditMode> EditModeProperty =
        AvaloniaProperty.Register<RichTextBox, RichTextEditMode>(
            nameof(EditMode),
            RichTextEditMode.EditOnFocus);

    /// <summary>Identifies the <see cref="IsRichClipboardEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsRichClipboardEnabledProperty =
        AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsRichClipboardEnabled), true);

    /// <summary>Identifies the <see cref="IsImagePasteEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsImagePasteEnabledProperty =
        AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsImagePasteEnabled), true);

    /// <summary>Identifies the <see cref="IsImageDropEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsImageDropEnabledProperty =
        AvaloniaProperty.Register<RichTextBox, bool>(nameof(IsImageDropEnabled), true);

    /// <summary>Identifies the <see cref="MaxDroppedTextFileBytes"/> property.</summary>
    public static readonly StyledProperty<long> MaxDroppedTextFileBytesProperty =
        AvaloniaProperty.Register<RichTextBox, long>(nameof(MaxDroppedTextFileBytes), 1_048_576);

    /// <summary>Identifies the <see cref="SelectionStart"/> property.</summary>
    public static readonly StyledProperty<int> SelectionStartProperty = AvaloniaProperty.Register<
        RichTextBox,
        int
    >(nameof(SelectionStart));

    /// <summary>Identifies the <see cref="SelectionEnd"/> property.</summary>
    public static readonly StyledProperty<int> SelectionEndProperty = AvaloniaProperty.Register<
        RichTextBox,
        int
    >(nameof(SelectionEnd));

    /// <summary>Identifies the <see cref="CaretIndex"/> property.</summary>
    public static readonly StyledProperty<int> CaretIndexProperty = AvaloniaProperty.Register<
        RichTextBox,
        int
    >(nameof(CaretIndex));

    /// <summary>Defines the <see cref="TextChanged"/> event.</summary>
    public static readonly RoutedEvent<TextChangedEventArgs> TextChangedEvent =
        RoutedEvent.Register<RichTextBox, TextChangedEventArgs>(
            nameof(TextChanged),
            RoutingStrategies.Bubble);

    /// <summary>Defines the <see cref="SelectionChanged"/> event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> SelectionChangedEvent =
        RoutedEvent.Register<RichTextBox, RoutedEventArgs>(
            nameof(SelectionChanged),
            RoutingStrategies.Bubble);

    /// <summary>Defines the <see cref="FormattingApplied"/> event.</summary>
    public static readonly RoutedEvent<FormattingEventArgs> FormattingAppliedEvent =
        RoutedEvent.Register<RichTextBox, FormattingEventArgs>(
            nameof(FormattingApplied),
            RoutingStrategies.Bubble);

    /// <summary>The estimated character width as a fraction of the font size.</summary>
    private const double CharacterWidthFontScale = 0.6D;

    /// <summary>The estimated character width to use when the font size is not above 0.</summary>
    private const double DefaultCharacterWidth = 8.4D;

    /// <summary>The estimated line height as a multiple of the font size.</summary>
    private const double LineHeightFontScale = 1.4D;

    /// <summary>The estimated line height to use when the font size is not above 0.</summary>
    private const double DefaultLineHeight = 19.6D;

    /// <summary>The small font size offered by the context menu.</summary>
    private const double SmallFontSize = 12D;

    /// <summary>The medium font size offered by the context menu.</summary>
    private const double MediumFontSize = 16D;

    /// <summary>The large font size offered by the context menu.</summary>
    private const double LargeFontSize = 20D;

    /// <summary>The number of bytes needed to check a WebP image header.</summary>
    private const int WebPHeaderLength = 12;

    /// <summary>The number of bytes in the RIFF container marker at the start of a WebP file.</summary>
    private const int RiffSignatureLength = 4;

    /// <summary>The byte position of the WebP marker in the file header.</summary>
    private const int WebPSignatureOffset = 8;

    /// <summary>The action to run when each tracked property changes.</summary>
    private readonly Dictionary<AvaloniaProperty, Action> _propertyChangedHandlers;

    /// <summary>The saved states that undo can restore.</summary>
    private readonly Stack<RichTextHistoryEntry> _undoStack = new();

    /// <summary>The saved states that redo can restore.</summary>
    private readonly Stack<RichTextHistoryEntry> _redoStack = new();

    /// <summary>The in-memory clipboard used when no other clipboard is available.</summary>
    private readonly IRichTextClipboardAdapter _defaultClipboardAdapter =
        new RichTextMemoryClipboardAdapter();

    /// <summary>The text box from the control template that accepts typed input.</summary>
    private global::Avalonia.Controls.TextBox? _editingTextBox;

    /// <summary>The view from the control template that shows formatted content.</summary>
    private FormattedTextPresenter? _formattedPresenter;

    /// <summary>Scroll host for formatted display and image overlays.</summary>
    private global::Avalonia.Controls.ScrollViewer? _displayScrollViewer;

    /// <summary>Composed image layer used because text inlines do not render child visuals reliably.</summary>
    private Canvas? _imageOverlay;

    /// <summary>The editor context menu, or <see langword="null"/> before it is created.</summary>
    private ContextMenu? _contextMenu;

    /// <summary>Set to 1 while the control updates its own content, so that change handlers ignore the update.</summary>
    private int _isUpdating;

    /// <summary>Whether the selection is being copied to or from the editing text box, so that the copy is not sent back.</summary>
    private bool _isCopyingSelection;

    /// <summary>Initializes a new instance of the <see cref="RichTextBox"/> class.</summary>
    public RichTextBox()
    {
        _propertyChangedHandlers = CreatePropertyChangedHandlers();
        Document = new();
        Selection = new(Document);
        InitializeInputMethod();
        InitializeHyperlinkInput();
        CopyCommand = new RichTextCommand(_ => CopyCore(), _ => CanCopy);
        CutCommand = new RichTextCommand(_ => CutCore(), _ => CanCut);
        PasteCommand = new RichTextCommand(_ => PasteCore(), _ => CanPaste);
        UndoCommand = new RichTextCommand(_ => UndoCore(), _ => CanUndo);
        RedoCommand = new RichTextCommand(_ => RedoCore(), _ => CanRedo);
        SelectAllCommand = new RichTextCommand(_ => SelectAllCore(), _ => Document.Length > 0);
        ToggleBoldCommand = new RichTextCommand(
            _ => ApplyFormattingToSelection(TextFormatType.Bold),
            _ => CanApplyFormatting);
        ToggleItalicCommand = new RichTextCommand(
            _ => ApplyFormattingToSelection(TextFormatType.Italic),
            _ => CanApplyFormatting);
        ToggleUnderlineCommand = new RichTextCommand(
            _ => ApplyFormattingToSelection(TextFormatType.Underline),
            _ => CanApplyFormatting);
        ToggleStrikethroughCommand = new RichTextCommand(
            _ => ApplyFormattingToSelection(TextFormatType.Strikethrough),
            _ => CanApplyFormatting);
        ClearFormattingCommand = new RichTextCommand(
            _ => ClearFormattingCore(),
            _ => !IsReadOnlyInternal && IsFormattingEnabled && (HasAnyFormatting() || _typingStyles.Count > 0));
        SetFontFamilyCommand = new RichTextCommand(
            parameter => SetSelectionFontFamily(parameter?.ToString() ?? string.Empty),
            parameter => CanApplyFormatting && !string.IsNullOrWhiteSpace(parameter?.ToString()));
        SetFontSizeCommand = new RichTextCommand(
            parameter =>
                SetSelectionFontSize(Convert.ToDouble(parameter, CultureInfo.InvariantCulture)),
            parameter => CanApplyFormatting && parameter is not null);
        SetForegroundCommand = new RichTextCommand(
            parameter => SetSelectionForeground((Color)parameter!),
            parameter => CanApplyFormatting && parameter is Color);
        SetHighlightCommand = new RichTextCommand(
            parameter => SetSelectionHighlight((Color)parameter!),
            parameter => CanApplyFormatting && parameter is Color);
        Focusable = true;
        LostFocus += (_, _) => UpdatePageSelection();

        AddHandler(
            DragDrop.DragOverEvent,
            OnDragOver,
            RoutingStrategies.Tunnel | RoutingStrategies.Bubble,
            true);
        AddHandler(
            DragDrop.DropEvent,
            OnDrop,
            RoutingStrategies.Tunnel | RoutingStrategies.Bubble,
            true);
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel, true);
        AddHandler(ContextRequestedEvent, OnContextRequested, RoutingStrategies.Tunnel);
        _ = SetValue(DragDrop.AllowDropProperty, true);

        Text = string.Empty;
        Document.SetText(Text);
    }
}
