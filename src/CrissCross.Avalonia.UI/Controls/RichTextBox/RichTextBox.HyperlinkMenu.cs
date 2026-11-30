// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides hyperlink context menu input.</summary>
public partial class RichTextBox
{
    /// <summary>The address entry width.</summary>
    private const double HyperlinkAddressWidth = 260;

    /// <summary>The context menu address input.</summary>
    private global::Avalonia.Controls.TextBox? _hyperlinkAddress;

    /// <summary>The context menu validation message.</summary>
    private global::Avalonia.Controls.TextBlock? _hyperlinkStatus;

    /// <summary>Gets the hyperlink containing the selection start.</summary>
    private TextSegment? SelectedHyperlink => FindHyperlink(Document.Segments, Math.Min(SelectionStart, SelectionEnd));

    /// <summary>Creates an editable hyperlink address submenu.</summary>
    /// <returns>The hyperlink editing menu.</returns>
    private MenuItem CreateHyperlinkEditMenu()
    {
        _hyperlinkAddress = new() { Width = HyperlinkAddressWidth, PlaceholderText = "Hyperlink address" };
        _hyperlinkStatus = new();
        return new()
        {
            Header = "Edit Hyperlink",
            ItemsSource = new object[]
            {
                new MenuItem { Header = _hyperlinkAddress, StaysOpenOnClick = true },
                new MenuItem
                {
                    Header = "Apply",
                    StaysOpenOnClick = true,
                    Command = new RichTextCommand(_ => ApplyHyperlinkAddress(), _ => !IsReadOnlyInternal && IsFormattingEnabled && SelectedHyperlink is not null),
                },
                new MenuItem { Header = _hyperlinkStatus, StaysOpenOnClick = true, IsEnabled = false },
            },
        };
    }

    /// <summary>Validates a new address without closing the menu on an error.</summary>
    private void ApplyHyperlinkAddress()
    {
        if (!Uri.TryCreate(_hyperlinkAddress?.Text, UriKind.Absolute, out var address) || !IsSupportedHyperlink(address))
        {
            _hyperlinkStatus!.Text = "Enter an absolute HTTP, HTTPS, or mail address.";
            return;
        }

        EditHyperlink(address);
        _hyperlinkStatus!.Text = string.Empty;
        _contextMenu?.Close();
    }

    /// <summary>Opens the hyperlink at the current selection.</summary>
    /// <exception cref="InvalidOperationException">Thrown when <c>SelectedHyperlink is not { HyperlinkNavigationUri: { } uri } hyperlink</c>.</exception>
    private void OpenSelectedHyperlink()
    {
        if (SelectedHyperlink is not { HyperlinkNavigationUri: { } uri } hyperlink)
        {
            throw new InvalidOperationException("There is no hyperlink at the selection start.");
        }

        OnDocumentHyperlinkActivated(this, new(uri, hyperlink.HyperlinkTarget));
    }

    /// <summary>Refreshes the address displayed by the context menu.</summary>
    private void UpdateHyperlinkMenu()
    {
        _hyperlinkAddress?.SetCurrentValue(global::Avalonia.Controls.TextBox.TextProperty, SelectedHyperlink?.HyperlinkNavigationUri);
        _hyperlinkStatus?.SetCurrentValue(global::Avalonia.Controls.TextBlock.TextProperty, string.Empty);
    }
}
