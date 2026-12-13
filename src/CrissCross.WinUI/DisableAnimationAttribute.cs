// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.WinUI;

/// <summary>Disables the content transition when the annotated view is displayed by a routed host.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class DisableAnimationAttribute : Attribute;
