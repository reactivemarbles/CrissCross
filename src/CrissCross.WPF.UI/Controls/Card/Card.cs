// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays content between an optional header and footer.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(Card), "Card.bmp")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class Card : System.Windows.Controls.ContentControl
{
    /// <summary>Property for <see cref="Footer"/>.</summary>
    public static readonly DependencyProperty FooterProperty = DependencyProperty.Register(
        nameof(Footer),
        typeof(object),
        typeof(Card),
        new(null, FooterChangedCallback));

    /// <summary>Property for <see cref="HasFooter"/>.</summary>
    public static readonly DependencyProperty HasFooterProperty = DependencyProperty.Register(
        nameof(HasFooter),
        typeof(bool),
        typeof(Card),
        new(false));

    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(Card),
        new(null, HeaderChangedCallback));

    /// <summary>Property for <see cref="HasHeader"/>.</summary>
    public static readonly DependencyProperty HasHeaderProperty = DependencyProperty.Register(
        nameof(HasHeader),
        typeof(bool),
        typeof(Card),
        new(false));

    /// <summary>Gets or sets the content displayed below the main content. The default is no footer.</summary>
    public object Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>Gets a value indicating whether the footer content is not null.</summary>
    public bool HasFooter
    {
        get => (bool)GetValue(HasFooterProperty);
        internal set => SetValue(HasFooterProperty, value);
    }

    /// <summary>Gets or sets the content displayed above the main content. The default is no header.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets a value indicating whether the header content is not null.</summary>
    public bool HasHeader
    {
        get => (bool)GetValue(HasHeaderProperty);
        internal set => SetValue(HasHeaderProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Updates whether the card has a footer after the footer content changes.</summary>
    /// <param name="d">The card whose footer changed.</param>
    /// <param name="e">The property change. The callback reads the footer from the card.</param>
    private static void FooterChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not Card control)
        {
            return;
        }

        control.SetValue(HasFooterProperty, control.Footer is not null);
    }

    /// <summary>Updates whether the card has a header after the header content changes.</summary>
    /// <param name="d">The card whose header changed.</param>
    /// <param name="e">The property change. The callback reads the header from the card.</param>
    private static void HeaderChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        if (d is not Card c)
        {
            return;
        }

        c.SetValue(HasHeaderProperty, c.Header is not null);
    }
}
