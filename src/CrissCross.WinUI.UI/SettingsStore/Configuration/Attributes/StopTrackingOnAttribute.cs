// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration.Attributes;
#else
namespace CrissCross.WinUI.UI.Configuration.Attributes;
#endif

/// <summary>Represents StopTrackingOnAttribute.</summary>
/// <seealso cref="Attribute" />
[AttributeUsage(AttributeTargets.Event)]
public sealed class StopTrackingOnAttribute : Attribute
{}
