// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration.Attributes;
#else
namespace CrissCross.WPF.UI.Configuration.Attributes;
#endif

/// <summary>Marks the property whose value identifies an object's stored settings.</summary>
/// <param name="namespace">An optional namespace associated with the identifier.</param>
/// <param name="includeType">Whether to request including the target type in the identifier. Defaults to false.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="TrackingIdAttribute"/> class.
/// </remarks>
/// <seealso cref="Attribute" />
[AttributeUsage(AttributeTargets.Property)]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed class TrackingIdAttribute(object? @namespace = null, bool includeType = false) : Attribute
{
    /// <summary>Gets a value indicating whether the attribute requests including the target type in the identifier.</summary>
    public bool IncludeType { get; } = includeType;

    /// <summary>Gets the optional namespace associated with the identifier.</summary>
    public object? Namespace { get; } = @namespace;

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;
}
