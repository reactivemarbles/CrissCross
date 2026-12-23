// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Items range. Based on <see href="https://github.com/sbaeumlisberger/VirtualizingWrapPanel"/>.</summary>
[System.Diagnostics.DebuggerDisplay("ItemRange: {StartIndex}")]
public readonly record struct ItemRange
{
    /// <summary>Initializes a new instance of the <see cref="ItemRange"/> struct.</summary>
    /// <param name="startIndex">The start index.</param>
    /// <param name="endIndex">The end index.</param>
    public ItemRange(int startIndex, int endIndex)
        : this()
    {
        StartIndex = startIndex;
        EndIndex = endIndex;
    }

    /// <summary>Gets the start index.</summary>
    /// <value>
    /// The start index.
    /// </value>
    public int StartIndex { get; }

    /// <summary>Gets the end index.</summary>
    /// <value>
    /// The end index.
    /// </value>
    public int EndIndex { get; }

    /// <summary>Determines whether this instance contains the object.</summary>
    /// <param name="itemIndex">Index of the item.</param>
    /// <returns>
    ///   <c>true</c> if [contains] [the specified item index]; otherwise, <c>false</c>.
    /// </returns>
    public bool Contains(int itemIndex) => itemIndex >= StartIndex && itemIndex <= EndIndex;
}
