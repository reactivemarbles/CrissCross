// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A simple card that shows content with an optional <see cref="Header"/> and <see cref="Footer"/>.</summary>
[System.Diagnostics.DebuggerDisplay("Card: {Footer}")]
public class Card : global::Avalonia.Controls.ContentControl
{
    /// <summary>Identifies the <see cref="Footer"/> styled property.</summary>
    public static readonly StyledProperty<object?> FooterProperty = AvaloniaProperty.Register<Card, object?>(
        nameof(Footer));

    /// <summary>Identifies the <see cref="HasFooter"/> styled property. The default value is <see langword="false"/>.</summary>
    public static readonly StyledProperty<bool> HasFooterProperty = AvaloniaProperty.Register<Card, bool>(
        nameof(HasFooter),
        false);

    /// <summary>Identifies the <see cref="Header"/> styled property.</summary>
    public static readonly StyledProperty<object?> HeaderProperty = AvaloniaProperty.Register<Card, object?>(
        nameof(Header));

    /// <summary>Identifies the <see cref="HasHeader"/> styled property. The default value is <see langword="false"/>.</summary>
    public static readonly StyledProperty<bool> HasHeaderProperty = AvaloniaProperty.Register<Card, bool>(
        nameof(HasHeader),
        false);

    /// <summary>Initializes static members of the <see cref="Card"/> class. It keeps the header and footer flags up to date.</summary>
    static Card()
    {
        _ = FooterProperty.Changed.AddClassHandler<Card>(static (x, e) => x.SetValue(HasFooterProperty, x.Footer is not null));
        _ = HeaderProperty.Changed.AddClassHandler<Card>(static (x, e) => x.SetValue(HasHeaderProperty, x.Header is not null));
    }

    /// <summary>Gets or sets additional content displayed at the bottom, or <see langword="null"/> for no footer.</summary>
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>Gets a value indicating whether the card has a footer, which means <see cref="Footer"/> is not null.</summary>
    public bool HasFooter
    {
        get => GetValue(HasFooterProperty);
        private set => SetValue(HasFooterProperty, value);
    }

    /// <summary>Gets or sets additional content displayed at the top, or <see langword="null"/> for no header.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets a value indicating whether the card has a header, which means <see cref="Header"/> is not null.</summary>
    public bool HasHeader
    {
        get => GetValue(HasHeaderProperty);
        private set => SetValue(HasHeaderProperty, value);
    }
}
