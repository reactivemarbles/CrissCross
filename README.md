<p align="center">
  <img width="160" height="160" alt="CrissCross" src="https://raw.githubusercontent.com/reactivemarbles/CrissCross/main/images/CrissCrossLogoIcon_256.png">
</p>

# CrissCross

[![Build](https://github.com/reactivemarbles/CrissCross/actions/workflows/ci-build.yml/badge.svg)](https://github.com/reactivemarbles/CrissCross/actions/workflows/ci-build.yml)
[![NuGet](https://img.shields.io/nuget/v/CrissCross.svg)](https://www.nuget.org/packages/CrissCross/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/reactivemarbles/CrissCross/blob/main/LICENSE)

CrissCross is a toolkit for building ReactiveUI apps on Avalonia, WPF, .NET MAUI, WinUI 3, and WinForms. It gives you a common way to register views, navigate between view models, and manage what happens when a view opens or closes. The UI and plot packages add themed controls and live charts.

## Pick a package

| I want to… | Install |
| --- | --- |
| Share navigation and state between platform projects | [CrissCross](https://www.nuget.org/packages/CrissCross/) |
| Host navigation in an Avalonia app | [CrissCross.Avalonia](https://www.nuget.org/packages/CrissCross.Avalonia/) |
| Host navigation in a WPF app | [CrissCross.WPF](https://www.nuget.org/packages/CrissCross.WPF/) |
| Host navigation in a MAUI Shell app | [CrissCross.MAUI](https://www.nuget.org/packages/CrissCross.MAUI/) |
| Host navigation in a WinUI 3 app | [CrissCross.WinUI](./docs/UsageGuide.md#crisscrosswinui) |
| Host navigation in a System.Reactive WinUI 3 app | [CrissCross.WinUI.Reactive](./docs/UsageGuide.md#crisscrosswinui) |
| Host navigation in a WinForms app | [CrissCross.WinForms](https://www.nuget.org/packages/CrissCross.WinForms/) |
| Add themed controls or live charts | Choose a platform's `.UI` or `.Plot` package in the [package guide](https://github.com/reactivemarbles/CrissCross/blob/main/docs/UsageGuide.md#package-installation). |

For example, in your Avalonia app folder:

```sh
dotnet add package CrissCross.Avalonia
```

Use the packages ending in `.Reactive` if your app uses the System.Reactive-based ReactiveUI packages. Keep all CrissCross packages in your app on the same dependency family.

## Start building

- [Set up ReactiveUI and register your views](https://github.com/reactivemarbles/CrissCross/blob/main/docs/UsageGuide.md#reactiveui-startup).
- [Run a sample app or explore a UI gallery](https://github.com/reactivemarbles/CrissCross/tree/main/src/examples).
- [Check supported target frameworks](https://github.com/reactivemarbles/CrissCross/blob/main/docs/UsageGuide.md#target-frameworks).

CrissCross is [MIT licensed](https://github.com/reactivemarbles/CrissCross/blob/main/LICENSE). See the [third-party notices](https://github.com/reactivemarbles/CrissCross/blob/main/LICENSE_THIRDPARTY) for included code and assets.
