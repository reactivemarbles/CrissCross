// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.UI.Configuration.Attributes;

/// <summary>Marks an event that ends tracking, as the WPF package's attribute of this name does.</summary>
[AttributeUsage(AttributeTargets.Event)]
internal sealed class StopTrackingOnAttribute : Attribute;
