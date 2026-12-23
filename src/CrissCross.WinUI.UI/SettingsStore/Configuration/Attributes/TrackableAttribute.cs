// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration.Attributes;
#else
namespace CrissCross.WinUI.UI.Configuration.Attributes;
#endif

/// <summary>Represents TrackableAttribute.</summary>
/// <seealso cref="Attribute" />
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class TrackableAttribute : Attribute
{}
