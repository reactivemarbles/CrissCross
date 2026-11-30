// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CrissCross.Maui.UI;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using ReactiveUI;

namespace CrissCross.MAUI.Test;

/// <summary>Reactive manual-QA view model for the gallery feature playground.</summary>
[System.Diagnostics.DebuggerDisplay("ControlsGalleryViewModel: {RunImportCommand}")]
public sealed class ControlsGalleryViewModel : RxObject
{
    /// <summary>Default sample page index for initial gallery pagination.</summary>
    private const int InitialPageIndex = 1;

    /// <summary>Default sample page index used after refreshing imported data.</summary>
    private const int RefreshedPageIndex = 0;

    /// <summary>Default number of sample rows displayed by the pager.</summary>
    private const int SamplePageSize = 10;

    /// <summary>Total number of rows in the deterministic sample data set.</summary>
    private const int SampleTotalItemCount = 42;

    /// <summary>Number of matching rows shown after applying the sample search text.</summary>
    private const int FilteredResultCount = 7;

    /// <summary>Activation heartbeat interval in seconds.</summary>
    private const int ActivationHeartbeatSeconds = 5;

    /// <summary>Number of hours included by the default range sample.</summary>
    private const int DefaultRangeHours = -4;

    /// <summary>Initial command progress shown by the busy command sample.</summary>
    private const double ImportStartingProgress = 0.35;

    /// <summary>Artificial import delay for deterministic manual QA feedback.</summary>
    private const int ImportDelayMilliseconds = 250;

    /// <summary>Artificial search delay for deterministic manual QA feedback.</summary>
    private const int SearchDelayMilliseconds = 150;

    /// <summary>Current value of the normal temperature sample, in degrees Celsius.</summary>
    private const double NormalTemperature = 72.4;

    /// <summary>Upper end of the temperature sample scale, in degrees Celsius.</summary>
    private const double TemperatureMaximum = 100;

    /// <summary>Low alarm limit of the temperature sample, in degrees Celsius.</summary>
    private const double TemperatureLowAlarm = 10;

    /// <summary>High alarm limit of the temperature sample, in degrees Celsius.</summary>
    private const double TemperatureHighAlarm = 90;

    /// <summary>Current value of the pressure sample, in bar. It is above the high alarm limit.</summary>
    private const double AlarmPressure = 126.8;

    /// <summary>Upper end of the pressure sample scale, in bar.</summary>
    private const double PressureMaximum = 140;

    /// <summary>High alarm limit of the pressure sample, in bar.</summary>
    private const double PressureHighAlarm = 120;

    /// <summary>Upper end of the flow sample scale, in litres per minute.</summary>
    private const double FlowMaximum = 500;

    /// <summary>Key that identifies the alarms chip.</summary>
    private const string AlarmsChipKey = "alarms";

    /// <summary>Key that identifies the review step.</summary>
    private const string ReviewStepKey = "review";

    /// <summary>Clock that supplies the local time for the sample range and the activation log.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Tracks whether the import command is running. It is created on first use of <see cref="IsOperationRunning"/>.</summary>
    private ObservableAsPropertyHelper<bool>? _isOperationRunning;

    /// <summary>Backing field for <see cref="SearchText"/>. It starts with a sample search.</summary>
    private string? _searchText = "pump alarm";

    /// <summary>Backing field for <see cref="SearchState"/>.</summary>
    private SearchQueryState _searchState;

    /// <summary>Backing field for <see cref="PaginationState"/>.</summary>
    private PaginationState _paginationState;

    /// <summary>Backing field for <see cref="CurrentRange"/>.</summary>
    private DateTimeRange _currentRange;

    /// <summary>Backing field for <see cref="SegmentState"/>.</summary>
    private SegmentedSelectionState _segmentState;

    /// <summary>Backing field for <see cref="ChipGroupState"/>.</summary>
    private ChipGroupState _chipGroupState;

    /// <summary>Backing field for <see cref="StepperState"/>.</summary>
    private StepperState _stepperState;

    /// <summary>Backing field for <see cref="SelectedTheme"/>.</summary>
    private ThemeChoice _selectedTheme;

    /// <summary>Backing field for <see cref="ThemeState"/>.</summary>
    private ThemePreferenceState _themeState;

