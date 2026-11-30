// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Provides the main window and resources for a WPF application or a fallback when the application lacks the library's resources.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class UiApplication
{
    /// <summary>Caches a UI application wrapper for the current thread.</summary>
    [ThreadStatic]
    private static UiApplication? _uiApplication;

    /// <summary>Holds the WPF application if it has the library's resource dictionaries.</summary>
    private readonly Application? _application;

    /// <summary>Holds the main window to use when no application main window is available.</summary>
    private Window? _mainWindow;

    /// <summary>Initializes a new instance of the <see cref="UiApplication"/> class.</summary>
    /// <param name="application">The WPF application to use if its merged dictionaries include the library's resources.</param>
    public UiApplication(Application application)
    {
        if (application is null)
        {
            return;
        }

        if (!ApplicationHasResources(application))
        {
            return;
        }

        _application = application;

        System.Diagnostics.Debug.WriteLine(
            $"INFO | {typeof(UiApplication)} application is {_application}",
            "CrissCross.WPF.UI");
    }

    /// <summary>Gets the UI application wrapper for the current thread.</summary>
    public static UiApplication Current
    {
        get
        {
            _uiApplication ??= new UiApplication(Application.Current);

            return _uiApplication;
        }
    }

    /// <summary>Gets a value indicating whether this instance wraps a WPF application that has the library's resources.</summary>
    public bool IsApplication => _application is not null;

    /// <summary>Gets or sets the application's main window.</summary>
    /// <value>The application's main window, or the locally stored window if the application has none.</value>
    public Window? MainWindow
    {
        get => _application?.MainWindow ?? _mainWindow;
        set
        {
            _application?.MainWindow = value;

            _mainWindow = value;
        }
    }

    /// <summary>Gets the application's resources or a local dictionary with the library's theme and control resources.</summary>
    public ResourceDictionary Resources
    {
        get
        {
            if (field is null)
            {
                field = [];

                try
                {
                    ApplicationAccentColorManager.ApplySystemAccent();
                    var themesDictionary = new Markup.ThemesDictionary();
                    var controlsDictionary = new Markup.ControlsDictionary();
                    field.MergedDictionaries.Add(themesDictionary);
                    field.MergedDictionaries.Add(controlsDictionary);
                }
                catch (Exception exception)
                {
                    Debug.WriteLine(exception);
                }
            }

            return _application?.Resources ?? field;
        }
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Looks up a resource by key in the application or fallback resource dictionary.</summary>
    /// <param name="resourceKey">The resource key.</param>
    /// <returns>The resource associated with the key, or null if the key is not found.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object TryFindResource(object resourceKey) => Resources[resourceKey];

    /// <summary>Shuts down the wrapped WPF application, if one is available.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Shutdown() => _application?.Shutdown();

    /// <summary>Checks whether a merged resource dictionary comes from this library.</summary>
    /// <param name="application">The WPF application whose merged dictionaries to check.</param>
    /// <returns>True if a dictionary's source URI contains the library namespace; otherwise, false.</returns>
    private static bool ApplicationHasResources(Application application)
    {
        foreach (var dictionary in application.Resources.MergedDictionaries)
        {
            if (dictionary.Source?.ToString().Contains(Appearance.ApplicationThemeManager.LibraryNamespace, StringComparison.OrdinalIgnoreCase) == true)
            {
                return true;
            }
        }

        return false;
    }
}
