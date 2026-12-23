// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.UI.Gallery.ViewModels;

/// <summary>Describes the concrete gallery page or application host that covers a control family.</summary>
/// <param name="Family">The public control family name.</param>
/// <param name="Example">The discoverable gallery page or host name.</param>
/// <param name="Notes">The topology or composition note for the example.</param>
[System.Diagnostics.DebuggerDisplay("ControlCoverageItem: {ToString(),nq}")]
public sealed record ControlCoverageItem(string Family, string Example, string Notes);
