// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Shapes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a person or group as a profile image, initials or a default icon, with an optional badge.</summary>
/// <seealso cref="Control" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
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
    private TextBlock? _m_initialsTextBlock;

    /// <summary>The template element that displays the badge count.</summary>
    private TextBlock? _m_badgeNumberTextBlock;

    /// <summary>The template icon that displays a badge glyph.</summary>
    private FontIcon? _m_badgeGlyphIcon;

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
        TemplateSettings = new();

        Unloaded += OnUnloaded;
        SizeChanged += OnSizeChanged;
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Disposes resources.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>When template applied.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _m_initialsTextBlock = GetTemplateChild("InitialsTextBlock") as TextBlock;
        _m_badgeNumberTextBlock = GetTemplateChild("BadgeNumberTextBlock") as TextBlock;
        _m_badgeGlyphIcon = GetTemplateChild("BadgeGlyphIcon") as FontIcon;
        _m_badgingEllipse = GetTemplateChild("BadgingEllipse") as Ellipse;
        _m_badgingBackgroundEllipse = GetTemplateChild("BadgingBackgroundEllipse") as Ellipse;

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

        Unloaded -= OnUnloaded;
        SizeChanged -= OnSizeChanged;
    }

    /// <summary>Gets the square size required after a size change.</summary>
    /// <param name="args">The size changed event arguments.</param>
    /// <returns>The square size, or <see langword="null"/> when neither dimension changed.</returns>
    private static double? GetSquareSize(SizeChangedEventArgs args)
    {
        var widthChanged = !DoubleComparison.AreClose(args.NewSize.Width, args.PreviousSize.Width);
        var heightChanged = !DoubleComparison.AreClose(args.NewSize.Height, args.PreviousSize.Height);

        return (widthChanged, heightChanged) switch
        {
            (true, true) => Math.Min(args.NewSize.Width, args.NewSize.Height),
            (true, false) => args.NewSize.Width,
            (false, true) => args.NewSize.Height,
            _ => null,
        };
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

            var badgeNumberTextBlock = _m_badgeNumberTextBlock;
            if (badgeNumberTextBlock is not null)
            {
                badgeNumberTextBlock.Text = string.Empty;
            }

            var badgeGlyphIcon = _m_badgeGlyphIcon;
            if (badgeGlyphIcon is not null)
            {
                badgeGlyphIcon.Glyph = string.Empty;
            }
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

        var badgeNumber = BadgeNumber;

        if (badgeNumber <= 0)
        {
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            _m_badgeNumberTextBlock.Text = string.Empty;
            return;
        }

        // should have badging number to show if we are here
        _ = VisualStateManager.GoToState(this, "BadgeWithoutImageSource", false);

        if (badgeNumber <= BadgeMaximumDisplayNumber)
        {
            _m_badgeNumberTextBlock.Text = badgeNumber.ToString();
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

        var badgeGlyph = BadgeGlyph;

        if (string.IsNullOrEmpty(badgeGlyph))
        {
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
            _m_badgeGlyphIcon.Glyph = string.Empty;
            return;
        }

        // should have badging Glyph to show if we are here
        _ = VisualStateManager.GoToState(this, "BadgeWithoutImageSource", false);

        _m_badgeGlyphIcon.Glyph = badgeGlyph;
    }

    /// <summary>Updates Badging Image element.</summary>
    private void UpdateBadgeImageSource()
    {
        _m_badgeImageBrush ??= GetTemplateChild("BadgeImageBrush") as ImageBrush;

        if (_m_badgingEllipse is null || _m_badgeImageBrush is null)
        {
            return;
        }

        _m_badgeImageBrush.ImageSource = BadgeImageSource;

        if (BadgeImageSource is not null)
        {
            _ = VisualStateManager.GoToState(this, "BadgeWithImageSource", false);
        }
        else
        {
            _ = VisualStateManager.GoToState(this, NoBadgeVisualState, false);
        }
    }

    /// <summary>Keeps the picture square and adjusts the size of its initials and badge.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    private void OnSizeChanged(object sender, SizeChangedEventArgs args)
    {
        var squareSize = GetSquareSize(args);
        if (squareSize is null)
        {
            return;
        }

        Height = squareSize.Value;
        Width = squareSize.Value;

        // Calculate the FontSize of the control's text. Design guidelines have specified the
        // font size to be 42% of the container. Since it's circular, 42% of either Width or Height.
        // Note that we cap it to a minimum of 1, since a font size of less than 1 is an invalid value
        // that will result in a failure.
        var fontSize = Math.Max(1.0, Width * InitialsFontSizeRatio);

        var initialsTextBlock = _m_initialsTextBlock;
        if (initialsTextBlock is not null)
        {
            initialsTextBlock.FontSize = fontSize;
        }

        UpdateBadgeSize(args.NewSize);
    }

    /// <summary>Updates the badge visual size for the control size.</summary>
    /// <param name="newControlSize">The new control size.</param>
    private void UpdateBadgeSize(Size newControlSize)
    {
        if (
            _m_badgingEllipse is null
            || _m_badgingBackgroundEllipse is null
            || _m_badgeNumberTextBlock is null
            || _m_badgeGlyphIcon is null)
        {
            return;
        }

        // Maintain badging circle and font size by enforcing the new size on both Width and Height.
        // Design guidelines have specified the font size to be 60% of the badging plate, and we want to keep
        // badging plate to be about 50% of the control so that don't block the initial/profile picture.
        var newSize = Math.Min(newControlSize.Width, newControlSize.Height);
        _m_badgingEllipse.Height = newSize * BadgeSizeRatio;
        _m_badgingEllipse.Width = newSize * BadgeSizeRatio;
        _m_badgingBackgroundEllipse.Height = newSize * BadgeSizeRatio;
        _m_badgingBackgroundEllipse.Width = newSize * BadgeSizeRatio;
        _m_badgeNumberTextBlock.FontSize = Math.Max(1.0, _m_badgingEllipse.Height * BadgeFontSizeRatio);
        _m_badgeGlyphIcon.FontSize = Math.Max(1.0, _m_badgingEllipse.Height * BadgeFontSizeRatio);
    }

    /// <summary>Disposes the picture when it leaves the visual tree.</summary>
    /// <param name="sender">The picture that unloaded.</param>
    /// <param name="e">The routed unload event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded(object sender, RoutedEventArgs e) => Dispose();
}
