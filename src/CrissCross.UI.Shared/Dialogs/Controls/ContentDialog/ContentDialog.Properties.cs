// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
#else
using System.Windows.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a dialog inside a content presenter.</summary>
public partial class ContentDialog
{
    /// <summary>Gets or sets the content shown in the dialog header.</summary>
    /// <value>The title content, or null to leave it unset.</value>
    public object Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the template that renders the title content.</summary>
    /// <value>The title template, or null to use the platform's normal content presentation.</value>
    public DataTemplate TitleTemplate
    {
        get => (DataTemplate)GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>Gets or sets the width limit used when laying out the dialog.</summary>
    /// <value>The limit in device-independent units, or positive infinity for no limit.</value>
    public double DialogMaxWidth
    {
        get => (double)GetValue(DialogMaxWidthProperty);
        set => SetValue(DialogMaxWidthProperty, value);
    }

    /// <summary>Gets or sets the height limit used when laying out the dialog.</summary>
    /// <value>The limit in device-independent units, or positive infinity for no limit.</value>
    public double DialogMaxHeight
    {
        get => (double)GetValue(DialogMaxHeightProperty);
        set => SetValue(DialogMaxHeightProperty, value);
    }

    /// <summary>Gets or sets the space around the dialog.</summary>
    /// <value>The margin on each side in device-independent units.</value>
    public Thickness DialogMargin
    {
        get => (Thickness)GetValue(DialogMarginProperty);
        set => SetValue(DialogMarginProperty, value);
    }

    /// <summary>Gets or sets the text to display on the primary button.</summary>
    /// <value>The label. An empty string hides the button in the default template.</value>
    public string PrimaryButtonText
    {
        get => (string)GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the secondary button.</summary>
    /// <value>The label. An empty string hides the button in the default template.</value>
    public string SecondaryButtonText
    {
        get => (string)GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the close button.</summary>
    /// <value>The label. The default is <c>Close</c>.</value>
    public string CloseButtonText
    {
        get => (string)GetValue(CloseButtonTextProperty);
        set => SetValue(CloseButtonTextProperty, value);
    }

    /// <summary>Gets or sets the icon on the primary button, or null for no icon.</summary>
    public IconElement? PrimaryButtonIcon
    {
        get => (IconElement)GetValue(PrimaryButtonIconProperty);
        set => SetValue(PrimaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon on the secondary button, or null for no icon.</summary>
    public IconElement? SecondaryButtonIcon
    {
        get => (IconElement)GetValue(SecondaryButtonIconProperty);
        set => SetValue(SecondaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon on the close button, or null for no icon.</summary>
    public IconElement? CloseButtonIcon
    {
        get => (IconElement)GetValue(CloseButtonIconProperty);
        set => SetValue(CloseButtonIconProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the primary button.</summary>
    /// <value>True to enable the button. The default is true.</value>
    public bool IsPrimaryButtonEnabled
    {
        get => (bool)GetValue(IsPrimaryButtonEnabledProperty);
        set => SetValue(IsPrimaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the secondary button.</summary>
    /// <value>True to enable the button. The default is true.</value>
    public bool IsSecondaryButtonEnabled
    {
        get => (bool)GetValue(IsSecondaryButtonEnabledProperty);
        set => SetValue(IsSecondaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the primary button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Primary"/>.</value>
    public ControlAppearance PrimaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(PrimaryButtonAppearanceProperty);
        set => SetValue(PrimaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the secondary button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Secondary"/>.</value>
    public ControlAppearance SecondaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(SecondaryButtonAppearanceProperty);
        set => SetValue(SecondaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the close button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Secondary"/>.</value>
    public ControlAppearance CloseButtonAppearance
    {
        get => (ControlAppearance)GetValue(CloseButtonAppearanceProperty);
        set => SetValue(CloseButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets which button acts as the default action when the user presses Enter.</summary>
    /// <value>The default action. It starts as <see cref="ContentDialogButton.Primary"/>.</value>
    public ContentDialogButton DefaultButton
    {
        get => (ContentDialogButton)GetValue(DefaultButtonProperty);
        set => SetValue(DefaultButtonProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to display the dialog footer and its buttons.</summary>
    /// <value>True to show the footer. The default is true.</value>
    public bool IsFooterVisible
    {
        get => (bool)GetValue(IsFooterVisibleProperty);
        set => SetValue(IsFooterVisibleProperty, value);
    }

    /// <summary>Gets the command the template uses to report which dialog button the user activates.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets the presenter where the dialog appears.</summary>
    /// <value>The host for the dialog, or null when no presenter has been assigned.</value>
    public ContentPresenter? ContentPresenter { get; set; }

    /// <summary>Gets or sets the completion source for the current show operation.</summary>
    protected TaskCompletionSource<ContentDialogResult>? Tcs { get; set; }
}
