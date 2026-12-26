// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI.ViewManagement;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>Reports changes of the Windows colors on the thread of a window until it closes.</summary>
internal sealed partial class ObservedWindow : IDisposable
{
    /// <summary>Reports the changes. It raises its events on a background thread.</summary>
    private readonly UISettings _settings = new();

    /// <summary>Applies the Windows theme to the window.</summary>
    private readonly Action<ObservedWindow> _changed;

    /// <summary>Holds 1 when the window is no longer watched.</summary>
    private int _isDisposed;

    /// <summary>Initializes a new instance of the <see cref="ObservedWindow"/> class.</summary>
    /// <param name="window">The window to watch.</param>
    /// <param name="backdrop">The material to apply after a change.</param>
    /// <param name="updateAccents">Whether to apply the accent color after a change.</param>
    /// <param name="changed">Applies the Windows theme to the window.</param>
    internal ObservedWindow(Window window, WindowBackdropType backdrop, bool updateAccents, Action<ObservedWindow> changed)
    {
        Window = window;
        Backdrop = backdrop;
        UpdateAccents = updateAccents;
        _changed = changed;
        _settings.ColorValuesChanged += OnColorValuesChanged;
    }

    /// <summary>Gets the watched window.</summary>
    internal Window Window { get; }

    /// <summary>Gets the material to apply after a change.</summary>
    internal WindowBackdropType Backdrop { get; }

    /// <summary>Gets a value indicating whether to apply the accent color after a change.</summary>
    internal bool UpdateAccents { get; }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _isDisposed, 1) != 0)
        {
            return;
        }

        _settings.ColorValuesChanged -= OnColorValuesChanged;
    }

    /// <summary>Moves a change to the thread of the window.</summary>
    /// <param name="sender">The Windows settings.</param>
    /// <param name="args">Not used.</param>
    private void OnColorValuesChanged(UISettings sender, object args) => _ = Window.DispatcherQueue.TryEnqueue(Update);

    /// <summary>Applies the change unless the window closed in the meantime.</summary>
    private void Update()
    {
        if (Volatile.Read(ref _isDisposed) != 0)
        {
            return;
        }

        _changed(this);
    }
}
