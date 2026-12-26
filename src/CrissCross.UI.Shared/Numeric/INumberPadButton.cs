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

/// <summary>Defines a button that opens a <see cref="NumberPad"/> and receives the number from it.</summary>
public interface INumberPadButton
{
    /// <summary>Occurs when the value changes.</summary>
    event EventHandler<NumberPadValueChangedEventArgs> ValueChanged;

    /// <summary>Gets or sets the number of decimal places.</summary>
    int DecimalPlaces { get; set; }

    /// <summary>Gets or sets a value indicating whether the button is enabled.</summary>
    bool IsEnabled { get; set; }

    /// <summary>Gets or sets the largest accepted number, or null for no limit.</summary>
    double? Maximum { get; set; }

    /// <summary>Gets or sets the smallest accepted number, or null for no limit.</summary>
    double? Minimum { get; set; }

    /// <summary>Gets or sets the unit shown beside the number.</summary>
    string Units { get; set; }

    /// <summary>Gets or sets a value indicating whether the unit goes on its own line below the number.</summary>
    bool UnitsOnNewLine { get; set; }

    /// <summary>Gets or sets a value indicating whether the user entered the current value.</summary>
    bool UserChanged { get; set; }

    /// <summary>Gets or sets the value.</summary>
    double Value { get; set; }

    /// <summary>Gets or sets the number that the user entered last.</summary>
    double EditedValue { get; set; }

    /// <summary>Gets or sets a value indicating whether a number from the pad changes only <see cref="EditedValue"/> and not <see cref="Value"/>.</summary>
    bool UseSeperateEditValue { get; set; }

    /// <summary>Gets the values as they change, each with a flag that is true for a value that the user entered.</summary>
    IObservable<(bool UserChanged, double Value)> ValueDoubleObservable { get; }

    /// <summary>Gets the value with single precision.</summary>
    float ValueSingle { get; }

    /// <summary>Gets the single precision values as they change, each with a flag that is true for a value that the user entered.</summary>
    IObservable<(bool UserChanged, float Value)> ValueSingleObservable { get; }

    /// <summary>Closes and releases the number pad.</summary>
    void DisposeKeypad();
}
