<div align="center">

<a href="https://github.com/reactiveui/CrissCross"><img src="https://raw.githubusercontent.com/reactiveui/CrissCross/main/images/CrissCrossLogoIcon_256.png" alt="CrissCross" width="128"></a>

# CrissCross

**View model navigation, themed controls and live charts for ReactiveUI apps on WPF, WinForms, WinUI, Avalonia and MAUI.**

[![Build](https://img.shields.io/github/actions/workflow/status/reactiveui/CrissCross/ci-build.yml?branch=main&label=build&logo=githubactions&logoColor=white)](https://github.com/reactiveui/CrissCross/actions/workflows/ci-build.yml)
[![Coverage](https://img.shields.io/codecov/c/github/reactiveui/CrissCross?label=coverage&logo=codecov&logoColor=white)](https://codecov.io/gh/reactiveui/CrissCross)
[![NuGet](https://img.shields.io/nuget/v/CrissCross?label=nuget&logo=nuget&logoColor=white&color=004880)](https://www.nuget.org/packages?q=CrissCross)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/reactiveui/CrissCross/blob/main/LICENSE)
[![Discussions](https://img.shields.io/badge/discussions-ask%20a%20question-8A2BE2?logo=github&logoColor=white)](https://github.com/reactiveui/CrissCross/discussions)

</div>

CrissCross moves an app between screens by view model instead of by view.
A view model asks to go to another view model.
CrissCross finds the matching view, shows it, and keeps the history so the user can go back.

The same navigation code runs on every supported UI framework, so view models can live in a shared project.
CrissCross also provides:

- **Navigation events.** A view or view model can run code when navigation starts, arrives or leaves, and can cancel it.
- **Several navigation hosts.** A navigation host is the area of a window that shows the current view. An app can have more than one, each with its own name and history.
- **Shared state models** for paging, search, filters, validation and steppers.
- **Themed controls** for WPF, Avalonia and MAUI.
- **Live charts** for WPF, Avalonia and MAUI, fed by observables.

## Contents

- [Install](#install)
- [Quick start](#quick-start)
- [Packages](#packages)
- [Documentation](#documentation)
- [Supported platforms](#supported-platforms)
- [Building and testing](#building-and-testing)
- [Contribute](#contribute)

## Install

Each app needs the navigation package for its UI framework.
This example is for WPF:

```bash
dotnet add package CrissCross.WPF
```

For WinForms, Avalonia or MAUI, replace `WPF` with `WinForms`, `Avalonia` or `MAUI`.
The WinUI packages are not on NuGet yet, so [build them from source](https://github.com/reactiveui/CrissCross/blob/main/docs/UsageGuide.md#crisscrosswinui).
Keep every CrissCross package in an app on the same version.

## Quick start

This WPF app opens one view in its main window and has a back button.

First, set up ReactiveUI when the app starts:

```csharp
using System.Windows;
using ReactiveUI.Builder;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
        base.OnStartup(e);
    }
}
```

Next, register each view with its view model.
Call `SetupComplete` once, after the last registration.
It runs any work that view models deferred with `BuildComplete`.

```csharp
using CrissCross;
using ReactiveUI.Binding;
using Splat;

public class MainWindowViewModel : RxObject
{
    public MainWindowViewModel()
    {
        AppLocator.CurrentMutable.RegisterConstant(new MainViewModel());
        AppLocator.CurrentMutable.Register<IViewFor<MainViewModel>>(static () => new MainView());
        AppLocator.CurrentMutable.SetupComplete();
    }
}
```

Make the main window a `NavigationWindow`.
Give it a name, because CrissCross uses the name to find the host:

```xml
<rxNav:NavigationWindow
  x:Class="Contoso.MainWindow"
  xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
  xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
  xmlns:local="clr-namespace:Contoso"
  xmlns:rxNav="https://github.com/reactivemarbles/CrissCross"
  x:Name="mainWindow"
  x:TypeArguments="local:MainWindowViewModel">
  <Button x:Name="NavBack" Height="30" Content="Back" />
</rxNav:NavigationWindow>
```

The `reactivemarbles` address in `xmlns:rxNav` is a fixed identifier, not a link.
It did not change when the project moved to the ReactiveUI organisation, so existing XAML keeps working.

Last, navigate to the first view and connect the back button:

```csharp
using CrissCross;
using ReactiveUI;

public partial class MainWindow
{
    public MainWindow()
    {
        InitializeComponent();
        _ = this.WhenActivated(d =>
        {
            var navigateBack = ReactiveCommand.Create(() => this.NavigateBack(), this.CanNavigateBack());
            NavBack.Command = navigateBack;
            _ = navigateBack.DisposeWith(d);
            this.NavigateToView(new NavigationKeyRequest<MainViewModel>());
        });
    }
}
```

The [WPF sample](https://github.com/reactiveui/CrissCross/tree/main/src/examples/CrissCross.WPF.Test) is a complete app built this way, with two windows and three navigation hosts.
The [examples folder](https://github.com/reactiveui/CrissCross/tree/main/src/examples) has a sample for each framework and galleries of the themed controls.

## Packages

| Package | Purpose |
| --- | --- |
| [CrissCross](https://www.nuget.org/packages/CrissCross/) | Navigation contracts, `RxObject` and the shared state models. Reference this from shared view model projects. |
| [CrissCross.WPF](https://www.nuget.org/packages/CrissCross.WPF/) | Navigation window and host for WPF. |
| [CrissCross.WinForms](https://www.nuget.org/packages/CrissCross.WinForms/) | Navigation form and host for WinForms. |
| [CrissCross.WinUI](https://github.com/reactiveui/CrissCross/blob/main/docs/UsageGuide.md#crisscrosswinui) | Navigation window, shell and host for WinUI 3. Not on NuGet yet. |
| [CrissCross.WinUI.UI](https://github.com/reactiveui/CrissCross/blob/main/docs/UsageGuide.md#crisscrosswinuiui) | Themed controls for WinUI 3. Not on NuGet yet. |
| [CrissCross.Avalonia](https://www.nuget.org/packages/CrissCross.Avalonia/) | Navigation window and host for Avalonia. |
| [CrissCross.MAUI](https://www.nuget.org/packages/CrissCross.MAUI/) | Navigation host for MAUI Shell. |
| [CrissCross.WPF.UI](https://www.nuget.org/packages/CrissCross.WPF.UI/), [CrissCross.Avalonia.UI](https://www.nuget.org/packages/CrissCross.Avalonia.UI/), [CrissCross.Maui.UI](https://www.nuget.org/packages/CrissCross.Maui.UI/) | Themed controls. |
| [CrissCross.WPF.Plot](https://www.nuget.org/packages/CrissCross.WPF.Plot/), [CrissCross.Avalonia.Plot](https://www.nuget.org/packages/CrissCross.Avalonia.Plot/), [CrissCross.Maui.Plot](https://www.nuget.org/packages/CrissCross.Maui.Plot/) | Live charts fed by observables. |
| [CrissCross.Plot.Core](https://www.nuget.org/packages/CrissCross.Plot.Core/) | The plotting engine the chart packages use. It can also draw plots to image files. |
| [CrissCross.WPF.WebView2](https://www.nuget.org/packages/CrissCross.WPF.WebView2/) | A WebView2 control that WPF content can sit on top of. |

Every package except `CrissCross.Plot.Core` also has a `.Reactive` version.
A `.Reactive` package is for apps that use the `System.Reactive` builds of ReactiveUI, the `ReactiveUI.*.Reactive` packages.
It has the same API under a `CrissCross.Reactive.*` namespace.
Do not mix the two versions in one app.

## Documentation

| Topic | Guide |
| --- | --- |
| Set-up on each framework | [ReactiveUI startup](https://github.com/reactiveui/CrissCross/blob/main/docs/UsageGuide.md#reactiveui-startup) |
| Navigation, state models and controls | [Usage guide](https://github.com/reactiveui/CrissCross/blob/main/docs/UsageGuide.md) |
| Avalonia rich text box | [AvaloniaRichTextBox.md](https://github.com/reactiveui/CrissCross/blob/main/docs/AvaloniaRichTextBox.md) |
| Streaming data into WPF charts | [reactive-wpf-plot-streams.md](https://github.com/reactiveui/CrissCross/blob/main/docs/reactive-wpf-plot-streams.md) |
| Theme colours | [semantic-theme-palette.md](https://github.com/reactiveui/CrissCross/blob/main/docs/semantic-theme-palette.md) |
| Upgrading navigation code | [navigation-property-migration.md](https://github.com/reactiveui/CrissCross/blob/main/docs/navigation-property-migration.md) |

## Supported platforms

| Packages | Target frameworks |
| --- | --- |
| Core | `net47` to `net481`, `net10.0`, `net11.0`, and their Windows variants |
| WPF, WinForms, WPF controls | `net47` to `net481`, `net10.0-windows`, `net11.0-windows`, `net10.0-windows10.0.19041.0`, `net11.0-windows10.0.19041.0` |
| WPF WebView2 | `net47` to `net481`, `net10.0-windows`, `net11.0-windows` |
| WPF charts | `net47` to `net481`, `net10.0-windows10.0.19041.0`, `net11.0-windows10.0.19041.0` |
| Plotting engine | `net47` to `net481`, `net10.0`, `net11.0` |
| WinUI | `net10.0-windows10.0.19041.0`, `net11.0-windows10.0.19041.0` |
| Avalonia navigation, controls and charts | `net10.0`, `net11.0` |
| MAUI navigation and controls | `net10.0` and `net11.0`, each with Android, iOS, tvOS, Mac Catalyst, macOS and Windows |
| MAUI charts | `net10.0` and `net11.0`, each with Android, iOS, Mac Catalyst and Windows |

## Building and testing

Run builds and tests from the `src` folder.
The .NET SDK then picks up `src/global.json` and Microsoft.Testing.Platform.

```bash
cd src
dotnet workload restore CrissCross.slnx
dotnet build CrissCross.slnx -c Release
dotnet test --project tests/CrissCross.Tests/CrissCross.Tests.csproj -c Release
```

The solution builds on Linux and Windows.
The iOS example is a separate build that needs the iOS workload.
Tests that load WPF, WinForms or WinUI run only on Windows.
The benchmarks are in `src/benchmarks`.
[AGENTS.md](https://github.com/reactiveui/CrissCross/blob/main/AGENTS.md) sets out the coding, testing and performance rules.

## Core team

<table>
  <tbody>
    <tr>
      <td align="center" valign="top">
        <img width="100" height="100" src="https://github.com/ChrisPulman.png?s=150" alt="Chris Pulman">
        <br>
        <a href="https://github.com/ChrisPulman">Chris Pulman</a>
        <p>London, UK</p>
      </td>
      <td align="center" valign="top">
        <img width="100" height="100" src="https://github.com/glennawatson.png?s=150" alt="Glenn Watson">
        <br>
        <a href="https://github.com/glennawatson">Glenn Watson</a>
        <p>Melbourne, Australia</p>
      </td>
    </tr>
  </tbody>
</table>

## Contribute

CrissCross is part of [ReactiveUI](https://github.com/reactiveui).
It is released under the [MIT license](https://github.com/reactiveui/CrissCross/blob/main/LICENSE).
The [third-party notices](https://github.com/reactiveui/CrissCross/blob/main/LICENSE_THIRDPARTY) cover included code and assets.
We welcome contributions of every size, from bug reports and documentation to features and tests.

- **Questions:** ask in [GitHub Discussions](https://github.com/reactiveui/CrissCross/discussions).
- **Bugs and feature requests:** open a [GitHub issue](https://github.com/reactiveui/CrissCross/issues/new/choose).
- **Larger changes:** open an issue or discussion first, so we can agree on the approach before you start.
- **Contributor guide:** read [reactiveui.net/contribute](https://www.reactiveui.net/contribute/) for [building and testing](https://www.reactiveui.net/contribute/building-and-testing/) and [pull requests](https://www.reactiveui.net/contribute/pull-requests/).

### Coding standards

Every pull request must meet these standards.
The build checks most of them.

- Follow the [ReactiveUI C# style guide](https://www.reactiveui.net/contribute/software-style-guide/code-style/).
- The `.editorconfig` and the StyleSharp, PerformanceSharp and SecuritySharp analyzers run on every build. Fix each finding in the code. Do not suppress it or relax the `.editorconfig`.
- Add tests for every bug fix and new feature.
- Document public APIs with XML documentation comments.
- Write commit messages in the [Conventional Commits](https://www.reactiveui.net/contribute/software-style-guide/commit-message-convention/) format.
- Follow the [Code of Conduct](https://www.reactiveui.net/code-of-conduct/).

### Support the project

- Sponsor the maintainers on GitHub Sponsors: [reactivemarbles](https://github.com/sponsors/reactivemarbles), [glennawatson](https://github.com/sponsors/glennawatson) and [chrispulman](https://github.com/sponsors/chrispulman).
- Ask your employer to support open source, for example with the [balanced employee IP agreement](https://github.com/github/balanced-employee-ip-agreement).
