// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;
using ReactiveUI;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Represents the gallery page that shows WPF and CrissCross buttons, including drop-down, toggle, bezel and gel buttons.</summary>
[System.Diagnostics.DebuggerDisplay("ButtonsView: {BindingRoot}")]
public partial class ButtonsView : IViewFor<ButtonsViewModel>
{
    /// <summary>Identifies the <see cref="ViewModel"/> dependency property. Its default value is <see langword="null"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ButtonsViewModel),
        typeof(ButtonsView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ButtonsView"/> class.
    /// While the view is active, each click on the bezel button changes whether the bezel toggle button is checked.</summary>
    public ButtonsView()
    {
        InitializeComponent();
        _ = this.WhenActivated(disposables =>
        {
            _ = EventSignal
                .From<RoutedEventHandler, RoutedEventArgs>(
                    static handler => handler.Invoke,
                    handler => BezelButton1.Click += handler,
                    handler => BezelButton1.Click -= handler)
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .Subscribe(_ => BezelToggleButton1.IsChecked = !BezelToggleButton1.IsChecked)
                .DisposeWith(disposables);
        });
    }

    /// <summary>Gets the same object as <see cref="ViewModel"/>, which the debugger display shows. It can be <see langword="null"/>.</summary>
    public ButtonsViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public ButtonsViewModel? ViewModel
    {
        get => (ButtonsViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ButtonsViewModel?)value;
    }
}