    /// <summary>Initializes a new instance of the <see cref="ControlsGalleryViewModel"/> class. It uses the system clock.</summary>
    public ControlsGalleryViewModel()
        : this(TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ControlsGalleryViewModel"/> class.</summary>
    /// <param name="timeProvider">The clock that supplies the local time for the sample range and the activation log.</param>
    /// <exception cref="ArgumentNullException"><paramref name="timeProvider"/> is null.</exception>
    public ControlsGalleryViewModel(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        _timeProvider = timeProvider;
        DisplayName = "Reactive feature playground";
        _searchState = CreateSearchState(_searchText, false);
        _paginationState = new(InitialPageIndex, SamplePageSize, SampleTotalItemCount);
        _currentRange = CreateRange(_timeProvider.GetLocalNow());
        _segmentState = new(CreateSegments(), "table");
        _chipGroupState = new(CreateChips(AlarmsChipKey), ChipGroupSelectionMode.Multiple);
        _stepperState = new(CreateSteps(ReviewStepKey), ReviewStepKey, StepperOrientation.Horizontal);
        _themeState = CreateThemeState(_selectedTheme);

        RunImportCommand = ReactiveCommand.CreateFromTask(RunImportAsync);
        SearchCommand = ReactiveCommand.CreateFromTask<string>(SearchAsync);
        ClearSearchCommand = ReactiveCommand.Create(ClearSearch);
        PageRequestCommand = ReactiveCommand.Create<PageRequest>(ApplyPageRequest);
        RangeChangedCommand = ReactiveCommand.Create<DateTimeRange>(ApplyRange);
        SegmentChangedCommand = ReactiveCommand.Create<string>(ApplySegment);
        ChipChangedCommand = ReactiveCommand.Create<string>(ApplyChip);
        StepRequestedCommand = ReactiveCommand.Create<string>(ApplyStep);
        ThemeChangedCommand = ReactiveCommand.Create<ThemeChoice>(ApplyTheme);
    }

    /// <summary>Gets the async command used by the command button and busy overlay demos.</summary>
    public ReactiveCommand<Unit, Unit> RunImportCommand { get; }

    /// <summary>Gets the command that submits the search text and simulates a short search delay.</summary>
    public ReactiveCommand<string, Unit> SearchCommand { get; }

    /// <summary>Gets the command that empties the search text and resets the search state.</summary>
    public ReactiveCommand<Unit, Unit> ClearSearchCommand { get; }

    /// <summary>Gets the command that the DataPager control runs to move to a page or change the page size.</summary>
    public ReactiveCommand<PageRequest, Unit> PageRequestCommand { get; }

    /// <summary>Gets the command that sets the date and time range. A null range resets it to the last four hours.</summary>
    public ReactiveCommand<DateTimeRange, Unit> RangeChangedCommand { get; }

    /// <summary>Gets the command that selects a segment by its key.</summary>
    public ReactiveCommand<string, Unit> SegmentChangedCommand { get; }

    /// <summary>Gets the command that selects a chip by its key.</summary>
    public ReactiveCommand<string, Unit> ChipChangedCommand { get; }

    /// <summary>Gets the command that moves the workflow to the step with the given key.</summary>
    public ReactiveCommand<string, Unit> StepRequestedCommand { get; }

    /// <summary>Gets the command that applies a theme choice to the app and to the CrissCross resources.</summary>
    public ReactiveCommand<ThemeChoice, Unit> ThemeChangedCommand { get; }

    /// <summary>Gets or sets the search text. A new value also rebuilds <see cref="SearchState"/>.</summary>
    public string? SearchText
    {
        get => _searchText;
        set
        {
            if (string.Equals(_searchText, value, StringComparison.Ordinal))
            {
                return;
            }

            _ = this.RaiseAndSetIfChanged(ref _searchText, value);
            SearchState = CreateSearchState(value, false);
        }
    }

    /// <summary>Gets the combined search state: the text, the progress flag, the result count and the sample filters.</summary>
    public SearchQueryState SearchState
    {
        get => _searchState;
        private set => this.RaiseAndSetIfChanged(ref _searchState, value);
    }

    /// <summary>Gets the busy operation in progress, or null when no import is running.</summary>
    public BusyOperation? CurrentOperation
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets a value indicating whether the async import command is executing.</summary>
    public bool IsOperationRunning =>
        (
            _isOperationRunning ??= RunImportCommand.IsExecuting.ToProperty(
                this,
                nameof(IsOperationRunning),
                scheduler: RxSchedulers.MainThreadScheduler)).Value;

    /// <summary>Gets the visual state of the command button, such as executing or succeeded.</summary>
    public CommandButtonState CommandState
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets the import progress as a fraction from 0 to 1, or null before the first import.</summary>
    public double? CommandProgress
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets the current page index, page size and total item count.</summary>
    public PaginationState PaginationState
    {
        get => _paginationState;
        private set => this.RaiseAndSetIfChanged(ref _paginationState, value);
    }

    /// <summary>Gets the current date/time range.</summary>
    public DateTimeRange CurrentRange
    {
        get => _currentRange;
        private set => this.RaiseAndSetIfChanged(ref _currentRange, value);
    }

    /// <summary>Gets the segments of the segmented control and the selected segment key.</summary>
    public SegmentedSelectionState SegmentState
    {
        get => _segmentState;
        private set => this.RaiseAndSetIfChanged(ref _segmentState, value);
    }

    /// <summary>Gets the chips in the chip group and their selection. The group allows multiple selection.</summary>
    public ChipGroupState ChipGroupState
    {
        get => _chipGroupState;
        private set => this.RaiseAndSetIfChanged(ref _chipGroupState, value);
    }

    /// <summary>Gets the workflow steps and the current step shown by the horizontal stepper.</summary>
    public StepperState StepperState
    {
        get => _stepperState;
        private set => this.RaiseAndSetIfChanged(ref _stepperState, value);
    }

    /// <summary>Gets or sets the selected theme. Setting it, even to the same value, rebuilds <see cref="ThemeState"/>.</summary>
    public ThemeChoice SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (_selectedTheme != value)
            {
                _ = this.RaiseAndSetIfChanged(ref _selectedTheme, value);
            }

            ThemeState = CreateThemeState(value);
        }
    }

    /// <summary>Gets the theme choice together with the system theme and high contrast support.</summary>
    public ThemePreferenceState ThemeState
    {
        get => _themeState;
        private set => this.RaiseAndSetIfChanged(ref _themeState, value);
    }

    /// <summary>Gets the sample process value that is within its limits (reactor temperature).</summary>
    public ProcessValueState NormalProcessValue { get; } = new("Reactor temperature", NormalTemperature, "C", 0, TemperatureMaximum, TemperatureLowAlarm, TemperatureHighAlarm);

    /// <summary>Gets the sample process value that is above its high alarm limit (line pressure).</summary>
    public ProcessValueState AlarmProcessValue { get; } = new("Line pressure", AlarmPressure, "bar", 0, PressureMaximum, new ProcessValueOptions { HighAlarmLimit = PressureHighAlarm });

    /// <summary>Gets the sample process value with no reading and bad quality (flow transmitter).</summary>
    public ProcessValueState BadQualityProcessValue { get; } = new("Flow transmitter", null, "L/min", 0, FlowMaximum, new ProcessValueOptions { IsGoodQuality = false });

    /// <summary>Gets a fixed note about what to check by hand on the current platform.</summary>
    public string PlatformNotes { get; } = GetPlatformNotes();

    /// <summary>Gets a message that shows when the page was activated and when it last reported that it is still active.</summary>
    public string ActivationLog
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    } = "Not activated yet.";

    /// <inheritdoc/>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
        ArgumentNullException.ThrowIfNull(e);
        ArgumentNullException.ThrowIfNull(disposables);

        var initialTimestamp = _timeProvider.GetLocalNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        ActivationLog = $"Activated {initialTimestamp} from {e.From?.Name ?? "<cold start>"}.";
        _ = Observable
            .Interval(TimeSpan.FromSeconds(ActivationHeartbeatSeconds), RxSchedulers.TaskpoolScheduler)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ =>
            {
                var heartbeatTimestamp = _timeProvider.GetLocalNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                ActivationLog = $"Still active {heartbeatTimestamp}; dispose this page by navigating away.";
            })
            .DisposeWith(disposables);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _isOperationRunning?.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Gets platform-specific notes for the current device.</summary>
    /// <returns>The platform notes.</returns>
    private static string GetPlatformNotes()
    {
        if (OperatingSystem.IsAndroid())
        {
            return "Android: touch-first layout, Material handlers, compact spacing.";
        }

        if (OperatingSystem.IsWindows())
        {
            return "Windows: desktop windowing with pointer and keyboard QA.";
        }

        return OperatingSystem.IsIOS()
            ? "iOS: safe-area and touch interaction QA."
            : "MAUI: platform-specific handlers are active for the current device.";
    }

    /// <summary>Creates a theme snapshot using the current MAUI requested theme for System.</summary>
    /// <param name="choice">The selected theme choice.</param>
    /// <returns>The theme snapshot.</returns>
    private static ThemePreferenceState CreateThemeState(ThemeChoice choice) =>
        new(choice, GetSystemTheme(), supportsHighContrast: true);

    /// <summary>Gets the current MAUI application theme as a shared concrete theme choice.</summary>
    /// <returns>The current concrete system theme choice.</returns>
    private static ThemeChoice GetSystemTheme() =>
        Application.Current?.RequestedTheme == AppTheme.Dark ? ThemeChoice.Dark : ThemeChoice.Light;

    /// <summary>Maps a shared theme choice to the MAUI app theme override.</summary>
    /// <param name="choice">The selected shared theme choice.</param>
    /// <returns>The MAUI app theme override.</returns>
    private static AppTheme ToApplicationTheme(ThemeChoice choice) => choice switch
    {
        ThemeChoice.Dark => AppTheme.Dark,
        ThemeChoice.Light => AppTheme.Light,
        _ => AppTheme.Unspecified,
    };

    /// <summary>Builds a sample search state with two fixed filters.</summary>
    /// <param name="text">The search text. It may be null. The debounced and submitted copies are trimmed.</param>
    /// <param name="isSearching">Whether a search is in progress.</param>
    /// <returns>The search state. Blank text reports all sample rows, and other text reports a smaller fixed count.</returns>
    private static SearchQueryState CreateSearchState(string? text, bool isSearching) =>
        new(
            text,
            debouncedText: text?.Trim(),
            submittedText: text?.Trim(),
            isSearching: isSearching,
            resultCount: string.IsNullOrWhiteSpace(text) ? SampleTotalItemCount : FilteredResultCount,
            filters:
            (FilterToken[])[
                new FilterToken("area", FilterOperator.Equals, "north", "Area: North"),
                new FilterToken("status", FilterOperator.NotEquals, "closed", "Status: Active"),]);

    /// <summary>Builds a custom range that covers the four hours before the given time.</summary>
    /// <param name="now">The end of the range.</param>
    /// <returns>The range, labelled "Last four hours".</returns>
    private static DateTimeRange CreateRange(DateTimeOffset now) =>
        new(now.AddHours(DefaultRangeHours), now, DateTimeRangePreset.Custom, "Last four hours");

    /// <summary>Builds the sample segments for the segmented control.</summary>
    /// <returns>The table, cards and timeline segments.</returns>
    private static SegmentItem[] CreateSegments() =>
        [new SegmentItem("table", "Table"), new SegmentItem("cards", "Cards"), new SegmentItem("timeline", "Timeline")];

    /// <summary>Builds the sample chips and marks the chip with the given key as selected.</summary>
    /// <param name="selectedKey">The key of the chip to select. An unknown key selects no chip.</param>
    /// <returns>The alarms, events and quality chips.</returns>
    private static ChipModel[] CreateChips(string selectedKey) =>
        [
            new ChipModel(AlarmsChipKey, "Alarms", new ChipModelOptions { IsSelected = selectedKey == AlarmsChipKey }),
            new ChipModel("events", "Events", new ChipModelOptions { IsSelected = selectedKey == "events" }),
            new ChipModel("quality", "Quality", new ChipModelOptions { IsSelected = selectedKey == "quality" }),];

    /// <summary>Builds the sample workflow steps for the given current step.</summary>
    /// <param name="currentKey">The key of the current step. The publish step may be entered only when this is the review step.</param>
    /// <returns>The connect, query, review and publish steps.</returns>
    private static StepDescriptor[] CreateSteps(string currentKey) =>
        [
            new StepDescriptor(
                "connect",
                "Connect",
                new StepDescriptorOptions { Status = currentKey == "connect" ? StepStatus.Active : StepStatus.Completed }),
            new StepDescriptor(
                "query",
                "Query",
                new StepDescriptorOptions { Status = currentKey == "query" ? StepStatus.Active : StepStatus.Completed }),
            new StepDescriptor(
                ReviewStepKey,
                "Review",
                new StepDescriptorOptions { Status = currentKey == ReviewStepKey ? StepStatus.Active : StepStatus.Pending }),
            new StepDescriptor(
                "publish",
                "Publish",
                new StepDescriptorOptions { CanEnter = currentKey == ReviewStepKey }),];

    /// <summary>Simulates an import with a short delay, then returns to the first page and refreshes the search state.</summary>
    /// <param name="cancellationToken">A token that cancels the delay.</param>
    /// <returns>A task that completes when the simulated import finishes.</returns>
    /// <exception cref="OperationCanceledException">The token is cancelled during the delay.</exception>
    private async Task RunImportAsync(CancellationToken cancellationToken)
    {
        CommandState = CommandButtonState.Executing;
        CommandProgress = ImportStartingProgress;
        CurrentOperation = new(
            "Loading deterministic sample data",
            "Simulates a cancellable import without network access.",
            CommandProgress,
            ClearSearchCommand);

        await Task.Delay(ImportDelayMilliseconds, cancellationToken).ConfigureAwait(true);

        CommandProgress = 1.0;
        CurrentOperation = null;
        CommandState = CommandButtonState.Succeeded;
        PaginationState = new(RefreshedPageIndex, SamplePageSize, SampleTotalItemCount);
        SearchState = CreateSearchState(SearchText, false);
    }

    /// <summary>Sets the search text and shows the searching state for a short, simulated delay.</summary>
    /// <param name="submittedText">The text to search for.</param>
    /// <param name="cancellationToken">A token that cancels the delay.</param>
    /// <returns>A task that completes when the simulated search finishes.</returns>
    /// <exception cref="OperationCanceledException">The token is cancelled during the delay.</exception>
    private async Task SearchAsync(string submittedText, CancellationToken cancellationToken)
    {
        SearchText = submittedText;
        SearchState = CreateSearchState(SearchText, true);
        await Task.Delay(SearchDelayMilliseconds, cancellationToken).ConfigureAwait(true);
        SearchState = CreateSearchState(SearchText, false);
    }

    /// <summary>Empties the search text and resets the search state.</summary>
    private void ClearSearch()
    {
        SearchText = string.Empty;
        SearchState = CreateSearchState(SearchText, false);
    }

    /// <summary>Applies the requested page to the pagination state.</summary>
    /// <param name="request">The page index and page size to apply.</param>
    private void ApplyPageRequest(PageRequest request) =>
        PaginationState = new(request.PageIndex, request.PageSize, SampleTotalItemCount);

    /// <summary>Sets the current date and time range.</summary>
    /// <param name="range">The new range. Null selects the last four hours.</param>
    private void ApplyRange(DateTimeRange range) => CurrentRange = range ?? CreateRange(_timeProvider.GetLocalNow());

    /// <summary>Selects a segment.</summary>
    /// <param name="key">The key of the segment to select.</param>
    private void ApplySegment(string key) => SegmentState = new(CreateSegments(), key);

    /// <summary>Rebuilds the chip group with one chip selected.</summary>
    /// <param name="key">The key of the chip to select.</param>
    private void ApplyChip(string key) => ChipGroupState = new(CreateChips(key), ChipGroupSelectionMode.Multiple);

    /// <summary>Moves the workflow to a step.</summary>
    /// <param name="key">The key of the step to make current.</param>
    private void ApplyStep(string key) => StepperState = new(CreateSteps(key), key, StepperOrientation.Horizontal);

    /// <summary>Applies a theme to the running app, records the choice and updates the CrissCross resources.</summary>
    /// <param name="choice">The theme to apply.</param>
    private void ApplyTheme(ThemeChoice choice)
    {
        if (Application.Current is { } application)
        {
            application.UserAppTheme = ToApplicationTheme(choice);
        }

        SelectedTheme = choice;
        if (Application.Current is not { } currentApplication)
        {
            return;
        }

        _ = currentApplication.Resources.UseCrissCrossMauiUiResources(ThemeState);
    }
}
