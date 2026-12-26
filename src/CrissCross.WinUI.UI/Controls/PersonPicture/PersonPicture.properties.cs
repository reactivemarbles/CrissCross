// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Defines the inputs and template settings for a person picture.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.Control" />
public partial class PersonPicture
{
    /// <summary>The badge glyph property.</summary>
    public static readonly DependencyProperty BadgeGlyphProperty = DependencyProperty.Register(
        nameof(BadgeGlyph),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnTextPropertyChanged));

    /// <summary>The badge image source property.</summary>
    public static readonly DependencyProperty BadgeImageSourceProperty = DependencyProperty.Register(
        nameof(BadgeImageSource),
        typeof(ImageSource),
        typeof(PersonPicture),
        new(null, OnPicturePropertyChanged));

    /// <summary>The badge number property.</summary>
    public static readonly DependencyProperty BadgeNumberProperty = DependencyProperty.Register(
        nameof(BadgeNumber),
        typeof(int),
        typeof(PersonPicture),
        new(0, OnPicturePropertyChanged));

    /// <summary>The badge text property.</summary>
    public static readonly DependencyProperty BadgeTextProperty = DependencyProperty.Register(
        nameof(BadgeText),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnTextPropertyChanged));

    /// <summary>The display name property.</summary>
    public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register(
        nameof(DisplayName),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnTextPropertyChanged));

    /// <summary>The initials property.</summary>
    public static readonly DependencyProperty InitialsProperty = DependencyProperty.Register(
        nameof(Initials),
        typeof(string),
        typeof(PersonPicture),
        new(string.Empty, OnTextPropertyChanged));

    /// <summary>The is group property.</summary>
    public static readonly DependencyProperty IsGroupProperty = DependencyProperty.Register(
        nameof(IsGroup),
        typeof(bool),
        typeof(PersonPicture),
        new(false, OnPicturePropertyChanged));

    /// <summary>The profile picture property.</summary>
    public static readonly DependencyProperty ProfilePictureProperty = DependencyProperty.Register(
        nameof(ProfilePicture),
        typeof(ImageSource),
        typeof(PersonPicture),
        new(null, OnPicturePropertyChanged));

    /// <summary>The template settings property.</summary>
    public static readonly DependencyProperty TemplateSettingsProperty = DependencyProperty.Register(
        nameof(TemplateSettings),
        typeof(PersonPictureTemplateSettings),
        typeof(PersonPicture),
        new(null));

    /// <summary>Gets or sets the badge image. An image takes precedence over the badge count and glyph.</summary>
    public ImageSource? BadgeImageSource
    {
        get => (ImageSource?)GetValue(BadgeImageSourceProperty);
        set => SetValue(BadgeImageSourceProperty, value);
    }

    /// <summary>Gets or sets the main image, separate from the badge image.</summary>
    public ImageSource? ProfilePicture
    {
        get => (ImageSource?)GetValue(ProfilePictureProperty);
        set => SetValue(ProfilePictureProperty, value);
    }

    /// <summary>Gets the settings that expose the resolved image brush and initials to the template.</summary>
    public PersonPictureTemplateSettings TemplateSettings
    {
        get => (PersonPictureTemplateSettings)GetValue(TemplateSettingsProperty);
        private set => SetValue(TemplateSettingsProperty, value);
    }

    /// <summary>Refreshes the part of the picture that shows the property.</summary>
    /// <param name="sender">The picture.</param>
    /// <param name="args">The property change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPicturePropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args) =>
        ((PersonPicture)sender).PrivateOnPropertyChanged(args);

    /// <summary>Replaces missing text with empty text, or refreshes the part of the picture that shows the text.</summary>
    /// <param name="sender">The picture.</param>
    /// <param name="args">The property change.</param>
    private static void OnTextPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        if (args.NewValue is null)
        {
            sender.SetValue(args.Property, string.Empty);
            return;
        }

        OnPicturePropertyChanged(sender, args);
    }
}
