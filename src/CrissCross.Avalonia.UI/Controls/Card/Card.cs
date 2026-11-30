// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Simple Card with content and <see cref="Footer"/>.</summary>
[System.Diagnostics.DebuggerDisplay("Card: {Footer}")]
public class Card : global::Avalonia.Controls.ContentControl
{
    /// <summary>Property for <see cref="Footer"/>.</summary>
    public static readonly StyledProperty<object?> FooterProperty = AvaloniaProperty.Register<Card, object?>(
        nameof(Footer));

    /// <summary>Property for <see cref="HasFooter"/>.</summary>
    public static readonly StyledProperty<bool> HasFooterProperty = AvaloniaProperty.Register<Card, bool>(
        nameof(HasFooter),
        false);

    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly StyledProperty<object?> HeaderProperty = AvaloniaProperty.Register<Card, object?>(
        nameof(Header));

    /// <summary>Property for <see cref="HasHeader"/>.</summary>
    public static readonly StyledProperty<bool> HasHeaderProperty = AvaloniaProperty.Register<Card, bool>(
        nameof(HasHeader),
        false);

    /// <summary>Provides the Card member.</summary>
    static Card()
    {
        _ = FooterProperty.Changed.AddClassHandler<Card>(static (x, e) => x.SetValue(HasFooterProperty, x.Footer is not null));
        _ = HeaderProperty.Changed.AddClassHandler<Card>(static (x, e) => x.SetValue(HasHeaderProperty, x.Header is not null));
    }

    /// <summary>Gets or sets additional content displayed at the bottom.</summary>
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>Gets whether the Card has a Footer.</summary>
    public bool HasFooter
    {
        get => GetValue(HasFooterProperty);
        private set => SetValue(HasFooterProperty, value);
    }

    /// <summary>Gets or sets additional content displayed at the top.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets a value indicating whether the card has a header.</summary>
    public bool HasHeader
    {
        get => GetValue(HasHeaderProperty);
        private set => SetValue(HasHeaderProperty, value);
    }
}
