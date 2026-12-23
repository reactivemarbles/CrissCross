# AGENTS.md

Rules for coding agents working in `CrissCross`. Every rule here is mandatory unless it says otherwise.

## Repository

View model navigation, themed controls and live charts for ReactiveUI apps on WPF, WinForms, WinUI, Avalonia and MAUI.

| Path | Contents |
| --- | --- |
| `src/CrissCross.slnx` | The only solution. Run every `dotnet` command from `src/`. |
| `src/CrissCross` | Platform-neutral core: navigation, `RxObject` and the shared state models. No UI framework types. |
| `src/CrissCross.WPF`, `.WinForms`, `.WinUI`, `.Avalonia`, `.MAUI` | Navigation hosts and windows for each UI framework. |
| `src/CrissCross.WPF.UI`, `.WinUI.UI`, `.Avalonia.UI`, `.Maui.UI` | Themed controls. |
| `src/WinUiMarkup.targets` | Merges the XAML in `CrissCross.WinUI.UI` into the `Themes/Generic.xaml` of each WinUI package. Add styles as `Controls/<Name>/<Name>.xaml`; never write a `Generic.xaml` by hand. |
| `src/CrissCross.Plot.Core` | Plotting engine. Namespace `CrissCross.Plot`. |
| `src/CrissCross.Plot.Shared` | Shared project that the WPF, Avalonia and MAUI chart packages compile in. It selects a namespace with `PLOT_AVALONIA` and `PLOT_MAUI`. |
| `src/*.Reactive` | `System.Reactive` variants. They link the source of their sibling and define `REACTIVE_SHIM` and `REACTIVELIST_REACTIVE`; every edit must compile in both modes. |
| `src/Polyfills` | .NET Framework polyfills, wired by `Polyfills.props`. |
| `src/CrissCross.SourceGenerators` | Source generators that replace reflection: named color tables in `CrissCross.Plot.Core`, and settings accessors in users' projects. It ships inside the `CrissCross.WPF.UI` and `CrissCross.WinUI.UI` packages, and builds against the oldest compiler that can use them. |
| `src/CrissCross.WPF.UI.SymbolGenerator` | Source generator for the WPF and WinUI symbol fonts. |
| `src/tests` | TUnit test projects on Microsoft Testing Platform. |
| `src/benchmarks` | BenchmarkDotNet suites. |
| `src/examples` | Sample apps and galleries. Not shipped, excluded from coverage. |

Use the `CrissCross*Targets` properties from `src/Directory.Build.props`; never hard-code a target framework list. Windows targets build on every OS through `EnableWindowsTargeting`. Apple targets need Windows or macOS.

## Set-up

- .NET 11 SDK. Add the .NET 10 runtime to run the `net10.0` tests.
- Android builds need SDK platforms 36 and 37. Set `ANDROID_HOME`.
- Use a full clone. MinVer reads the version from git history.

## Commands

```bash
cd src
dotnet workload restore CrissCross.slnx
dotnet restore CrissCross.slnx -p:Configuration=Release
dotnet build CrissCross.slnx -c Release --no-restore
dotnet test --project tests/CrissCross.Tests/CrissCross.Tests.csproj -c Release
dotnet test --project tests/CrissCross.Tests/CrissCross.Tests.csproj -c Release -- --treenode-filter "/*/*/NavigationRegistryTests/*"
dotnet test --project <test project> -c Release --coverage --coverage-output-format cobertura
dotnet run -c Release --project benchmarks/<benchmark project> -f net11.0 -- --filter "*"
```

Restore with `-p:Configuration=Release`, because the solution leaves the iOS example out of Release builds only. Never pass `--no-build` to `dotnet test`. Runner flags go after `--`. Do not run `dotnet test` on the solution; its example apps include device targets.

Tests that load WPF, WinForms or WinUI compile everywhere but run only on Windows.

## Hard rules

- **Analyzers are the gate.** StyleSharp, PerformanceSharp, SecuritySharp, Roslynator and the .NET analyzers run on every build. Never add `NoWarn`, `#pragma warning disable`, `[SuppressMessage]`, `GlobalSuppressions` or a weaker `.editorconfig` severity. Fix the code. Remove an existing suppression when you touch the code it covers.
- **No production friend assemblies.** `InternalsVisibleTo` may name test and benchmark assemblies only. Share behaviour between packages through a public contract in `CrissCross`.
- **Guards and locks.** Use `ArgumentExceptionHelper`, `ArgumentOutOfRangeExceptionHelper` and `ObjectDisposedExceptionHelper`; they bind to the BCL on modern .NET and to `src/Polyfills` on .NET Framework. Lock on a `private readonly Lock _gate = new();` field (`System.Threading.Lock` on .NET 10 and later, `object` on .NET Framework). No `#if` at call sites for either.
- **Target-specific code.** Put a .NET 10 or 11 fast path and its .NET Framework fallback in one helper class. Callers never contain the `#if`.
- **XAML namespaces are a public contract.** The `https://github.com/reactivemarbles/CrissCross*` addresses in `XmlnsDefinition` attributes are identifiers in users' markup. Never change them.
- **Cross-platform.** No platform-only packages or unguarded `[SupportedOSPlatform]` APIs outside the platform packages.
- **Async.** No `.Result`, `.Wait()`, `GetAwaiter().GetResult()` or `Thread.Sleep`. Pass `CancellationToken` explicitly.
- **Schedulers.** Use `RxSchedulers`. `RxApp` no longer exists.
- **Scripts.** Automation is a C# file-based app (`dotnet run --file file.cs`). Scratch output lives in `~/.cache`, never in the repository.
- **No empty files.** Delete a file instead of leaving it empty.

## Types and data

- Data carriers are `record` or `readonly record struct`. Classes are `sealed` unless a UI framework or a user needs to derive from them.
- Hard-to-test logic moves into an `internal static` method that takes its inputs as parameters, so tests can call it directly.
- Keep `net10.0` and `net11.0` trim and AOT clean. Prefer typed or source-generated code to reflection.

## Performance

- Skip work first: argument and disposal checks, then empty and no-op early exits, then the real work. Never allocate before an early exit.
- No LINQ, `Regex`, `yield return` or closures on hot paths. Lambdas are `static` where they can be.
- One dictionary lookup per operation. Pass `StringComparer.Ordinal` for string keys. Frozen collections are banned.
- Every allocation-sensitive path has a `[MemoryDiagnoser]` benchmark. Look at allocations first, then time.
- Never claim a speed-up from reading code. Profiles find causes; only clean BenchmarkDotNet runs count as evidence.

## Tests

- TUnit on Microsoft Testing Platform. Every test is `async Task`, awaits every assertion, and has an XML `<summary>` (plus `<param>` and `<returns>`).
- Test classes are named `<ClassUnderTest>Tests`. Name tests after behaviour, never after the chore (`Coverage`, `Fix`, `New`).
- Public APIs also have CsCheck property tests, named `<ClassUnderTest>PropertyTests`.
- Wait on observable conditions with bounded timeouts; never `Task.Delay` and hope.
- The goal is 100% line and branch coverage of shipping code. Code that cannot run in a test process is kept as small as possible and marked `[ExcludeFromCodeCoverage(Justification = "...")]` with the concrete reason.

## Pull requests

One PR per piece of work, one commit unless asked otherwise, Conventional Commit messages, no AI attribution. Update `README.md` and `docs/UsageGuide.md` when public behaviour changes.
