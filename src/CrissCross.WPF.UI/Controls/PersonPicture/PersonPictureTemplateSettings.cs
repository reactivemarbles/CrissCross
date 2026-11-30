// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Supplies the resolved picture brush and initials to a person picture template.</summary>
/// <seealso cref="DependencyObject" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class PersonPictureTemplateSettings : DependencyObject
{
    /// <summary>The key the picture uses to publish its resolved image brush.</summary>
    public static readonly DependencyPropertyKey ActualImageBrushPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualImageBrush),
        typeof(ImageBrush),
        typeof(PersonPictureTemplateSettings),
        null);

    /// <summary>The key the picture uses to publish its resolved initials.</summary>
    public static readonly DependencyPropertyKey ActualInitialsPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualInitials),
        typeof(string),
        typeof(PersonPictureTemplateSettings),
        new(string.Empty));

    /// <summary>The actual image brush property.</summary>
    public static readonly DependencyProperty ActualImageBrushProperty = ActualImageBrushPropertyKey.DependencyProperty;

    /// <summary>The actual initials property.</summary>
    public static readonly DependencyProperty ActualInitialsProperty = ActualInitialsPropertyKey.DependencyProperty;

    /// <summary>Gets the brush the template uses to draw the profile picture, if one is available.</summary>
    public ImageBrush ActualImageBrush
    {
        get => (ImageBrush)GetValue(ActualImageBrushProperty);
        internal set => SetValue(ActualImageBrushPropertyKey, value);
    }

    /// <summary>Gets the initials chosen for display, or null when neither supplied nor derived initials are available.</summary>
    public string? ActualInitials
    {
        get => (string)GetValue(ActualInitialsProperty);
        internal set => SetValue(ActualInitialsPropertyKey, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
