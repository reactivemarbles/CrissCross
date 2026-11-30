# CrissCross gallery examples

The gallery/example projects are deterministic manual-QA surfaces and developer documentation for the shared CrissCross runtime plus platform UI packages.

## Projects

- `src/examples/CrissCross.WPF.UI.Gallery/CrissCross.WPF.UI.Gallery.csproj`
  - Windows desktop WPF gallery.
  - Demonstrates ViewModel-based navigation through `NavigationVMLeft` and registered `IViewFor<TViewModel>` mappings.
  - Demonstrates View-based navigation through the breadcrumb/navigation window APIs already used by the gallery shell.
  - Includes the `FeaturePlaygroundView` page for new shared controls, async reactive commands, activation/disposal, and shared WPF styles/themes.
  - Includes a navigable `ControlCatalogView` that instantiates the remaining safely constructible public WPF controls. It intentionally excludes windows/window chrome, navigation hosts that own a shell, resource dictionaries, event arguments, converters, parser/decoder types, template settings, and abstract/helper base types.
- `src/examples/CrissCross.Avalonia.UI.Gallery/CrissCross.Avalonia.UI.Gallery.csproj`
  - Cross-platform Avalonia desktop gallery.
  - Demonstrates `NavigationWindow<MainViewModel>` hosting, ViewModel-based navigation commands, ReactiveUI view location, and the same feature playground concepts.
- `src/examples/CrissCross.MAUI.Test/CrissCross.MAUI.Example.csproj`
  - MAUI example app extended with a `ControlsGalleryView` page.
  - Demonstrates MAUI UI controls, `CrissCrossMauiUi.xaml` shared resources, touch-first layout, platform-specific behavior notes, and navigation from the existing main page.

## Feature coverage

The WPF, Avalonia, and MAUI examples cover:

- ViewModel-based navigation from shell/menu commands into registered pages.
- View-based navigation surfaces via WPF breadcrumb/navigation-window APIs and Avalonia `NavigationWindow` hosting.
- New controls: `CommandButton`, `BusyOverlay`, `SearchBox`, `FilterBar`, `DataPager`, `DateTimeRangePicker`, `SegmentedControl`, `Stepper`, and `ThemeSwitcher` where each platform package supports them.
- Shared styles/themes through WPF `ControlsDictionary`/`ThemesDictionary`, Avalonia style includes, and MAUI `CrissCrossMauiUi.xaml` resources.
- async reactive commands using `ReactiveCommand.CreateFromTask` with deterministic delays and no network dependency.
- activation/disposal via `WhenNavigatedTo` plus disposable observable activity, and view `WhenActivated` patterns.
- platform-specific behavior notes in each playground view model.
- RichTextBox gallery coverage in the Avalonia Input page: representative formatted content, formatting toolbar/actions, context menu discovery, text/image drag-drop instructions, text/image copy-paste workflow, edit/display mode switching, and serialization/import/export samples.
- WPF Control Catalog coverage: status/container controls (`AlarmBanner`, `Badge`, `Card`, `InfoBar`, `Snackbar`), input/command controls (`AutoSuggestBox`, `Chip`, `CommandButton`, `NumberBox`, `SplitButton`), data/navigation controls (`DataGrid`, `DataPager`, `NavigationView`, `TreeGrid`, virtualized lists), and media/indicator controls (`CircularGauge`, icons, `PersonPicture`, `ProgressRing`, `RichTextBox`, `ThemeSwitcher`). Each entry is hosted with dynamic theme resources only and the catalog exposes a reactive refresh command for an interactive smoke check.

## Build and run from WSL

Use Windows `dotnet` from WSL for repository validation:

```bash
cd /mnt/c/Projects/GitHub/ReactiveMarbles/CrissCross/src
"/mnt/c/Program Files/dotnet/dotnet.exe" restore CrissCross.slnx
"/mnt/c/Program Files/dotnet/dotnet.exe" build CrissCross.slnx -c Release
"/mnt/c/Program Files/dotnet/dotnet.exe" test --solution CrissCross.slnx -c Release
```

Run individual galleries:

```bash
cd /mnt/c/Projects/GitHub/ReactiveMarbles/CrissCross/src
"/mnt/c/Program Files/dotnet/dotnet.exe" run --project examples/CrissCross.WPF.UI.Gallery/CrissCross.WPF.UI.Gallery.csproj -c Release -f net11.0-windows10.0.19041.0
"/mnt/c/Program Files/dotnet/dotnet.exe" run --project examples/CrissCross.Avalonia.UI.Gallery/CrissCross.Avalonia.UI.Gallery.csproj -c Release -f net11.0
"/mnt/c/Program Files/dotnet/dotnet.exe" build examples/CrissCross.MAUI.Test/CrissCross.MAUI.Example.csproj -c Release -f net11.0-windows10.0.19041.0
```

The MAUI Android target requires installed Android workloads/emulator/device. The Windows target is the deterministic validation path on this development machine.

## Manual QA checklist

1. Open each gallery and navigate to the reactive feature playground.
2. Run the async import command and verify command state/progress and busy overlay changes.
3. Edit search text, submit search, clear filters, and page through deterministic data state.
4. Change segmented selection and stepper state.
5. Change theme selection and inspect platform-specific theme behavior.
6. Navigate away and back to verify activation/disposal logging resets without duplicate timers.
7. In the Avalonia Input page RichTextBox gallery, verify the formatting toolbar/actions, right-click context menu, text/image clipboard paste, text/image drag/drop sample buttons, serialization/import/export buttons, and edit/display mode switch.
8. In the WPF Control Catalog, switch the shell theme, confirm all catalog sections remain readable, and use **Refresh catalog status** to verify the reactive command path.
