// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

namespace CrissCross.WPF.UI.Test.ViewModels;

/// <summary>Runs the dashboard example that counts button presses and opens the app bar.</summary>
/// <seealso cref="RxObject" />
[System.Diagnostics.DebuggerDisplay("DashboardViewModel: {AppBarIsSticky}")]
public class DashboardViewModel : RxObject, IControlAppBar
{
    /// <summary>Initializes a new instance of the <see cref="DashboardViewModel"/> class.</summary>
    public DashboardViewModel() => CounterIncrementCommand = ReactiveCommand.Create(OnCounterIncrement);

    /// <summary>Gets a value indicating whether the app bar remains visible.</summary>
    /// <value>Always false. The app bar can close when the user clicks outside it.</value>
    public bool AppBarIsSticky => false;

    /// <summary>Gets or sets the count displayed on the dashboard.</summary>
    /// <value>The current count. It starts at zero.</value>
    public int Counter
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets the command that increases the count by one and requests that the app bar open.</summary>
    public ReactiveCommand<Unit, Unit> CounterIncrementCommand { get; }

    /// <summary>Adds one to the count and requests that the app bar open.</summary>
    private void OnCounterIncrement()
    {
        Counter++;
        this.ShowAppBar();
    }
}
