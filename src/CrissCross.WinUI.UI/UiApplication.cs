// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Gives the library access to the running application, its windows and its resources.</summary>
/// <remarks>
/// WinUI does not track the windows of an application. A fluent window registers itself. Call
/// <see cref="RegisterWindow"/> for other windows, so that theme changes reach their content.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("UiApplication: {IsApplication}")]
public class UiApplication
{
    /// <summary>The wrapper of the running application.</summary>
    private static UiApplication? _current;

    /// <summary>The wrapped application, or null outside an application.</summary>
    private readonly Application? _application;

    /// <summary>The open windows whose content follows the application theme.</summary>
    private readonly List<Window> _windows = [];

    /// <summary>The resources used outside an application.</summary>
    private ResourceDictionary? _resources;

    /// <summary>The window set by the application, or null to use the first registered one.</summary>
    private Window? _mainWindow;

    /// <summary>Initializes a new instance of the <see cref="UiApplication"/> class.</summary>
    /// <param name="application">The application to wrap, or null to use separate resources.</param>
    public UiApplication(Application? application) => _application = application;

    /// <summary>Gets the wrapper of the running application.</summary>
    public static UiApplication Current => _current ??= new(Application.Current);

    /// <summary>Gets a value indicating whether an application is running.</summary>
    public bool IsApplication => _application is not null;

    /// <summary>Gets or sets the main window. The default is the first registered window.</summary>
    public Window? MainWindow
    {
        get => _mainWindow ?? (_windows.Count > 0 ? _windows[0] : null);
        set
        {
            _mainWindow = value;
            RegisterWindow(value);
        }
    }

    /// <summary>Gets the registered windows.</summary>
    public IReadOnlyList<Window> Windows => _windows;

    /// <summary>Gets the application resources.</summary>
    public ResourceDictionary Resources => _application?.Resources ?? (_resources ??= []);

    /// <summary>Adds a window whose content follows the application theme until it closes.</summary>
    /// <param name="window">The window. A null or registered window is ignored.</param>
    public void RegisterWindow(Window? window)
    {
        if (window is null || _windows.Contains(window))
        {
            return;
        }

        _windows.Add(window);

        // A handler of Closed can still keep the window open.
        window.AppWindow.Destroying += (_, _) => Forget(window);
    }

    /// <summary>Finds a resource in the application resources.</summary>
    /// <param name="resourceKey">The key to find.</param>
    /// <returns>The resource, or null if the key is unknown.</returns>
    public object? TryFindResource(object resourceKey) =>
        Resources.TryGetValue(resourceKey, out var resource) ? resource : null;

    /// <summary>Exits the application.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Shutdown() => _application?.Exit();

    /// <summary>Forgets a window when it is destroyed.</summary>
    /// <param name="window">The window.</param>
    private void Forget(Window window)
    {
        _ = _windows.Remove(window);
        if (!ReferenceEquals(_mainWindow, window))
        {
            return;
        }

        _mainWindow = null;
    }
}
