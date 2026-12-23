// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Metadata;

#if REACTIVELIST_REACTIVE
[assembly: InternalsVisibleTo("CrissCross.Avalonia.UI.Reactive.Tests")]
[assembly: XmlnsDefinition(
    "https://github.com/reactivemarbles/CrissCross.Avalonia.UI",
    "CrissCross.Reactive.Avalonia.UI")]
[assembly: XmlnsDefinition(
    "https://github.com/reactivemarbles/CrissCross.Avalonia.UI",
    "CrissCross.Reactive.Avalonia.UI.Controls")]
[assembly: XmlnsDefinition(
    "https://github.com/reactivemarbles/CrissCross.Avalonia.UI",
    "CrissCross.Reactive.Avalonia.UI.Appearance")]
#else
[assembly: InternalsVisibleTo("CrissCross.Avalonia.UI.Tests")]
[assembly: XmlnsDefinition("https://github.com/reactivemarbles/CrissCross.Avalonia.UI", "CrissCross.Avalonia.UI")]
[assembly: XmlnsDefinition(
    "https://github.com/reactivemarbles/CrissCross.Avalonia.UI",
    "CrissCross.Avalonia.UI.Controls")]
[assembly: XmlnsDefinition(
    "https://github.com/reactivemarbles/CrissCross.Avalonia.UI",
    "CrissCross.Avalonia.UI.Appearance")]
#endif
