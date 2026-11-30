// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Imaging;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Gallery.ViewModels;

/// <summary>
/// Represents a person in the gallery tree view examples.
/// A person has a display name, an image icon and optional child tree items.
/// </summary>
/// <seealso cref="ReactiveTreeItem" />
public class Person : ReactiveTreeItem
{
    /// <summary>The height and width of the person icon, in WPF device-independent units (1/96 inch).</summary>
    private const int IconSize = 20;

    /// <summary>Initializes a new instance of the <see cref="Person"/> class. The person has no child items.</summary>
    /// <param name="name">The display name of the person. It may be <see langword="null"/>.</param>
    public Person(string? name)
        : this(name, []) { }

    /// <summary>Initializes a new instance of the <see cref="Person"/> class. The person starts with the supplied child items.</summary>
    /// <param name="name">The display name of the person. It may be <see langword="null"/>.</param>
    /// <param name="children">The tree items to add under this person. Pass an empty sequence for no child items.</param>
    public Person(string? name, IEnumerable<ReactiveTreeItem> children)
        : base(children)
    {
        DisplayName = name;
        Icon = new ImageIcon
        {
            Height = IconSize,
            Width = IconSize,
            Source = new BitmapImage(
                new Uri(
                    "pack://application:,,,/CrissCross.WPF.UI.Gallery;component/"
                        + "Assets/ControlImages/AnimatedIcon.png")),
        };
    }

    /// <summary>Gets the view model for this tree item.</summary>
    /// <value>
    /// This <see cref="Person"/> instance.
    /// </value>
    public override object ViewModel => this;
}
