// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides accessible document coordinates and editing actions.</summary>
[System.Diagnostics.DebuggerDisplay("RichTextBox: {IsAutomationReadOnly}")]
public partial class RichTextBox
{
    /// <summary>Gets whether accessibility clients may change document content.</summary>
    internal bool IsAutomationReadOnly => IsReadOnlyInternal;

    /// <summary>Gets separate measured page-story peers without changing body offsets.</summary>
    /// <returns>The page-story peers.</returns>
    internal IReadOnlyList<AutomationPeer> GetAutomationStories() => IsPageLayoutEnabled ? _pagedPresenter?.CreateAutomationStories(this) ?? [] : [];

    /// <summary>Gets measured range rectangles in top-level coordinates.</summary>
    /// <param name="start">The first document position.</param>
    /// <param name="length">The range length.</param>
    /// <returns>The measured rectangles, or an empty list before layout.</returns>
    internal IReadOnlyList<Rect> GetAutomationRangeRectangles(int start, int length)
    {
        var view = GetShownTextView();
        var root = global::Avalonia.Controls.TopLevel.GetTopLevel(this);
        if (view is null || root is null || view.TransformToVisual(root) is not { } transform)
        {
            return [];
        }

        var transformed = new List<Rect>();
        foreach (var rectangle in RichTextViewGeometry.GetRange(view, start, length))
        {
            transformed.Add(rectangle.TransformToAABB(transform));
        }

        return transformed;
    }

    /// <summary>Maps a top-level point to a document offset.</summary>
    /// <param name="point">The point in top-level coordinates.</param>
    /// <returns>The nearest insertion position.</returns>
    internal int GetAutomationDocumentPosition(Point point)
    {
        var view = GetShownTextView();
        var root = global::Avalonia.Controls.TopLevel.GetTopLevel(this);
        return view is null || root is null || root.TransformToVisual(view) is not { } transform
            ? 0
            : RichTextViewGeometry.GetPosition(view, point.Transform(transform));
    }

    /// <summary>Scrolls an accessible range into view.</summary>
    /// <param name="offset">The document insertion position.</param>
    internal void BringAutomationPositionIntoView(int offset)
    {
        if (GetShownTextView() is not { } view)
        {
            return;
        }

        view.BringIntoView(RichTextViewGeometry.GetCaret(view, offset));
    }

    /// <summary>Activates a hyperlink through the same navigation path as pointer input.</summary>
    /// <param name="uri">The navigation URI.</param>
    /// <param name="target">The target frame.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void InvokeAutomationHyperlink(string uri, string? target) =>
        OnDocumentHyperlinkActivated(this, new(uri, target));

    /// <inheritdoc/>
    protected override AutomationPeer OnCreateAutomationPeer() => new RichTextBoxAutomationPeer(this);
}
