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

/// <summary>Lets Windows UI Automation read the text of a <see cref="RichTextBox"/> through the native text pattern.</summary>
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
[SupportedOSPlatform("windows")]
[RequiresDynamicCode("Windows UI Automation uses built-in COM callable wrappers and VARIANT marshaling.")]
[RequiresUnreferencedCode("Built-in COM callable wrappers require the public provider interface metadata.")]
internal sealed class WindowsTextProvider : IWindowsTextProvider
{
    /// <summary>The automation node that owns the rich document and runs calls on the editor thread.</summary>
    private readonly WindowsAutomationNode _node;

    /// <summary>Initializes a new instance of the <see cref="WindowsTextProvider"/> class.</summary>
    /// <param name="node">The automation node for the rich document.</param>
    internal WindowsTextProvider(WindowsAutomationNode node) => _node = node;

    /// <summary>Gets the rich text editor that holds the document.</summary>
    /// <exception cref="InvalidOperationException">The automation node does not own a rich document.</exception>
    private RichTextBox Editor => _node.Editor ?? throw new InvalidOperationException("The node does not own a rich document.");

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider GetDocumentRange() => _node.Context.Invoke<IWindowsTextRangeProvider>(() => CreateRange(0, Editor.Document.Length));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public WindowsSupportedTextSelection GetSupportedTextSelection() => _node.Context.Invoke(static () => WindowsSupportedTextSelection.Single);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider[] GetSelection() => _node.Context.Invoke<IWindowsTextRangeProvider[]>(() => [CreateRange(Editor.SelectionStart, Editor.SelectionEnd)]);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider[] GetVisibleRanges() => _node.Context.Invoke(GetVisibleRangesCore);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider RangeFromChild(IWindowsRawElementProviderSimple childElement) => _node.Context.Invoke<IWindowsTextRangeProvider>(() => RangeFromChildCore(childElement));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IWindowsTextRangeProvider RangeFromPoint(WindowsAutomationPoint point) => _node.Context.Invoke<IWindowsTextRangeProvider>(() =>
    {
        var offset = Editor.GetAutomationDocumentPosition(_node.Context.ToRootPoint(point.X, point.Y));
        return CreateRange(offset, offset);
    });

    /// <summary>Finds the grapheme boundary at or next to an insertion position. A grapheme is one character as the user sees it.</summary>
    /// <param name="boundaries">The grapheme boundary positions in the document, in ascending order.</param>
    /// <param name="offset">The insertion position to look up.</param>
    /// <param name="roundUp"><see langword="true"/> to pick the next boundary when the position falls between two; otherwise, the previous one.</param>
    /// <returns>The index of the chosen boundary in <paramref name="boundaries"/>.</returns>
    private static int GetBoundaryIndex(List<int> boundaries, int offset, bool roundUp)
    {
        var index = boundaries.BinarySearch(offset);
        if (index >= 0)
        {
            return index;
        }

        return roundUp ? ~index : ~index - 1;
    }

    /// <summary>Creates a text range over part of this document.</summary>
    /// <param name="start">The insertion position at one end of the range.</param>
    /// <param name="end">The insertion position at the other end of the range.</param>
    /// <returns>A new text range provider. The provider puts the two positions in ascending order.</returns>
    private WindowsTextRangeProvider CreateRange(int start, int end) => new(_node, start, end);

    /// <summary>Gets the text range that a child element of the document covers.</summary>
    /// <param name="child">An automation element for content inside this document.</param>
    /// <returns>The text range from the start of the child element to its end.</returns>
    /// <exception cref="ArgumentException"><paramref name="child"/> is not an element inside this document.</exception>
    private WindowsTextRangeProvider RangeFromChildCore(IWindowsRawElementProviderSimple child)
    {
        if (child is not WindowsAutomationNode node || node.Context != _node.Context
            || node.Peer is not RichTextSemanticAutomationPeer peer || !ReferenceEquals(peer.Editor, Editor))
        {
            throw new ArgumentException("The element is not a descendant of this text provider.", nameof(child));
        }

        return CreateRange(peer.DocumentStart, peer.DocumentEnd);
    }

