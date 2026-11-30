// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A templated control that represents a person or a group, with a name, initials and an optional badge.</summary>
/// <remarks>The control template decides how these values appear.</remarks>
[System.Diagnostics.DebuggerDisplay("PersonPicture: {DisplayName}")]
public class PersonPicture : global::Avalonia.Controls.Primitives.TemplatedControl
{
    /// <summary>Property for <see cref="DisplayName"/>.</summary>
    public static readonly StyledProperty<string> DisplayNameProperty = AvaloniaProperty.Register<
        PersonPicture,
        string
    >(nameof(DisplayName), string.Empty);

    /// <summary>Property for <see cref="Initials"/>.</summary>
    public static readonly StyledProperty<string> InitialsProperty = AvaloniaProperty.Register<PersonPicture, string>(
        nameof(Initials),
        string.Empty);

    /// <summary>Property for <see cref="IsGroup"/>.</summary>
    public static readonly StyledProperty<bool> IsGroupProperty = AvaloniaProperty.Register<PersonPicture, bool>(
        nameof(IsGroup),
        false);

    /// <summary>Property for <see cref="BadgeNumber"/>.</summary>
    public static readonly StyledProperty<int> BadgeNumberProperty = AvaloniaProperty.Register<PersonPicture, int>(
        nameof(BadgeNumber),
        0);

    /// <summary>Property for <see cref="BadgeGlyph"/>.</summary>
    public static readonly StyledProperty<string> BadgeGlyphProperty = AvaloniaProperty.Register<PersonPicture, string>(
        nameof(BadgeGlyph),
        string.Empty);

    /// <summary>Property for <see cref="BadgeText"/>.</summary>
    public static readonly StyledProperty<string> BadgeTextProperty = AvaloniaProperty.Register<PersonPicture, string>(
        nameof(BadgeText),
        string.Empty);

    /// <summary>Gets or sets the name of the person or group. The default is an empty string.</summary>
    public string DisplayName
    {
        get => GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    /// <summary>Gets or sets the initials of the person. The default is an empty string. The control does not derive them from <see cref="DisplayName"/>.</summary>
    public string Initials
    {
        get => GetValue(InitialsProperty);
        set => SetValue(InitialsProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the picture represents a group. The default is <see langword="false"/>.</summary>
    public bool IsGroup
    {
        get => GetValue(IsGroupProperty);
        set => SetValue(IsGroupProperty, value);
    }

    /// <summary>Gets or sets the number for the badge. The default is 0.</summary>
    public int BadgeNumber
    {
        get => GetValue(BadgeNumberProperty);
        set => SetValue(BadgeNumberProperty, value);
    }

    /// <summary>Gets or sets the glyph (icon character) for the badge. The default is an empty string.</summary>
    public string BadgeGlyph
    {
        get => GetValue(BadgeGlyphProperty);
        set => SetValue(BadgeGlyphProperty, value);
    }

    /// <summary>Gets or sets the text for the badge. The default is an empty string.</summary>
    public string BadgeText
    {
        get => GetValue(BadgeTextProperty);
        set => SetValue(BadgeTextProperty, value);
    }
}
