// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Handles the row of buttons in the template of a dialog.</summary>
internal sealed class DialogButtons
{
    /// <summary>The name of the primary button in the template.</summary>
    internal const string PrimaryPart = "PART_PrimaryButton";

    /// <summary>The name of the secondary button in the template.</summary>
    internal const string SecondaryPart = "PART_SecondaryButton";

    /// <summary>The name of the close button in the template.</summary>
    internal const string ClosePart = "PART_CloseButton";

    /// <summary>The space between two buttons.</summary>
    private const double Spacing = 8;

    /// <summary>Finds a part of the template.</summary>
    private readonly Func<string, DependencyObject?> _findPart;

    /// <summary>Handles a click.</summary>
    private readonly Action<ContentDialogButton> _clicked;

    /// <summary>The primary button.</summary>
    private readonly Button? _primary;

    /// <summary>The secondary button.</summary>
    private readonly Button? _secondary;

    /// <summary>The close button.</summary>
    private readonly Button? _close;

    /// <summary>Initializes a new instance of the <see cref="DialogButtons"/> class.</summary>
    /// <param name="findPart">Finds a part of the template by its name.</param>
    /// <param name="clicked">Handles a click on one of the buttons.</param>
    internal DialogButtons(Func<string, DependencyObject?> findPart, Action<ContentDialogButton> clicked)
    {
        _findPart = findPart;
        _clicked = clicked;
        _primary = findPart(PrimaryPart) as Button;
        _secondary = findPart(SecondaryPart) as Button;
        _close = findPart(ClosePart) as Button;
    }

    /// <summary>Gets the widths of the spaces between the buttons.</summary>
    /// <param name="hasPrimary">Whether the primary button is shown.</param>
    /// <param name="hasSecondary">Whether the secondary button is shown.</param>
    /// <returns>The space after the primary button and the space after the secondary button.</returns>
    internal static (double AfterPrimary, double AfterSecondary) GetSpacing(bool hasPrimary, bool hasSecondary) =>
        (hasPrimary && hasSecondary ? Spacing : 0, hasPrimary || hasSecondary ? Spacing : 0);

    /// <summary>Checks whether a dialog shows a button.</summary>
    /// <param name="isEnabled">Whether the button is turned on.</param>
    /// <param name="text">The label of the button.</param>
    /// <returns><see langword="true"/> if the button is turned on and has a label.</returns>
    internal static bool IsShown(bool isEnabled, string? text) => isEnabled && !string.IsNullOrEmpty(text);

    /// <summary>Starts listening for clicks.</summary>
    internal void Attach()
    {
        _primary?.Click += OnClick;
        _secondary?.Click += OnClick;
        _close?.Click += OnClick;
    }

    /// <summary>Stops listening for clicks.</summary>
    internal void Detach()
    {
        _primary?.Click -= OnClick;
        _secondary?.Click -= OnClick;
        _close?.Click -= OnClick;
    }

    /// <summary>Shows the buttons and gives the visible ones equal widths.</summary>
    /// <param name="hasPrimary">Whether to show the primary button.</param>
    /// <param name="hasSecondary">Whether to show the secondary button.</param>
    internal void Update(bool hasPrimary, bool hasSecondary)
    {
        var (afterPrimary, afterSecondary) = GetSpacing(hasPrimary, hasSecondary);
        SetWidth("PrimaryColumn", GetWidth(hasPrimary));
        SetWidth("FirstSpacer", new(afterPrimary));
        SetWidth("SecondaryColumn", GetWidth(hasSecondary));
        SetWidth("SecondSpacer", new(afterSecondary));
        SetVisible(_primary, hasPrimary);
        SetVisible(_secondary, hasSecondary);
    }

    /// <summary>Gets the width of a button's column.</summary>
    /// <param name="isVisible">Whether the button is shown.</param>
    /// <returns>A share of the row, or no width.</returns>
    private static GridLength GetWidth(bool isVisible) => isVisible ? new(1, GridUnitType.Star) : new(0);

    /// <summary>Shows or hides a button.</summary>
    /// <param name="button">The button, if the template has it.</param>
    /// <param name="isVisible">Whether to show the button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetVisible(Button? button, bool isVisible) =>
        button?.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>Sets the width of a column.</summary>
    /// <param name="name">The name of the column.</param>
    /// <param name="width">The width.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetWidth(string name, GridLength width) => (_findPart(name) as ColumnDefinition)?.Width = width;

    /// <summary>Reports the clicked button.</summary>
    /// <param name="sender">The clicked button.</param>
    /// <param name="e">The event data.</param>
    private void OnClick(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, _primary))
        {
            _clicked(ContentDialogButton.Primary);
            return;
        }

        _clicked(ReferenceEquals(sender, _secondary) ? ContentDialogButton.Secondary : ContentDialogButton.Close);
    }
}
