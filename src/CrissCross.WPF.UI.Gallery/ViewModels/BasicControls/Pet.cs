// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Gallery.ViewModels;

/// <summary>Represents a pet in the gallery tree view examples. A pet has a display name.</summary>
/// <seealso cref="ReactiveTreeItem" />
public class Pet : ReactiveTreeItem
{
    /// <summary>Initializes a new instance of the <see cref="Pet"/> class. The pet starts with no child items and no icon.</summary>
    /// <param name="name">The display name of the pet. It may be <see langword="null"/>.</param>
    public Pet(string? name) => DisplayName = name;

    /// <summary>Gets the view model for this tree item.</summary>
    /// <value>
    /// This <see cref="Pet"/> instance.
    /// </value>
    public override object ViewModel => this;
}