    /// <summary>Finds the parts of the document that are visible on screen.</summary>
    /// <returns>The visible text ranges in document order. For an empty document, one empty range when the caret is visible; otherwise, an empty array.</returns>
    private IWindowsTextRangeProvider[] GetVisibleRangesCore()
    {
        if (Editor.Document.Length == 0)
        {
            return Editor.IsAutomationCaretVisible() ? [CreateRange(0, 0)] : [];
        }

        var rectangles = Editor.GetAutomationVisibleRectangles(0, Editor.Document.Length);
        var boundaries = WindowsTextUnits.GetBoundaries(Editor, WindowsTextUnit.Character);
        var intervals = new List<(int Start, int End)>();
        foreach (var rectangle in rectangles)
        {
            var interval = MapVisibleRectangle(rectangle, boundaries);
            if (interval.End > interval.Start)
            {
                intervals.Add(interval);
            }
        }

        intervals.Sort(static (left, right) => left.Start.CompareTo(right.Start));
        return CreateVisibleRanges(intervals);
    }

    /// <summary>Finds the text that a visible line rectangle covers. Only the characters at each edge are checked for visibility.</summary>
    /// <param name="rectangle">The visible part of a line, in the coordinates of the window root.</param>
    /// <param name="boundaries">The grapheme boundary positions in the document, in ascending order.</param>
    /// <returns>The start and end insertion positions of the visible text. The two positions are equal when no text is visible.</returns>
    private (int Start, int End) MapVisibleRectangle(in global::Avalonia.Rect rectangle, List<int> boundaries)
    {
        const double centerFactor = 0.5;
        var middle = rectangle.Top + (rectangle.Height * centerFactor);
        var left = Editor.GetAutomationDocumentPosition(new(rectangle.Left, middle));
        var right = Editor.GetAutomationDocumentPosition(new(rectangle.Right, middle));
        var first = GetBoundaryIndex(boundaries, Math.Min(left, right), false);
        var last = GetBoundaryIndex(boundaries, Math.Max(left, right), true);
        first = Math.Max(0, first - 1);
        last = Math.Min(boundaries.Count - 1, last + 1);
        while (first < last && !IsVisibleGrapheme(boundaries, first))
        {
            first++;
        }

        while (last > first && !IsVisibleGrapheme(boundaries, last - 1))
        {
            last--;
        }

        return (boundaries[first], boundaries[last]);
    }

    /// <summary>Checks whether any part of one grapheme is visible on screen.</summary>
    /// <param name="boundaries">The grapheme boundary positions in the document, in ascending order.</param>
    /// <param name="index">The index of the boundary where the grapheme starts. It must be less than the last index.</param>
    /// <returns><see langword="true"/> if any part of the grapheme is visible; otherwise, <see langword="false"/>.</returns>
    private bool IsVisibleGrapheme(List<int> boundaries, int index) =>
        Editor.GetAutomationVisibleRectangles(boundaries[index], boundaries[index + 1] - boundaries[index]).Count > 0;

    /// <summary>Joins intervals that overlap or touch, and keeps separate intervals apart.</summary>
    /// <param name="intervals">The visible intervals, sorted by start position.</param>
    /// <returns>One text range for each joined interval, or an empty array when there are no intervals.</returns>
    private IWindowsTextRangeProvider[] CreateVisibleRanges(List<(int Start, int End)> intervals)
    {
        var result = new List<IWindowsTextRangeProvider>();
        if (intervals.Count == 0)
        {
            return [];
        }

        var current = intervals[0];
        for (var index = 1; index < intervals.Count; index++)
        {
            var next = intervals[index];
            if (next.Start <= current.End)
            {
                current.End = Math.Max(current.End, next.End);
            }
            else
            {
                result.Add(CreateRange(current.Start, current.End));
                current = next;
            }
        }

        result.Add(CreateRange(current.Start, current.End));
        return result.ToArray();
    }
}
