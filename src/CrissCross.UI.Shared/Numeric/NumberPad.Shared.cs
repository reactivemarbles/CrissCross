// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shares the common NumberPad contract and behavior.</summary>
public partial class NumberPad
{
    /// <summary>The button that supplies input settings and receives the edited value.</summary>
    private readonly INumberPadButton _owner;

    /// <summary>Prevents a second disposal from closing the keypad again.</summary>
    private int _disposedValue;

    /// <summary>Gets or sets a value indicating whether to hide the overlay behind the keypad.</summary>
    /// <value><c>true</c> to hide the overlay; otherwise, <c>false</c>, the default.</value>
    public bool HideMask
    {
        get => (bool)GetValue(HideMaskProperty);
        set => SetValue(HideMaskProperty, value);
    }

    /// <summary>Stops the limits timer, releases event subscriptions and closes the keypad.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
