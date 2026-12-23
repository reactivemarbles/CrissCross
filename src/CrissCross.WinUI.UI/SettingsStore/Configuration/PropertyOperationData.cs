// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#else
namespace CrissCross.WinUI.UI.Configuration;
#endif

/// <summary>Describes a property value before the settings store saves or restores it.</summary>
/// <param name="property">The storage name of the tracked property.</param>
/// <param name="value">The property value that the operation will save or restore.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="PropertyOperationData"/> class.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("PropertyOperationData: {Cancel}")]
public sealed class PropertyOperationData(string property, object? value)
{
    /// <summary>Gets the storage name of the tracked property.</summary>
    public string Property { get; } = property;

    /// <summary>Gets the property value that the operation will save or restore.</summary>
    public object? Value { get; } = value;

    /// <summary>Gets or sets a value indicating whether to cancel this property operation.</summary>
    public bool Cancel { get; set; }
}
