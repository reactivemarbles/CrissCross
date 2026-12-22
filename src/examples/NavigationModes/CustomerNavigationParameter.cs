// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.NavigationModes.Example;

/// <summary>Provides a strongly typed navigation parameter.</summary>
/// <param name="CustomerId">The selected customer identifier.</param>
[System.Diagnostics.DebuggerDisplay("CustomerNavigationParameter: {ToString(),nq}")]
public sealed record CustomerNavigationParameter(string CustomerId);
