// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the content of a window on the themed window background, with message boxes in front of it.</summary>
/// <remarks>A <see cref="Window"/> creates its own root. Style this type to change how all windows look.</remarks>
[DebuggerDisplay("WindowChrome: {Title}")]
public partial class WindowChrome : ContentControl
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(WindowChrome),
        new(string.Empty));

    /// <summary>Initializes a new instance of the <see cref="WindowChrome"/> class.</summary>
    public WindowChrome() => DefaultStyleKey = typeof(WindowChrome);

    /// <summary>Gets or sets the title of the window.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
}
