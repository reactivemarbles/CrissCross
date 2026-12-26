// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Supplies the resolved picture brush and initials to a person picture template.</summary>
/// <seealso cref="DependencyObject" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class PersonPictureTemplateSettings : DependencyObject
{
    /// <summary>The actual image brush property.</summary>
    public static readonly DependencyProperty ActualImageBrushProperty = DependencyProperty.Register(
        nameof(ActualImageBrush),
        typeof(ImageBrush),
        typeof(PersonPictureTemplateSettings),
        new(null));

    /// <summary>The actual initials property.</summary>
    public static readonly DependencyProperty ActualInitialsProperty = DependencyProperty.Register(
        nameof(ActualInitials),
        typeof(string),
        typeof(PersonPictureTemplateSettings),
        new(string.Empty));

    /// <summary>Gets the brush the template uses to draw the profile picture, if one is available.</summary>
    public ImageBrush? ActualImageBrush
    {
        get => (ImageBrush?)GetValue(ActualImageBrushProperty);
        internal set => SetValue(ActualImageBrushProperty, value);
    }

    /// <summary>Gets the initials chosen for display, or null when neither supplied nor derived initials are available.</summary>
    public string? ActualInitials
    {
        get => (string?)GetValue(ActualInitialsProperty);
        internal set => SetValue(ActualInitialsProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
