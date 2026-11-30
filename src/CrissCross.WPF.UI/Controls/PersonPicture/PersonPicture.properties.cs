// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Defines the inputs and template settings for a person picture.</summary>
/// <seealso cref="System.Windows.Controls.Control" />
public partial class PersonPicture
{
    /// <summary>The badge glyph property.</summary>
    public static readonly DependencyProperty BadgeGlyphProperty = DependencyProperty.Register(
        nameof(BadgeGlyph),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnBadgeGlyphPropertyChanged, CoerceStringProperty));

    /// <summary>The badge image source property.</summary>
    public static readonly DependencyProperty BadgeImageSourceProperty = DependencyProperty.Register(
        nameof(BadgeImageSource),
        typeof(ImageSource),
        typeof(PersonPicture),
        new(null, OnBadgeImageSourcePropertyChanged));

    /// <summary>The badge number property.</summary>
    public static readonly DependencyProperty BadgeNumberProperty = DependencyProperty.Register(
        nameof(BadgeNumber),
        typeof(int),
        typeof(PersonPicture),
        new(0, OnBadgeNumberPropertyChanged));

    /// <summary>The badge text property.</summary>
    public static readonly DependencyProperty BadgeTextProperty = DependencyProperty.Register(
        nameof(BadgeText),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnBadgeTextPropertyChanged, CoerceStringProperty));

    /// <summary>The display name property.</summary>
    public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register(
        nameof(DisplayName),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnDisplayNamePropertyChanged, CoerceStringProperty));

    /// <summary>The initials property.</summary>
    public static readonly DependencyProperty InitialsProperty = DependencyProperty.Register(
        nameof(Initials),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnInitialsPropertyChanged, CoerceStringProperty));

    /// <summary>The is group property.</summary>
    public static readonly DependencyProperty IsGroupProperty = DependencyProperty.Register(
        nameof(IsGroup),
        typeof(bool),
        typeof(PersonPicture),
        new(false, OnIsGroupPropertyChanged));

    /// <summary>The profile picture property.</summary>
    public static readonly DependencyProperty ProfilePictureProperty = DependencyProperty.Register(
        nameof(ProfilePicture),
        typeof(ImageSource),
        typeof(PersonPicture),
        new(null, OnProfilePicturePropertyChanged));

    /// <summary>The key used to update the read-only template settings property.</summary>
    public static readonly DependencyPropertyKey TemplateSettingsPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(TemplateSettings),
        typeof(PersonPictureTemplateSettings),
        typeof(PersonPicture),
        new(null));

    /// <summary>The template settings property.</summary>
    public static readonly DependencyProperty TemplateSettingsProperty = TemplateSettingsPropertyKey.DependencyProperty;

    /// <summary>Gets or sets the character drawn in the badge when it has no image or nonzero count.</summary>
    public string BadgeGlyph
    {
        get => (string)GetValue(BadgeGlyphProperty);
        set => SetValue(BadgeGlyphProperty, value);
    }

    /// <summary>Gets or sets the badge image. An image takes precedence over the badge count and glyph.</summary>
    public ImageSource BadgeImageSource
    {
        get => (ImageSource)GetValue(BadgeImageSourceProperty);
        set => SetValue(BadgeImageSourceProperty, value);
    }

    /// <summary>Gets or sets the badge count. Values above 99 appear as 99+.</summary>
    /// <value>Zero lets the badge use its glyph. A negative count hides the badge when there is no badge image.</value>
    public int BadgeNumber
    {
        get => (int)GetValue(BadgeNumberProperty);
        set => SetValue(BadgeNumberProperty, value);
    }

    /// <summary>Gets or sets the badge description announced by assistive technology.</summary>
    /// <value>Use empty text to keep the default wording for a count or icon.</value>
    public string BadgeText
    {
        get => (string)GetValue(BadgeTextProperty);
        set => SetValue(BadgeTextProperty, value);
    }

    /// <summary>Gets or sets the display name used for accessible naming and fallback initials.</summary>
    public string DisplayName
    {
        get => (string)GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    /// <summary>Gets or sets the preferred initials. An empty value lets the picture derive them from the display name.</summary>
    public string Initials
    {
        get => (string)GetValue(InitialsProperty);
        set => SetValue(InitialsProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the picture represents a group instead of one person.</summary>
    public bool IsGroup
    {
        get => (bool)GetValue(IsGroupProperty);
        set => SetValue(IsGroupProperty, value);
    }

    /// <summary>Gets or sets the main image, separate from the badge image.</summary>
    public ImageSource ProfilePicture
    {
        get => (ImageSource)GetValue(ProfilePictureProperty);
        set => SetValue(ProfilePictureProperty, value);
    }

    /// <summary>Gets the settings that expose the resolved image brush and initials to the template.</summary>
    public PersonPictureTemplateSettings TemplateSettings
    {
        get => (PersonPictureTemplateSettings)GetValue(TemplateSettingsProperty);
        private set => SetValue(TemplateSettingsPropertyKey, value);
    }

    /// <summary>Refreshes the displayed badge after its image changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBadgeImageSourcePropertyChanged(
        DependencyObject sender,
        DependencyPropertyChangedEventArgs args) => ((PersonPicture)sender).PrivateOnPropertyChanged(args);

    /// <summary>Refreshes the displayed badge after its glyph changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBadgeGlyphPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        OnBadgeImageSourcePropertyChanged(sender, args);

    /// <summary>Refreshes the badge and its accessible description after the count changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBadgeNumberPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        OnBadgeGlyphPropertyChanged(sender, args);

    /// <summary>Refreshes the accessible name after the badge description changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBadgeTextPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        OnBadgeNumberPropertyChanged(sender, args);

    /// <summary>Recomputes the fallback initials after the display name changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnDisplayNamePropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        OnBadgeTextPropertyChanged(sender, args);

    /// <summary>Refreshes the picture after the preferred initials change.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnInitialsPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        OnDisplayNamePropertyChanged(sender, args);

    /// <summary>Refreshes the picture after the group setting changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnIsGroupPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        OnInitialsPropertyChanged(sender, args);

    /// <summary>Refreshes the picture after its main image changes.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnProfilePicturePropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        OnIsGroupPropertyChanged(sender, args);

    /// <summary>Normalizes null text to an empty string.</summary>
    /// <param name="_">The owner of the property. This callback does not read it.</param>
    /// <param name="baseValue">The proposed text value.</param>
    /// <returns>The proposed value, or an empty string if it is null.</returns>
    private static object CoerceStringProperty(DependencyObject _, object baseValue) => baseValue ?? string.Empty;
}
