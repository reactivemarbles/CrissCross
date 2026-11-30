// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that shows the WPF <c>DatePicker</c> and the CrissCross calendar date, time, and date and time pickers.</summary>
[System.Diagnostics.DebuggerDisplay("DatePickerView: {BindingRoot}")]
public partial class DatePickerView : IViewFor<DatePickerViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(DatePickerViewModel),
        typeof(DatePickerView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="DatePickerView"/> class.</summary>
    public DatePickerView() => InitializeComponent();

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public DatePickerViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public DatePickerViewModel? ViewModel
    {
        get => (DatePickerViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (DatePickerViewModel?)value;
    }
}
