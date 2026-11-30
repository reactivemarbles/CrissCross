// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CP.Primitives.Collections;
using CrissCross.WPF.UI.Controls;
using ReactiveUI;
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.Gallery.ViewModels;

/// <summary>Holds the data, selection state and commands for the gallery's tree view page.</summary>
/// <remarks>Use this view model with the Model-View-ViewModel (MVVM) pattern to connect a tree view to its data.
/// It inherits from <c>RxObject</c>, so it reports property changes to the user interface.</remarks>
[System.Diagnostics.DebuggerDisplay("TreeViewViewModel: {Family}")]
public class TreeViewViewModel : RxObject
{
    /// <summary>Initializes a new instance of the <see cref="TreeViewViewModel"/> class.</summary>
    /// <remarks>The constructor creates a sample family tree and the commands that add people or pets, expand or
    /// collapse items, and remove items. It also watches whether tree items are selected, and updates
    /// <see cref="SelectedElement"/> and <see cref="LastSelectedElement"/>. The sample tree has two people at the top
    /// level. Each of them has a child, and one of those children has a pet.</remarks>
    public TreeViewViewModel()
    {
        Family = CreateFamily();

        AddPerson = ReactiveCommand.Create(static () => { });
        _ = AddPerson.Subscribe(_ =>
        {
            if (SelectedItem is null)
            {
                return;
            }

            var p = new Person(NewName);
            SelectedItem.AddChild(p);
            p.IsSelected = true;
            p.ExpandPath();
        });
        AddPet = ReactiveCommand.Create(static () => { });
        _ = AddPet.Subscribe(_ =>
        {
            if (SelectedItem is null)
            {
                return;
            }

            var p = new Pet(PetName);
            SelectedItem.AddChild(p);
            p.IsSelected = true;
            p.ExpandPath();
        });
        Collapse = ReactiveCommand.Create(static () => { });
        _ = Collapse.Subscribe(_ => SelectedItem?.CollapsePath());
        Expand = ReactiveCommand.Create(static () => { });
        _ = Expand.Subscribe(_ => SelectedItem?.ExpandPath());
        Remove = ReactiveCommand.Create(static () => { });
        _ = Remove.Subscribe(_ => SelectedItem?.RemoveChild());
        var isAnimalOrPerson = Family.CurrentItems.FlattenAndSelect(rti =>
            rti.WhenAnyValue(static vs => vs.IsSelected)
                .Select(x =>
                    (
                        x,
                        rti switch
                        {
                            Person person => person.DisplayName,
                            Pet pet => pet.DisplayName,
                            _ => "NoName",
                        })));
        _ = isAnimalOrPerson.Subscribe(x =>
        {
            if (x.x)
            {
                SelectedElement = x.Item2;
            }
            else
            {
                LastSelectedElement = x.Item2;
            }
        });
    }

    /// <summary>Gets the top-level items of the family tree.</summary>
    /// <remarks>The list reports changes to its items as they happen, so a bound tree view stays up to date.
    /// To add an item below another item, call <c>AddChild</c> on the parent item.</remarks>
    public ReactiveList<ReactiveTreeItem> Family { get; }

    /// <summary>Gets the command that adds a person, named from <see cref="NewName"/>, as a child of <see cref="SelectedItem"/>.</summary>
    /// <value>
    /// A command that selects the new person and expands the path to them. It does nothing when no item is selected.
    /// </value>
    public ReactiveCommand<Unit, Unit> AddPerson { get; }

    /// <summary>Gets the command that adds a pet, named from <see cref="PetName"/>, as a child of <see cref="SelectedItem"/>.</summary>
    /// <value>
    /// A command that selects the new pet and expands the path to it. It does nothing when no item is selected.
    /// </value>
    public ReactiveCommand<Unit, Unit> AddPet { get; }

    /// <summary>Gets the command that removes <see cref="SelectedItem"/>, and the items below it, from its parent.</summary>
    /// <value>
    /// A command that does nothing when no item is selected or when the selected item is at the top level.
    /// </value>
    public ReactiveCommand<Unit, Unit> Remove { get; }

    /// <summary>Gets the command that collapses <see cref="SelectedItem"/> and every parent above it.</summary>
    /// <value>
    /// A command that does nothing when no item is selected.
    /// </value>
    public ReactiveCommand<Unit, Unit> Collapse { get; }

    /// <summary>Gets the command that expands <see cref="SelectedItem"/> and every parent above it.</summary>
    /// <value>
    /// A command that does nothing when no item is selected.
    /// </value>
    public ReactiveCommand<Unit, Unit> Expand { get; }

    /// <summary>Gets or sets the name that <see cref="AddPerson"/> gives to the next person.</summary>
    /// <value>
    /// The name entered for the new person, or <see langword="null"/> if no name has been set.
    /// </value>
    public string? NewName
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets or sets the name that <see cref="AddPet"/> gives to the next pet.</summary>
    /// <value>
    /// The name entered for the new pet, or <see langword="null"/> if no name has been set.
    /// </value>
    public string? PetName
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets or sets the display name of the tree item that most recently became selected.</summary>
    /// <value>
    /// The name of a person or pet, "NoName" for any other kind of item, or <see langword="null"/> if no name has been set.
    /// </value>
    public string? SelectedElement
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets or sets the display name of the tree item that most recently reported that it is not selected.</summary>
    /// <value>
    /// The name of a person or pet, "NoName" for any other kind of item, or <see langword="null"/> if no name has been set.
    /// An item reports this when its selection is cleared, and also when the view model first starts to watch it.
    /// </value>
    public string? LastSelectedElement
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets or sets the tree item that the commands act on.</summary>
    /// <value>
    /// The selected item, or <see langword="null"/> when no item is selected. The tree view page copies the tree's selection to this property.
    /// </value>
    public ReactiveTreeItem? SelectedItem
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Releases the resources that this view model uses.</summary>
    /// <param name="disposing"><see langword="true"/> to release both managed and unmanaged resources; <see langword="false"/> to release only unmanaged resources.</param>
    /// <remarks>When <paramref name="disposing"/> is <see langword="true"/>, this method disposes the family tree list and the five commands.
    /// It then calls the base class method. Dispose the view model when you have finished with it to free resources promptly.</remarks>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Family.Dispose();
            AddPerson.Dispose();
            AddPet.Dispose();
            Remove.Dispose();
            Collapse.Dispose();
            Expand.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Creates the sample family tree and disposes its people when this view model is disposed.</summary>
    /// <returns>A list that holds the two top-level people of the sample tree.</returns>
    private ReactiveList<ReactiveTreeItem> CreateFamily()
    {
        var cliffordPulman = new Person("Clifford Pulman", [new Pet("Kitty")]);
        _ = cliffordPulman.DisposeWith(Disposables);
        var clifford = new Person("Clifford", [cliffordPulman]);
        _ = clifford.DisposeWith(Disposables);
        var clarencePulman = new Person("Clarence Pulman");
        _ = clarencePulman.DisposeWith(Disposables);
        var clarence = new Person("Clarence", [clarencePulman]);
        _ = clarence.DisposeWith(Disposables);
        return new([clifford, clarence]);
    }
}
