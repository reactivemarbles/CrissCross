// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a person or group as a profile image, initials or a default icon, with an optional badge.</summary>
/// <seealso cref="Control" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Photo")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Initials")]
[TemplateVisualState(GroupName = "CommonStates", Name = "NoPhotoOrInitials")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Group")]
[TemplateVisualState(GroupName = "BadgeStates", Name = "NoBadge")]
[TemplateVisualState(GroupName = "BadgeStates", Name = "BadgeWithoutImageSource")]
[TemplateVisualState(GroupName = "BadgeStates", Name = "BadgeWithImageSource")]
public partial class PersonPicture : Control, IDisposable
{
    /// <summary>Divisor used to evaluate plural resource suffixes.</summary>
    private const int PluralFormDivisor = 10;

    /// <summary>Start of the second plural resource range.</summary>
    private const int BadgeItemPluralTwoStart = 3;

    /// <summary>Start of the third plural resource range.</summary>
    private const int BadgeItemPluralThreeStart = 2;

    /// <summary>End of the second plural resource range.</summary>
    private const int BadgeItemPluralTwoEnd = 4;

    /// <summary>Start of the fifth plural resource range.</summary>
    private const int BadgeItemPluralFiveStart = 5;

    /// <summary>End of the fifth plural resource range.</summary>
    private const int BadgeItemPluralFiveEnd = 10;

    /// <summary>Start of the sixth plural resource range.</summary>
    private const int BadgeItemPluralSixStart = 11;

    /// <summary>End of the sixth plural resource range.</summary>
    private const int BadgeItemPluralSixEnd = 19;

    /// <summary>Largest badge number displayed directly before using a capped label.</summary>
    private const int BadgeMaximumDisplayNumber = 99;

    /// <summary>Initials font size ratio relative to the picture width.</summary>
    private const double InitialsFontSizeRatio = 0.42;

    /// <summary>Badge ellipse size ratio relative to the picture size.</summary>
    private const double BadgeSizeRatio = 0.5;

    /// <summary>Badge text font size ratio relative to the badge ellipse height.</summary>
    private const double BadgeFontSizeRatio = 0.6;

    /// <summary>The visual state used when no badge is displayed.</summary>
    private const string NoBadgeVisualState = "NoBadge";

    /// <summary>Finds localized names for the picture and its badge.</summary>
    private static readonly ResourceAccessor ResourceAccessor = new(typeof(PersonPicture));

    /// <summary>The template element that displays the initials.</summary>
    private Microsoft.UI.Xaml.Controls.TextBlock? _m_initialsTextBlock;

    /// <summary>The template element that stands for one person.</summary>
    private FrameworkElement? _m_contactIcon;

    /// <summary>The template element that stands for a group.</summary>
    private FrameworkElement? _m_peopleIcon;

    /// <summary>The template element that displays the badge count.</summary>
    private Microsoft.UI.Xaml.Controls.TextBlock? _m_badgeNumberTextBlock;

    /// <summary>The template icon that displays a badge glyph.</summary>
    private Microsoft.UI.Xaml.Controls.FontIcon? _m_badgeGlyphIcon;

    /// <summary>The brush used to fill the badge with an image.</summary>
    private ImageBrush? _m_badgeImageBrush;

    /// <summary>The template ellipse used to draw the badge.</summary>
    private Ellipse? _m_badgingEllipse;

    /// <summary>The template ellipse behind the badge.</summary>
    private Ellipse? _m_badgingBackgroundEllipse;

    /// <summary>The initials derived from the display name, used when explicit initials are empty.</summary>
    private string? _m_displayNameInitials;

    /// <summary>Prevents event handlers from being detached twice.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="PersonPicture"/> class.</summary>
    public PersonPicture()
    {
        DefaultStyleKey = typeof(PersonPicture);
        TemplateSettings = new();
        SizeChanged += OnSizeChanged;
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Stops the picture from following size changes.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Gets the square size required after a size change.</summary>
    /// <param name="oldWidth">The width before the change.</param>
    /// <param name="oldHeight">The height before the change.</param>
    /// <param name="newWidth">The width after the change.</param>
    /// <param name="newHeight">The height after the change.</param>
    /// <returns>The changed side, the shorter side when both changed, or <see langword="null"/> when neither did.</returns>
    internal static double? GetSquareSize(double oldWidth, double oldHeight, double newWidth, double newHeight)
    {
        var widthChanged = !DoubleComparison.AreClose(newWidth, oldWidth);
        var heightChanged = !DoubleComparison.AreClose(newHeight, oldHeight);

        return (widthChanged, heightChanged) switch
        {
            (true, true) => Math.Min(newWidth, newHeight),
            (true, false) => newWidth,
            (false, true) => newHeight,
            _ => null,
        };
    }

    /// <summary>Gets the font size for a part of the picture. A font size below 1 is not valid.</summary>
    /// <param name="size">The size of the part.</param>
    /// <param name="ratio">The share of the size that the text takes.</param>
    /// <returns>The font size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double GetFontSize(double size, double ratio) => Math.Max(1D, size * ratio);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _m_initialsTextBlock = GetTemplateChild("InitialsTextBlock") as Microsoft.UI.Xaml.Controls.TextBlock;
        _m_contactIcon = GetTemplateChild("ContactIcon") as FrameworkElement;
        _m_peopleIcon = GetTemplateChild("PeopleIcon") as FrameworkElement;
        _m_badgeNumberTextBlock = GetTemplateChild("BadgeNumberTextBlock") as Microsoft.UI.Xaml.Controls.TextBlock;
        _m_badgeGlyphIcon = GetTemplateChild("BadgeGlyphIcon") as FontIcon;
        _m_badgingEllipse = GetTemplateChild("BadgingEllipse") as Ellipse;
        _m_badgingBackgroundEllipse = GetTemplateChild("BadgingBackgroundEllipse") as Ellipse;

        UpdatePartSizes(Math.Min(ActualWidth, ActualHeight));
        UpdateBadge();
        UpdateIfReady();
    }

    /// <summary>Returns class-specific automation peer.</summary>
    /// <returns>The automation peer.</returns>
    protected override AutomationPeer OnCreateAutomationPeer() => new PersonPictureAutomationPeer(this);

    /// <summary>Core dispose logic.</summary>
    /// <param name="disposing">True when called from Dispose.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        SizeChanged -= OnSizeChanged;
    }

    /// <summary>Chooses the localized count wording for a badge.</summary>
    /// <param name="numericValue">The badge count used to select a plural form.</param>
    /// <returns>The localized badge text for the numeric value.</returns>
    private static string? GetLocalizedPluralBadgeItemStringResource(int numericValue)
    {
        var valueMod10 = numericValue % PluralFormDivisor;
        var resourceName = numericValue switch
        {
            1 => ResourceAccessor.BadgeItemSingular,
            BadgeItemPluralThreeStart => ResourceAccessor.BadgeItemPlural7,
            >= BadgeItemPluralTwoStart and <= BadgeItemPluralTwoEnd => ResourceAccessor.BadgeItemPlural2,
            >= BadgeItemPluralFiveStart and <= BadgeItemPluralFiveEnd => ResourceAccessor.BadgeItemPlural5,
            >= BadgeItemPluralSixStart and <= BadgeItemPluralSixEnd => ResourceAccessor.BadgeItemPlural6,
            _ when valueMod10 == 1 => ResourceAccessor.BadgeItemPlural1,
            _ when valueMod10 is >= BadgeItemPluralThreeStart and <= BadgeItemPluralTwoEnd =>
                ResourceAccessor.BadgeItemPlural3,
            _ => ResourceAccessor.BadgeItemPlural4,
        };

        return ResourceAccessor.GetLocalizedStringResource(resourceName);
    }

    /// <summary>Makes an element square.</summary>
    /// <param name="element">The element, or <see langword="null"/> when the template does not have it.</param>
    /// <param name="size">The width and height.</param>
    private static void SetSquareSize(FrameworkElement? element, double size)
    {
        if (element is null)
        {
            return;
        }

        element.Width = size;
        element.Height = size;
    }

    /// <summary>Clears the number and the glyph of the badge.</summary>
    private void ClearBadgeText()
    {
        if (_m_badgeNumberTextBlock is not null)
        {
            _m_badgeNumberTextBlock.Text = string.Empty;
        }

        if (_m_badgeGlyphIcon is null)
        {
            return;
        }

        _m_badgeGlyphIcon.Glyph = string.Empty;
    }

    /// <summary>Chooses explicit initials before those derived from the display name.</summary>
    /// <returns>The non-empty initials, or null if neither source supplies them.</returns>
    private string? GetInitials() =>
        (Initials, _m_displayNameInitials) switch
        {
            ({ Length: > 0 } initials, _) => initials,
            (_, { Length: > 0 } displayNameInitials) => displayNameInitials,
            _ => null,
        };

    /// <summary>Reads the image to show for the person.</summary>
    /// <returns>The configured profile picture, or null if none is set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ImageSource? GetImageSource() => ProfilePicture;

    /// <summary>Updates Control elements, if available, with the latest values.</summary>
    private void UpdateIfReady()
    {
        var initials = GetInitials();
        var imageSrc = GetImageSource();

        var templateSettings = TemplateSettings;
        templateSettings.ActualInitials = initials;
        if (imageSrc is not null)
        {
            var imageBrush = templateSettings.ActualImageBrush;
            if (imageBrush is null)
            {
                imageBrush = new ImageBrush { Stretch = Stretch.UniformToFill };
                templateSettings.ActualImageBrush = imageBrush;
            }

            imageBrush.ImageSource = imageSrc;
        }
        else
        {
            templateSettings.ActualImageBrush = null;
        }

        // If the control is converted to 'Group-mode', we'll clear individual-specific information.
        // When IsGroup evaluates to false, we will restore state.
        if (IsGroup)
        {
            _ = VisualStateManager.GoToState(this, "Group", false);
        }
        else if (imageSrc is not null)
        {
            _ = VisualStateManager.GoToState(this, "Photo", false);
        }
        else if (!string.IsNullOrEmpty(initials))
        {
            _ = VisualStateManager.GoToState(this, nameof(Initials), false);
        }
        else
        {
            _ = VisualStateManager.GoToState(this, "NoPhotoOrInitials", false);
        }

        UpdateAutomationName();
    }

    /// <summary>Updates the state of the Badging element.</summary>
    private void UpdateBadge()
    {
        if (BadgeImageSource is not null)
        {
            UpdateBadgeImageSource();
        }
        else if (BadgeNumber != 0)
        {
            UpdateBadgeNumber();
        }
        else if (!string.IsNullOrEmpty(BadgeGlyph))
        {
            UpdateBadgeGlyph();
        }
        else
        { // No badge properties set, so clear the badge XAML
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            ClearBadgeText();
        }

        UpdateAutomationName();
    }

    /// <summary>Updates Badging Number text element.</summary>
    private void UpdateBadgeNumber()
    {
        if (_m_badgingEllipse is null || _m_badgeNumberTextBlock is null)
        {
            return;
        }

        ClearBadgeText();
        var badgeNumber = BadgeNumber;

        if (badgeNumber <= 0)
        {
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            return;
        }

        // should have badging number to show if we are here
        _ = VisualStateManager.GoToState(this, "BadgeWithoutImageSource", false);

        if (badgeNumber <= BadgeMaximumDisplayNumber)
        {
            _m_badgeNumberTextBlock.Text = badgeNumber.ToString(CultureInfo.CurrentCulture);
        }
        else
        {
            _m_badgeNumberTextBlock.Text = "99+";
        }
    }

    /// <summary>Updates Badging Glyph element.</summary>
    private void UpdateBadgeGlyph()
    {
        if (_m_badgingEllipse is null || _m_badgeGlyphIcon is null)
        {
            return;
        }

        ClearBadgeText();
        var badgeGlyph = BadgeGlyph;

        if (string.IsNullOrEmpty(badgeGlyph))
        {
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            return;
        }

        // should have badging Glyph to show if we are here
        _ = VisualStateManager.GoToState(this, "BadgeWithoutImageSource", false);

        _m_badgeGlyphIcon.Glyph = badgeGlyph;
    }

    /// <summary>Updates Badging Image element.</summary>
    private void UpdateBadgeImageSource()
    {
        if (_m_badgingEllipse is null)
        {
            return;
        }

        _m_badgeImageBrush ??= new() { Stretch = Stretch.UniformToFill };
        _m_badgeImageBrush.ImageSource = BadgeImageSource;
        _m_badgingEllipse.Fill = _m_badgeImageBrush;
        ClearBadgeText();
        _ = VisualStateManager.GoToState(this, "BadgeWithImageSource", false);
    }

    /// <summary>Sets the UI Automation name for the control based on contact name and badge state.</summary>
    private void UpdateAutomationName()
    {
        // The AutomationName for the control is in the format: PersonName, BadgeInformation.
        // PersonName is set based on the name / initial properties in the order below.
        // if none exist, it defaults to "Person"
        var contactName = IsGroup switch
        {
            true => ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.GroupName),
            _ when !string.IsNullOrEmpty(DisplayName) => DisplayName,
            _ when !string.IsNullOrEmpty(Initials) => Initials,
            _ => ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.PersonName),
        };

        // BadgeInformation portion of the AutomationName is set to 'n items' if there is a BadgeNumber,
        // or 'icon' for BadgeGlyph or BadgeImageSource. If BadgeText is specified, it will override
        // the string 'items' or 'icon'
        var automationName = BadgeNumber switch
        {
            > 0 when !string.IsNullOrEmpty(BadgeText) => string.Format(
                CultureInfo.CurrentCulture,
                ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.BadgeItemTextOverride)!,
                contactName,
                BadgeNumber,
                BadgeText),
            > 0 => string.Format(CultureInfo.CurrentCulture, GetLocalizedPluralBadgeItemStringResource(BadgeNumber)!, contactName, BadgeNumber),
            _ when (!string.IsNullOrEmpty(BadgeGlyph) || BadgeImageSource is not null)
                    && !string.IsNullOrEmpty(BadgeText) => string.Format(
                CultureInfo.CurrentCulture,
                ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.BadgeIconTextOverride)!,
                contactName,
                BadgeText),
            _ when !string.IsNullOrEmpty(BadgeGlyph) || BadgeImageSource is not null => string.Format(
                CultureInfo.CurrentCulture,
                ResourceAccessor.GetLocalizedStringResource(ResourceAccessor.BadgeIcon)!,
                contactName),
            _ => contactName,
        };

        AutomationProperties.SetName(this, automationName);
    }

    /// <summary>Refreshes the badge, initials, image or accessible name according to the property that changed.</summary>
    /// <param name="args">The property change data identifying which part to refresh.</param>
    private void PrivateOnPropertyChanged(DependencyPropertyChangedEventArgs args)
    {
        var property = args.Property;

        if (property == BadgeNumberProperty || property == BadgeGlyphProperty || property == BadgeImageSourceProperty)
        {
            UpdateBadge();
        }
        else if (property == BadgeTextProperty)
        {
            UpdateAutomationName();
        }
        else if (property == DisplayNameProperty)
        {
            OnDisplayNameChanged();
        }
        else if (property == ProfilePictureProperty || property == InitialsProperty || property == IsGroupProperty)
        {
            UpdateIfReady();
        }
    }

    /// <summary>Derives new initials from the display name and refreshes the picture.</summary>
    private void OnDisplayNameChanged()
    {
        _m_displayNameInitials = InitialsGeneratorExtensions.InitialsFromDisplayName(DisplayName);

        UpdateIfReady();
    }

    /// <summary>Keeps the picture square and adjusts the size of its initials and badge.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    private void OnSizeChanged(object sender, SizeChangedEventArgs args)
    {
        var squareSize = GetSquareSize(args.PreviousSize.Width, args.PreviousSize.Height, args.NewSize.Width, args.NewSize.Height);
        if (squareSize is null)
        {
            return;
        }

        Height = squareSize.Value;
        Width = squareSize.Value;

        UpdatePartSizes(squareSize.Value);
    }

    /// <summary>Sizes the initials, the placeholder icons and the badge for the picture.</summary>
    /// <param name="size">The width and height of the picture.</param>
    private void UpdatePartSizes(double size)
    {
        var fontSize = GetFontSize(size, InitialsFontSizeRatio);
        if (_m_initialsTextBlock is not null)
        {
            _m_initialsTextBlock.FontSize = fontSize;
        }

        SetSquareSize(_m_contactIcon, fontSize);
        SetSquareSize(_m_peopleIcon, fontSize);

        var badgeSize = size * BadgeSizeRatio;
        SetSquareSize(_m_badgingEllipse, badgeSize);
        SetSquareSize(_m_badgingBackgroundEllipse, badgeSize);
        var badgeFontSize = GetFontSize(badgeSize, BadgeFontSizeRatio);
        if (_m_badgeNumberTextBlock is not null)
        {
            _m_badgeNumberTextBlock.FontSize = badgeFontSize;
        }

        if (_m_badgeGlyphIcon is null)
        {
            return;
        }

        _m_badgeGlyphIcon.FontSize = badgeFontSize;
    }
}
