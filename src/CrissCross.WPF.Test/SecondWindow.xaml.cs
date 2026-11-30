// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows;
using ReactiveUI;

namespace CrissCross.WPF.Test;

/// <summary>The second test window, which hosts its own navigation and has a back button.</summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class SecondWindow : IUseNavigation
{
    /// <summary>Gets the text shown by the debugger.</summary>
    private string DebuggerDisplay => nameof(SecondWindow);

    /// <summary>Initializes a new instance of the <see cref="SecondWindow"/> class.</summary>
    public SecondWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>Opens the first view and sets up the back button when the window first loads.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;
        _ = this.WhenActivated(d =>
        {
            this.NavigateToView(new NavigationKeyRequest<FirstViewModel>());
            var navigateBack = ReactiveCommand.Create(() => this.NavigateBack(), this.CanNavigateBack());
            NavBack.Command = navigateBack;
            _ = navigateBack.DisposeWith(d);
        });
    }
}
