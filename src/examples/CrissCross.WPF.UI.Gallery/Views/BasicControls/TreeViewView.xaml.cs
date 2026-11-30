// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery.ViewModels;
using ReactiveUI;
using Splat;
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.Gallery.Views;

/// <summary>Shows a reactive family tree. You can add or remove people and pets, and expand or collapse branches.</summary>
[System.Diagnostics.DebuggerDisplay("TreeViewView: {BindingRoot}")]
public partial class TreeViewView : IViewFor<TreeViewViewModel>
{
    /// <summary>Identifies the dependency property for <see cref="ViewModel"/>.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(TreeViewViewModel),
        typeof(TreeViewView),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="TreeViewView"/> class. It creates a sample family and registers views for people and pets.</summary>
    public TreeViewView()
    {
        InitializeComponent();
        ViewModel = new();

        // The gallery supplies its own root collection through ItemsSource.
        FamilyTree.ViewModel = null;

        // Register treeview elements
        AppLocator.CurrentMutable.Register(static () => new PersonView(), typeof(IViewFor<Person>));
        AppLocator.CurrentMutable.Register(static () => new PetView(), typeof(IViewFor<Pet>));

        Loaded += OnLoaded;
    }

    /// <summary>Gets the view model that supplies the family tree, or null when none is assigned.</summary>
    public TreeViewViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TreeViewViewModel? ViewModel
    {
        get => (TreeViewViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TreeViewViewModel?)value;
    }

    /// <summary>Sets up the tree's activation bindings on first load.</summary>
    /// <param name="sender">The view that raised the loaded event.</param>
    /// <param name="e">The data sent with the loaded event.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        _ = this.WhenActivated(d =>
        {
            // Bind viewmodel to Treeview
            _ = this.OneWayBind(ViewModel, static vm => vm.Family, static v => v.FamilyTree.ItemsSource).DisposeWith(d);
            _ = this.WhenAnyValue(static x => x.FamilyTree.SelectedItem)
                .BindTo(this, static x => x.ViewModel!.SelectedItem)
                .DisposeWith(d);
            _ = this.Bind(ViewModel, static vm => vm.NewName, static v => v.NewName.Text).DisposeWith(d);
            _ = this.Bind(ViewModel, static vm => vm.PetName, static v => v.PetName.Text).DisposeWith(d);
            _ = this.Bind(ViewModel, static vm => vm.SelectedElement, static v => v.Selected.Text).DisposeWith(d);
            _ = this.Bind(ViewModel, static vm => vm.LastSelectedElement, static v => v.LastSelected.Text).DisposeWith(d);
            _ = this.BindCommand(ViewModel, static vm => vm.AddPerson, static v => v.AddPerson);
            _ = this.BindCommand(ViewModel, static vm => vm.AddPet, static v => v.AddPet);
            _ = this.BindCommand(ViewModel, static vm => vm.Collapse, static v => v.Collapse);
            _ = this.BindCommand(ViewModel, static vm => vm.Expand, static v => v.Expand);
            _ = this.BindCommand(ViewModel, static vm => vm.Remove, static v => v.Remove);
        });
    }
}
