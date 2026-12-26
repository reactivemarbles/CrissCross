// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Automation.Peers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button that clicks repeatedly while it is pressed, and draws an outline for hover and focus.</summary>
/// <remarks>The WinUI repeat button cannot be derived from, so this class repeats the click of a normal button.</remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class CommonRepeatButtonBase : CommonButtonBase
{
    /// <summary>Property for <see cref="Delay"/>.</summary>
    public static readonly DependencyProperty DelayProperty = DependencyProperty.Register(
        nameof(Delay),
        typeof(int),
        typeof(CommonRepeatButtonBase),
        new(500));

    /// <summary>Property for <see cref="Interval"/>.</summary>
    public static readonly DependencyProperty IntervalProperty = DependencyProperty.Register(
        nameof(Interval),
        typeof(int),
        typeof(CommonRepeatButtonBase),
        new(33));

    /// <summary>Raises the repeated clicks, created on the first press.</summary>
    private DispatcherTimer? _timer;

    /// <summary>Initializes a new instance of the <see cref="CommonRepeatButtonBase"/> class with the default style of its type.</summary>
    protected CommonRepeatButtonBase()
    {
        ClickMode = Microsoft.UI.Xaml.Controls.ClickMode.Press;
        _ = RegisterPropertyChangedCallback(IsPressedProperty, OnIsPressedChanged);
        Unloaded += UnloadedEvents.Create<CommonRepeatButtonBase>(static element => element.OnUnloaded());
    }

    /// <summary>Initializes a new instance of the <see cref="CommonRepeatButtonBase"/> class.</summary>
    /// <param name="styleName">The key of a style in the application resources or in this library.</param>
    protected CommonRepeatButtonBase(string styleName)
        : this()
    {
        if (ControlStyle(styleName) is not { } style)
        {
            return;
        }

        Style = style;
    }

    /// <summary>Gets or sets the time the button waits, while pressed, before it repeats the click.</summary>
    /// <value>The time in milliseconds. The default is 500.</value>
    public int Delay
    {
        get => (int)GetValue(DelayProperty);
        set => SetValue(DelayProperty, value);
    }

    /// <summary>Gets or sets the time between repeated clicks.</summary>
    /// <value>The time in milliseconds. The default is 33.</value>
    public int Interval
    {
        get => (int)GetValue(IntervalProperty);
        set => SetValue(IntervalProperty, value);
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Starts repeating when the button is pressed and stops when it is released.</summary>
    /// <param name="sender">The button.</param>
    /// <param name="property">The pressed property.</param>
    private void OnIsPressedChanged(DependencyObject sender, DependencyProperty property)
    {
        if (!IsPressed)
        {
            _timer?.Stop();
            return;
        }

        if (_timer is null)
        {
            _timer = new();
            _timer.Tick += OnTick;
        }

        _timer.Interval = TimeSpan.FromMilliseconds(Math.Max(0, Delay));
        _timer.Start();
    }

    /// <summary>Clicks the button again.</summary>
    /// <param name="sender">The timer.</param>
    /// <param name="e">Not used.</param>
    private void OnTick(object? sender, object e)
    {
        if (!IsPressed || !IsEnabled)
        {
            _timer?.Stop();
            return;
        }

        _timer?.Interval = TimeSpan.FromMilliseconds(Math.Max(1, Interval));

        // The automation peer is the only way to raise Click and run the command from code.
        new ButtonAutomationPeer(this).Invoke();
    }

    /// <summary>Stops repeating when the button leaves the window.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnUnloaded() => _timer?.Stop();
}
