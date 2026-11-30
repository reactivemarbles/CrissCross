// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Automation.Peers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>A Windows UI Automation text range, which is a span of a rich document between a start and an end insertion position.</summary>
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
[SupportedOSPlatform("windows")]
[RequiresDynamicCode("Windows UI Automation uses built-in COM callable wrappers and VARIANT marshaling.")]
[RequiresUnreferencedCode("Built-in COM callable wrappers require the public provider interface metadata.")]
internal sealed partial class WindowsTextRangeProvider : IWindowsTextRangeProvider
{
    /// <summary>The number of boundaries that surround one text unit, a start and an end.</summary>
    private const int EndpointCount = 2;

    /// <summary>The number of values that describe one bounding rectangle: left, top, width and height.</summary>
    private const int RectangleValueCount = 4;

    /// <summary>The position of the width within the four values of a bounding rectangle.</summary>
    private const int RectangleWidthIndex = 2;

    /// <summary>The position of the height within the four values of a bounding rectangle.</summary>
    private const int RectangleHeightIndex = 3;

    /// <summary>The automation node that owns the rich document and runs calls on the editor thread.</summary>
    private readonly WindowsAutomationNode _node;

    /// <summary>The stored start position of the range. It may be outside the document after the text changes.</summary>
    private int _start;

    /// <summary>The stored end position of the range. It may be outside the document after the text changes.</summary>
    private int _end;

    /// <summary>Initializes a new instance of the <see cref="WindowsTextRangeProvider"/> class.</summary>
    /// <param name="node">The automation node for the document that owns the range.</param>
    /// <param name="start">The insertion position at one end of the range. The smaller of the two positions becomes the start.</param>
    /// <param name="end">The insertion position at the other end of the range. The larger of the two positions becomes the end.</param>
    internal WindowsTextRangeProvider(WindowsAutomationNode node, int start, int end)
    {
        _node = node;
        _start = Math.Min(start, end);
        _end = Math.Max(start, end);
    }

    /// <summary>Gets the rich text editor that holds the document.</summary>
    /// <exception cref="InvalidOperationException">The automation node does not own a rich document.</exception>
    private RichTextBox Editor => _node.Editor ?? throw new InvalidOperationException("The node does not own a rich document.");

    /// <summary>Gets the start position of the range, limited to the current length of the document.</summary>
    private int Start => Math.Clamp(_start, 0, Editor.Document.Length);

