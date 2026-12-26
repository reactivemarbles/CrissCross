// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

global using System.ComponentModel;
global using System.Diagnostics;
global using System.Diagnostics.CodeAnalysis;
global using System.Globalization;
global using System.Linq.Expressions;
global using System.Net;
global using System.Reflection;
global using System.Runtime.CompilerServices;
global using System.Text;
global using Microsoft.UI.Dispatching;
global using Microsoft.UI.Xaml;
global using Microsoft.UI.Xaml.Media;
#if REACTIVELIST_REACTIVE
global using CrissCross.Reactive.WinUI.UI.Appearance;
global using CrissCross.Reactive.WinUI.UI.Configuration;
global using CrissCross.Reactive.WinUI.UI.Configuration.Attributes;
global using CrissCross.Reactive.WinUI.UI.Controls;
global using CrissCross.Reactive.WinUI.UI.Hardware;
global using CrissCross.Reactive.WinUI.UI.Interop;
global using CrissCross.Reactive.WinUI.UI.Storage;
global using CrissCross.Reactive.WinUI.UI.TaskBar;
#else
global using CrissCross.WinUI.UI.Appearance;
global using CrissCross.WinUI.UI.Configuration;
global using CrissCross.WinUI.UI.Configuration.Attributes;
global using CrissCross.WinUI.UI.Controls;
global using CrissCross.WinUI.UI.Hardware;
global using CrissCross.WinUI.UI.Interop;
global using CrissCross.WinUI.UI.Storage;
global using CrissCross.WinUI.UI.TaskBar;
#endif
#if REACTIVELIST_REACTIVE
global using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
#else
global using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
#endif
global using Binding = Microsoft.UI.Xaml.Data.Binding;
global using Color = Windows.UI.Color;
global using Colors = Microsoft.UI.Colors;
global using ContentDialogButton = Microsoft.UI.Xaml.Controls.ContentDialogButton;
global using IconElement = Microsoft.UI.Xaml.Controls.IconElement;
global using IconSource = Microsoft.UI.Xaml.Controls.IconSource;
global using Point = Windows.Foundation.Point;
global using Rect = Windows.Foundation.Rect;
global using Size = Windows.Foundation.Size;
global using Window = Microsoft.UI.Xaml.Window;
