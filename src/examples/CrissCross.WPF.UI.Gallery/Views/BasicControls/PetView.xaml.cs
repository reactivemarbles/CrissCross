// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;
using ReactiveUI;
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Shows a pet's display name in the gallery's family tree.</summary>
[System.Diagnostics.DebuggerDisplay("PetView: {BindingRoot}")]
public partial class PetView : IViewFor<Pet>
{
    /// <summary>Identifies the dependency property for <see cref="ViewModel"/>. It defaults to null.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(Pet),
        typeof(PetView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="PetView"/> class.</summary>
    public PetView()
    {
        InitializeComponent();
        _ = this.WhenActivated(BindViewModel);
    }

    /// <summary>Gets the pet whose name this view displays, or null when none is assigned.</summary>
    public Pet? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public Pet? ViewModel
    {
        get => (Pet?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (Pet?)value;
    }

    /// <summary>Updates the displayed name when the pet's name changes.</summary>
    /// <param name="disposables">The collection that removes the binding when the view deactivates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void BindViewModel(CompositeDisposable disposables) =>
        this.OneWayBind(ViewModel, static vm => vm.DisplayName, static v => v.PetName.Text).DisposeWith(disposables);
}
