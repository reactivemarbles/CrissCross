// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A themed window that can show message boxes over its content.</summary>
/// <remarks>The window is registered with <see cref="UiApplication"/>, so its content follows the application theme.</remarks>
/// <seealso cref="ICanShowMessages" />
[ContentProperty(Name = nameof(Content))]
[DebuggerDisplay("{GetType().Name,nq}: {Name}")]
public class Window : Microsoft.UI.Xaml.Window, ICanShowMessages
{
    /// <summary>The width of a new window.</summary>
    private const double DefaultWidth = 1100;

    /// <summary>The height of a new window.</summary>
    private const double DefaultHeight = 600;

    /// <summary>The smallest width of a new window.</summary>
    private const double DefaultMinWidth = 460;

    /// <summary>The smallest height of a new window.</summary>
    private const double DefaultMinHeight = 320;

    /// <summary>Initializes a new instance of the <see cref="Window"/> class.</summary>
    public Window()
        : this(new WindowChrome()) => Frame.SetSize(DefaultWidth, DefaultHeight, DefaultMinWidth, DefaultMinHeight);

    /// <summary>Initializes a new instance of the <see cref="Window"/> class with its own root.</summary>
    /// <param name="chrome">The control that shows the content of the window.</param>
    protected Window(WindowChrome chrome)
    {
        ArgumentExceptionHelper.ThrowIfNull(chrome);

        Chrome = chrome;
        Frame.Attach();
    }

    /// <summary>Gets the control at the root of the window. Set its style, background or other brushes to change the window.</summary>
    public WindowChrome Chrome { get; }

    /// <summary>Gets or sets the brush behind the content.</summary>
    public Brush? Background
    {
        get => Chrome.Background;
        set => Chrome.Background = value;
    }

    /// <summary>Gets or sets the content of the window.</summary>
    public new UIElement? Content
    {
        get => Chrome.Content as UIElement;
        set => Chrome.Content = value;
    }

    /// <summary>Gets or sets the title of the window.</summary>
    public new string Title
    {
        get => base.Title;
        set
        {
            base.Title = value;
            Chrome.Title = value ?? string.Empty;
        }
    }

    /// <summary>Gets or sets the name that message requests use to find the window. It is unique by default.</summary>
    /// <exception cref="ArgumentException">The new name is empty.</exception>
    public string Name
    {
        get => Frame.Name;
        set => Frame.Name = value;
    }

    /// <summary>Gets or sets the width of the window, with its frame, in effective pixels.</summary>
    public double Width
    {
        get => Frame.Width;
        set => Frame.Width = value;
    }

    /// <summary>Gets or sets the height of the window, with its frame, in effective pixels.</summary>
    public double Height
    {
        get => Frame.Height;
        set => Frame.Height = value;
    }

    /// <summary>Gets or sets the smallest width that the user can give the window, in effective pixels.</summary>
    public double MinWidth
    {
        get => Frame.MinWidth;
        set => Frame.MinWidth = value;
    }

    /// <summary>Gets or sets the smallest height that the user can give the window, in effective pixels.</summary>
    public double MinHeight
    {
        get => Frame.MinHeight;
        set => Frame.MinHeight = value;
    }

    /// <summary>Gets the window name used to route message requests to this window.</summary>
    string ICanShowMessages.Owner => Name;

    /// <summary>Gets the name and size of the window.</summary>
    private WindowFrame Frame => field ??= new(this, Chrome);

    /// <summary>Hides the title bar that Windows draws, together with its buttons.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void HideTitleBar() => Frame.HideTitleBar();
}