    /// <summary>Gets the end position of the range. It is never before the start or past the end of the document.</summary>
    private int End => Math.Clamp(_end, Start, Editor.Document.Length);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider Clone() => Invoke<IWindowsTextRangeProvider>(() => new WindowsTextRangeProvider(_node, Start, End));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Compare(IWindowsTextRangeProvider range) => Invoke(() =>
    {
        var other = ValidateRange(range);
        return Start == other.Start && End == other.End;
    });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareEndpoints(
        WindowsTextPatternRangeEndpoint endpoint,
        IWindowsTextRangeProvider targetRange,
        WindowsTextPatternRangeEndpoint targetEndpoint) =>
        Invoke(() => GetEndpoint(endpoint) - ValidateRange(targetRange).GetEndpoint(targetEndpoint));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ExpandToEnclosingUnit(WindowsTextUnit unit) => Invoke(() => ExpandCore(unit));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider? FindText(string text, bool backward, bool ignoreCase) => Invoke(() => FindTextCore(text, backward, ignoreCase));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double[] GetBoundingRectangles() => Invoke(GetBoundingRectanglesCore);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsRawElementProviderSimple GetEnclosingElement() => Invoke(GetEnclosingElementCore);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetText(int maxLength) => Invoke(() =>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, -1);
        var length = End - Start;
        return Editor.Document.PlainText.Substring(Start, maxLength < 0 ? length : Math.Min(length, maxLength));
    });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Move(WindowsTextUnit unit, int count) => Invoke(() => MoveCore(unit, count));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int MoveEndpointByUnit(WindowsTextPatternRangeEndpoint endpoint, WindowsTextUnit unit, int count) => Invoke(() =>
    {
        var moved = WindowsTextUnits.MoveEndpoint(WindowsTextUnits.GetBoundaries(Editor, unit), GetEndpoint(endpoint), count);
        SetEndpoint(endpoint, moved.Offset);
        return moved.Moved;
    });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MoveEndpointByRange(
        WindowsTextPatternRangeEndpoint endpoint,
        IWindowsTextRangeProvider targetRange,
        WindowsTextPatternRangeEndpoint targetEndpoint) =>
        Invoke(() => SetEndpoint(endpoint, ValidateRange(targetRange).GetEndpoint(targetEndpoint)));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Select() => Invoke(() => new RichTextAutomationRange(Editor, Start, End).Select());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddToSelection() => Invoke(static () => throw new InvalidOperationException("The document supports one selection."));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RemoveFromSelection() => AddToSelection();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ScrollIntoView(bool alignToTop) => Invoke(() => Editor.ScrollAutomationRange(Start, End, alignToTop));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsRawElementProviderSimple[] GetChildren() => Invoke(GetChildrenCore);

    /// <summary>Runs an accessibility query on the editor thread and returns its result.</summary>
    /// <typeparam name="T">The type of value that the query returns.</typeparam>
    /// <param name="action">The query to run.</param>
    /// <returns>The value that the query returns.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Invoke<T>(Func<T> action) => _node.Context.Invoke(action);

    /// <summary>Runs an accessibility action that changes state on the editor thread.</summary>
    /// <param name="action">The action to run.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Invoke(Action action) => _node.Context.Invoke(action);

    /// <summary>Checks that another text range belongs to the same document as this range.</summary>
    /// <param name="range">The other text range.</param>
    /// <returns>The other range as a <see cref="WindowsTextRangeProvider"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="range"/> belongs to another document or is not a range from this library.</exception>
    private WindowsTextRangeProvider ValidateRange(IWindowsTextRangeProvider range) =>
        range is WindowsTextRangeProvider other && other._node.Context == _node.Context && ReferenceEquals(other.Editor, Editor)
            ? other
            : throw new ArgumentException("The range belongs to another document.", nameof(range));

    /// <summary>Gets the position of the start or end of the range.</summary>
    /// <param name="endpoint">The end of the range to read.</param>
    /// <returns>The insertion position of that end.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="endpoint"/> is neither the start nor the end.</exception>
    private int GetEndpoint(WindowsTextPatternRangeEndpoint endpoint) => endpoint switch
    {
        WindowsTextPatternRangeEndpoint.Start => Start,
        WindowsTextPatternRangeEndpoint.End => End,
        _ => throw new ArgumentOutOfRangeException(nameof(endpoint)),
    };

    /// <summary>Moves one end of the range. If it passes the other end, the other end moves to the same position.</summary>
    /// <param name="endpoint">The end of the range to move.</param>
    /// <param name="offset">The new insertion position.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="endpoint"/> is neither the start nor the end.</exception>
    private void SetEndpoint(WindowsTextPatternRangeEndpoint endpoint, int offset)
    {
        var start = Start;
        var end = End;
        _ = GetEndpoint(endpoint);
        _start = endpoint == WindowsTextPatternRangeEndpoint.Start ? offset : Math.Min(start, offset);
        _end = endpoint == WindowsTextPatternRangeEndpoint.End ? offset : Math.Max(end, offset);
    }

    /// <summary>Changes the range to cover the whole text unit that contains its start. A text unit is a span such as a character or word.</summary>
    /// <param name="unit">The kind of text unit.</param>
    private void ExpandCore(WindowsTextUnit unit)
    {
        var boundaries = WindowsTextUnits.GetBoundaries(Editor, unit);
        var index = WindowsTextUnits.GetUnitIndex(boundaries, Start);
        _start = boundaries[index];
        _end = boundaries[Math.Min(index + 1, boundaries.Count - 1)];
    }

    /// <summary>Moves the range by a number of text units. An empty range stays empty. Other ranges end up covering one text unit.</summary>
    /// <param name="unit">The kind of text unit to move by.</param>
    /// <param name="count">The number of units to move. A negative number moves toward the start of the document, and zero does nothing.</param>
    /// <returns>The number of units actually moved, with the same sign convention as <paramref name="count"/>.</returns>
    private int MoveCore(WindowsTextUnit unit, int count)
    {
        if (count == 0)
        {
            return 0;
        }

        var boundaries = WindowsTextUnits.GetBoundaries(Editor, unit);
        if (Start == End)
        {
            var moved = WindowsTextUnits.MoveEndpoint(boundaries, Start, count);
            _start = moved.Offset;
            _end = moved.Offset;
            return moved.Moved;
        }

        var origin = WindowsTextUnits.GetUnitIndex(boundaries, Start);
        var target = (int)Math.Clamp((long)origin + count, 0, Math.Max(0, boundaries.Count - EndpointCount));
        _start = boundaries[target];
        _end = boundaries[Math.Min(target + 1, boundaries.Count - 1)];
        return target - origin;
    }

    /// <summary>Searches for text inside this range, using an ordinal comparison.</summary>
    /// <param name="text">The text to find. It must not be null or empty.</param>
    /// <param name="backward"><see langword="true"/> to find the last match; <see langword="false"/> to find the first.</param>
    /// <param name="ignoreCase"><see langword="true"/> to ignore differences between upper and lower case.</param>
    /// <returns>The range of the match, or <see langword="null"/> when there is no match.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    private WindowsTextRangeProvider? FindTextCore(string text, bool backward, bool ignoreCase)
    {
        ArgumentException.ThrowIfNullOrEmpty(text);
        var source = Editor.Document.PlainText.Substring(Start, End - Start);
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var index = backward ? source.LastIndexOf(text, comparison) : source.IndexOf(text, comparison);
        return index < 0 ? null : new WindowsTextRangeProvider(_node, Start + index, Start + index + text.Length);
    }

    /// <summary>Gets the screen rectangles around the visible text in this range.</summary>
    /// <returns>Four numbers for each rectangle, in screen coordinates: left, top, width and height. The array is empty when no text is visible.</returns>
    private double[] GetBoundingRectanglesCore()
    {
        var rectangles = Editor.GetAutomationVisibleRectangles(Start, End - Start);
        var result = new double[rectangles.Count * RectangleValueCount];
        for (var index = 0; index < rectangles.Count; index++)
        {
            var rectangle = _node.Context.ToScreenRectangle(rectangles[index]);
            var first = index * RectangleValueCount;
            result[first] = rectangle.Left;
            result[first + 1] = rectangle.Top;
            result[first + RectangleWidthIndex] = rectangle.Width;
            result[first + RectangleHeightIndex] = rectangle.Height;
        }

        return result;
    }

    /// <summary>Gets the child elements that lie fully inside this range. Plain text elements are left out.</summary>
    /// <returns>The automation nodes for the matching child elements, or an empty array.</returns>
    private IWindowsRawElementProviderSimple[] GetChildrenCore()
    {
        var result = new List<IWindowsRawElementProviderSimple>();
        foreach (var child in _node.Peer.GetChildren())
        {
            if (child is RichTextSemanticAutomationPeer peer && peer.DocumentStart >= Start && peer.DocumentEnd <= End
                && peer.GetAutomationControlType() != AutomationControlType.Text)
            {
                result.Add(_node.Context.Node(peer));
            }
        }

        return result.ToArray();
    }

    /// <summary>Finds the smallest element that contains the whole range. Plain text elements are skipped.</summary>
    /// <returns>The automation node for that element. This is the document node when no child element contains the range.</returns>
    private IWindowsRawElementProviderSimple GetEnclosingElementCore()
    {
        var peer = FindEnclosingPeer(_node.Peer);
        return _node.Context.Node(peer);
    }

    /// <summary>Searches down the child elements for the smallest one that contains both ends of the range.</summary>
    /// <param name="parent">An automation peer that contains the range. An automation peer describes a control to accessibility tools.</param>
    /// <returns>The innermost automation peer that contains the range, or <paramref name="parent"/> when no child does.</returns>
    private AutomationPeer FindEnclosingPeer(AutomationPeer parent)
    {
        foreach (var child in parent.GetChildren())
        {
            if (child is RichTextSemanticAutomationPeer peer && peer.DocumentStart <= Start && peer.DocumentEnd >= End
                && peer.GetAutomationControlType() != AutomationControlType.Text)
            {
                return FindEnclosingPeer(peer);
            }
        }

        return parent;
    }
}
