// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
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
        _m_badgeGlyphIcon = GetTemplateChild("BadgeGlyphIcon") as Microsoft.UI.Xaml.Controls.FontIcon;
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
