// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Disables the content transition when the annotated view is displayed by a routed host.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class DisableAnimationAttribute : Attribute;
