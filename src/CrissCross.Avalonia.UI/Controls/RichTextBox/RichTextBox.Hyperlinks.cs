// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides hyperlink navigation and editing.</summary>
public partial class RichTextBox
{
    /// <summary>The maximum pointer movement allowed for hyperlink activation.</summary>
    private const double HyperlinkClickTolerance = 4;

    /// <summary>The hyperlink pressed before an editing surface captures the pointer.</summary>
    private TextSegment? _pressedHyperlink;

    /// <summary>The original pointer position.</summary>
    private Point _hyperlinkPressPoint;

    /// <summary>Occurs when a hyperlink cannot be opened by the platform.</summary>
    public event EventHandler<RichTextHyperlinkNavigationFailedEventArgs>? HyperlinkNavigationFailed;

    /// <summary>Changes the address of the hyperlink at the selection start, preserving its label and formatting.</summary>
    /// <param name="address">An absolute HTTP, HTTPS, or mail address.</param>
    /// <exception cref="ArgumentException">Thrown when <c>!IsSupportedHyperlink(address)</c>.</exception>
    public void EditHyperlink(Uri address)
    {
        ArgumentExceptionHelper.ThrowIfNull(address);
        if (!IsSupportedHyperlink(address))
        {
            throw new ArgumentException("An absolute HTTP, HTTPS, or mail address is required.", nameof(address));
        }

        TransformSelectedHyperlink(link => link.SetAttribute("href", address.AbsoluteUri));
    }

