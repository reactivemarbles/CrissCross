// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using ReactiveUI.Winforms;
using Splat;

namespace CrissCross.WinForms.Test.Views;

/// <summary>Displays the main sample view and binds its buttons to the cross-window navigation commands.</summary>
[System.Diagnostics.DebuggerDisplay("MainView: {GotoFirstButton}")]
public partial class MainView : ReactiveUserControl<MainViewModel>
{
    /// <summary>Initializes a new instance of the <see cref="MainView"/> class.</summary>
    public MainView() => InitializeComponent();

    /// <summary>Gets the button that moves the first view into the main window.</summary>
    public Button GotoFirstButton => GotoFirst;

    /// <summary>Gets the button that restores the main view to the main window.</summary>
    public Button GotoMainButton => GotoMain;

    /// <inheritdoc />
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<MainViewModel>();
            _ = this.BindCommand(ViewModel, static vm => vm.GotoFirst, static v => v.GotoFirstButton).DisposeWith(d);
            _ = this.BindCommand(ViewModel, static vm => vm.GotoMain, static v => v.GotoMainButton).DisposeWith(d);
        });
    }
}