    /// <summary>Removes the hyperlink at the selection start while preserving its label and formatting.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RemoveHyperlink() => TransformSelectedHyperlink(static link =>
    {
        var parent = link.Parent ?? throw new InvalidOperationException("The hyperlink has no parent.");
        while (link.FirstChild is { } child)
        {
            _ = parent.InsertBefore(child, link);
        }

        link.Remove();
    });

    /// <summary>Opens a validated hyperlink using the platform launcher.</summary>
    /// <param name="address">The validated navigation address.</param>
    /// <returns>Whether the platform opened the address.</returns>
    protected virtual Task<bool> LaunchHyperlinkAsync(Uri address) =>
        TopLevel.GetTopLevel(this)?.Launcher.LaunchUriAsync(address) ?? Task.FromResult(false);

    /// <summary>Checks the supported external navigation schemes.</summary>
    /// <param name="address">The address to check.</param>
    /// <returns>Whether external navigation is supported.</returns>
    private static bool IsSupportedHyperlink(Uri address) => address.IsAbsoluteUri
        && (address.Scheme == Uri.UriSchemeHttp || address.Scheme == Uri.UriSchemeHttps || address.Scheme == Uri.UriSchemeMailto);

    /// <summary>Finds hyperlink metadata, including links inside nested table cells.</summary>
    /// <param name="segments">The document segments.</param>
    /// <param name="offset">The position relative to the segments.</param>
    /// <returns>The hyperlink at the position, or null.</returns>
    private static TextSegment? FindHyperlink(IReadOnlyList<TextSegment> segments, int offset)
    {
        foreach (var segment in segments)
        {
            if (offset < segment.StartIndex || offset >= segment.EndIndex)
            {
                continue;
            }

            if (segment.HyperlinkNavigationUri is not null)
            {
                return segment;
            }

            if (segment.Table is not { } table)
            {
                continue;
            }

            foreach (var cell in table.Cells)
            {
                if (FindHyperlink(cell.Segments, offset - segment.StartIndex - cell.StartIndex) is { } hyperlink)
                {
                    return hyperlink;
                }
            }
        }

        return null;
    }

    /// <summary>Registers tunneling input before composed editors consume pointer events.</summary>
    private void InitializeHyperlinkInput()
    {
        AddHandler(PointerPressedEvent, OnHyperlinkPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerReleasedEvent, OnHyperlinkPointerReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    /// <summary>Records a navigation gesture without interfering with ordinary text selection.</summary>
    /// <param name="sender">The input source.</param>
    /// <param name="e">The pointer event.</param>
    private void OnHyperlinkPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _pressedHyperlink = null;
        if (!IsDocumentEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed
            || (!IsReadOnlyInternal && (e.KeyModifiers & KeyModifiers.Control) == 0))
        {
            return;
        }

        _hyperlinkPressPoint = e.GetPosition(this);
        if (!TryGetRenderedDocumentOffsetFromPoint(_hyperlinkPressPoint, out var offset))
        {
            return;
        }

        _pressedHyperlink = FindHyperlink(Document.Segments, offset);
    }

    /// <summary>Activates a click, but not a drag, even when the editing surface owns the pointer.</summary>
    /// <param name="sender">The input source.</param>
    /// <param name="e">The pointer event.</param>
    private void OnHyperlinkPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        var hyperlink = _pressedHyperlink;
        _pressedHyperlink = null;
        var point = e.GetPosition(this);
        if (hyperlink is null || e.InitialPressMouseButton != MouseButton.Left || !IsDocumentEnabled)
        {
            return;
        }

        e.Handled = true;
        if (Math.Abs(point.X - _hyperlinkPressPoint.X) > HyperlinkClickTolerance
            || Math.Abs(point.Y - _hyperlinkPressPoint.Y) > HyperlinkClickTolerance)
        {
            return;
        }

        OnDocumentHyperlinkActivated(this, new(hyperlink.HyperlinkNavigationUri!, hyperlink.HyperlinkTarget));
    }

    /// <summary>Notifies hosts before launching, and reports unsupported or unavailable navigation explicitly.</summary>
    /// <param name="sender">The activation source.</param>
    /// <param name="e">The hyperlink target.</param>
    private async void OnDocumentHyperlinkActivated(object? sender, RichTextHyperlinkEventArgs e)
    {
        if (!IsDocumentEnabled && sender is FormattedTextPresenter or PagedDocumentPresenter)
        {
            return;
        }

        HyperlinkActivated?.Invoke(this, e);
        if (e.Handled)
        {
            return;
        }

        if (!Uri.TryCreate(e.NavigationUri, UriKind.Absolute, out var address) || !IsSupportedHyperlink(address))
        {
            ReportHyperlinkFailure(e.NavigationUri, "An absolute HTTP, HTTPS, or mail address is required.");
            return;
        }

        try
        {
            if (!await LaunchHyperlinkAsync(address).ConfigureAwait(true))
            {
                ReportHyperlinkFailure(e.NavigationUri, "The platform could not open this hyperlink.");
            }
        }
        catch (Win32Exception exception)
        {
            ReportHyperlinkFailure(e.NavigationUri, exception.Message);
        }
        catch (NotSupportedException exception)
        {
            ReportHyperlinkFailure(e.NavigationUri, exception.Message);
        }
    }

    /// <summary>Exposes navigation failures through a tooltip and an observable host event.</summary>
    /// <param name="uri">The requested address.</param>
    /// <param name="message">The failure explanation.</param>
    private void ReportHyperlinkFailure(string uri, string message)
    {
        global::Avalonia.Controls.ToolTip.SetTip(this, message);
        HyperlinkNavigationFailed?.Invoke(this, new(uri, message));
    }

    /// <summary>Changes one complete anchor without replacing its nested content.</summary>
    /// <param name="transform">The anchor transformation.</param>
    /// <exception cref="InvalidOperationException">Thrown when <c>FindHyperlink(Document.Segments, start) is null</c>.</exception>
    private void TransformSelectedHyperlink(Action<IElement> transform)
    {
        if (IsReadOnlyInternal || !IsFormattingEnabled)
        {
            return;
        }

        var start = Math.Min(SelectionStart, SelectionEnd);
        var source = Document.Text;
        var sourceOffset = HtmlTextProjection.Create(source).GetSourceInsertionOffset(start);
        if (FindHyperlink(Document.Segments, start) is null)
        {
            throw new InvalidOperationException("There is no hyperlink at the selection start.");
        }

        var parser = new HtmlParser(new HtmlParserOptions { IsKeepingSourceReferences = true });
        var document = parser.ParseDocument(source);
        IElement? selectedLink = null;
        var selectedOpening = -1;
        foreach (var link in document.QuerySelectorAll("a[href]"))
        {
            if (link.SourceReference is not { } reference || reference.Position.Index > sourceOffset || reference.Position.Index <= selectedOpening)
            {
                continue;
            }

            selectedLink = link;
            selectedOpening = reference.Position.Index;
        }

        if (selectedLink is null)
        {
            throw new InvalidOperationException("There is no hyperlink at the selection start.");
        }

        var before = CaptureHistory();
        transform(selectedLink);
        var markup = document.Head is { ChildElementCount: > 0 } ? document.DocumentElement.OuterHtml : document.Body!.InnerHtml;
        SetHtmlCore(markup, resetUndo: false);
        SetSelectionIndexes(before.SelectionStart, before.SelectionEnd, before.CaretIndex);
        ApplySelectionToTextBox();
        SynchronizeSelectionFromIndexes(raiseEvent: true);
        CommitHistory(before);
        RaiseEvent(new TextChangedEventArgs(TextChangedEvent));
    }
}
